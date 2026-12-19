"""Анализ результатов прогонов NeuralNetwork1.

Читает все experiments/results/segment*.csv, печатает отчёт в консоль,
сохраняет report.txt и analysis.xlsx рядом с данными.

Запуск:
    python analyze.py
"""

import glob
import os
import sys

import pandas as pd

HERE = os.path.dirname(os.path.abspath(__file__))
RESULTS = os.path.join(HERE, "results")
pd.set_option("display.width", 200)
pd.set_option("display.max_columns", 40)
pd.set_option("display.float_format", lambda v: f"{v:,.3f}")

TABLES = {}
LINES = []


def say(text=""):
    print(text)
    LINES.append(str(text))


def load():
    frames = []
    for path in sorted(glob.glob(os.path.join(RESULTS, "segment*.csv"))):
        name = os.path.basename(path)
        if ".summary." in name or ".plan." in name:
            continue
        frame = pd.read_csv(path, sep=";", encoding="utf-8-sig")
        frame["segment"] = name[:-4]
        frames.append(frame)

    if not frames:
        raise SystemExit("В " + RESULTS + " нет файлов segment*.csv")

    data = pd.concat(frames, ignore_index=True)
    data = data[data["status"] == "ok"].copy()

    data["tuning_applied"] = data["tuning_applied"].astype(str).str.lower().eq("true")
    for column in ["threads", "layers", "classes", "train_size", "epochs_limit",
                   "batch_size", "repeat", "epochs_done", "correct", "total"]:
        data[column] = pd.to_numeric(data[column], errors="coerce").astype("Int64")
    for column in ["accuracy_percent", "train_error", "train_seconds",
                   "learning_rate", "momentum", "target_accuracy_percent"]:
        data[column] = pd.to_numeric(data[column], errors="coerce")
    for index in range(4):
        column = f"accuracy_class{index}_percent"
        data[column] = pd.to_numeric(data[column], errors="coerce")

    data["weights"] = data["structure"].map(weights_of)
    return data


def weights_of(structure):
    layers = [int(value) for value in str(structure).split(";")]
    return sum(layers[i] * layers[i + 1] for i in range(len(layers) - 1))


def add_table(name, frame):
    TABLES[name] = frame
    return frame


def section(title):
    say()
    say("=" * 100)
    say(title)
    say("=" * 100)


def param_effect(data, column, tuned_only=False):
    subset = data[data["tuning_applied"]] if tuned_only else data
    grouped = (subset.groupby(["network", column])
               .agg(runs=("run", "size"),
                    mean_accuracy=("accuracy_percent", "mean"),
                    max_accuracy=("accuracy_percent", "max"),
                    mean_seconds=("train_seconds", "mean"),
                    mean_epochs=("epochs_done", "mean"))
               .reset_index())
    return grouped.sort_values(["network", column])


def main():
    data = load()
    say(f"Прогонов в файлах: {len(data)}; сегментов: {data['segment'].nunique()}")
    say("Сети: " + ", ".join(sorted(data["network"].unique())))

    section("1. Итоги по сегментам")
    by_segment = (data.groupby(["segment", "network"])
                  .agg(runs=("run", "size"),
                       mean_accuracy=("accuracy_percent", "mean"),
                       best_accuracy=("accuracy_percent", "max"),
                       mean_seconds=("train_seconds", "mean"),
                       total_seconds=("train_seconds", "sum"))
                  .reset_index())
    say(add_table("Итоги", by_segment).to_string(index=False))

    section("2. Лучшие конфигурации (по точности на тестовой выборке)")
    columns = ["network", "structure", "classes", "train_size", "epochs_limit", "epochs_done",
               "learning_rate", "momentum", "batch_size", "parallel", "threads",
               "train_error", "train_seconds", "accuracy_percent"]
    best = []
    for network, group in data.groupby("network"):
        best.append(group.nlargest(10, "accuracy_percent")[columns])
    best = add_table("Топ", pd.concat(best, ignore_index=True))
    say(best.to_string(index=False))

    section("3. Сравнение сетей на одинаковых настройках")
    keys = ["structure", "classes", "train_size", "epochs_limit", "parallel", "threads"]
    pivot = (data.pivot_table(index=keys, columns="network", values="accuracy_percent",
                              aggfunc="mean")
             .reset_index())
    networks = sorted(data["network"].unique())
    if len(networks) == 2:
        left, right = networks
        pivot["разница (студент - accord)"] = pivot[left] - pivot[right]
        pivot["победитель"] = pivot.apply(
            lambda row: row[left] > row[right] and left or (right if row[right] > row[left] else "ничья"),
            axis=1)
    say(add_table("Сравнение", pivot).to_string(index=False))
    if len(networks) == 2:
        wins = pivot["победитель"].value_counts()
        say("Побед по конфигурациям: " + ", ".join(f"{k}: {v}" for k, v in wins.items()))
        say(f"Средняя точность: " + ", ".join(
            f"{n} = {data[data['network'] == n]['accuracy_percent'].mean():.2f}%" for n in networks))

    section("4. Влияние размеров слоёв")
    structure_effect = (data.groupby(["network", "structure", "weights"])
                        .agg(runs=("run", "size"),
                             mean_accuracy=("accuracy_percent", "mean"),
                             max_accuracy=("accuracy_percent", "max"),
                             mean_seconds=("train_seconds", "mean"))
                        .reset_index()
                        .sort_values(["network", "weights"]))
    say(add_table("Структуры", structure_effect).to_string(index=False))

    section("5. Влияние размера выборки и числа эпох")
    for column in ["train_size", "epochs_limit"]:
        say(f"-- {column} --")
        say(add_table(f"Влияние:{column}", param_effect(data, column)).to_string(index=False))

    section("6. Гиперпараметры обучения (только сети с tuning_applied = true)")
    for column in ["learning_rate", "momentum", "batch_size"]:
        say(f"-- {column} --")
        say(add_table(f"Гипер:{column}", param_effect(data, column, tuned_only=True)).to_string(index=False))
    say(f"Строк с tuning_applied = false (гиперпараметры не применяются): "
        f"{int((~data['tuning_applied']).sum())}")

    section("7. Параллельный расчёт и число потоков")
    thread_effect = (data[data["segment"].str.contains("parallel")]
                     .groupby(["network", "parallel", "threads", "repeat"])
                     .agg(seconds=("train_seconds", "mean"),
                          accuracy=("accuracy_percent", "mean"))
                     .reset_index())
    baseline = thread_effect[(~thread_effect["parallel"])]["seconds"].mean()
    thread_summary = (thread_effect.groupby(["network", "parallel", "threads"])
                      .agg(runs=("repeat", "size"),
                           mean_seconds=("seconds", "mean"),
                           mean_accuracy=("accuracy", "mean"))
                      .reset_index()
                      .sort_values(["network", "parallel", "threads"]))
    if baseline and not pd.isna(baseline):
        thread_summary["ускорение к последовательному"] = baseline / thread_summary["mean_seconds"]
    say(add_table("Потоки", thread_summary).to_string(index=False))

    section("8. Разброс результатов по повторам")
    repeats = data[data["repeat"].notna()]
    spread = (repeats.groupby(["network", "structure", "train_size", "epochs_limit", "repeat"])
              .agg(accuracy=("accuracy_percent", "mean"), seconds=("train_seconds", "mean"))
              .reset_index())
    spread_table = (spread.groupby(["network", "structure", "train_size", "epochs_limit"])
                    .agg(повторов=("repeat", "size"),
                         минимум=("accuracy", "min"),
                         максимум=("accuracy", "max"),
                         среднее=("accuracy", "mean"),
                         размах=("accuracy", lambda s: s.max() - s.min()),
                         std=("accuracy", "std"))
                    .reset_index())
    say(add_table("Разброс", spread_table).to_string(index=False))

    section("9. Точность по классам фигур (0 - треугольник, 1 - прямоугольник, 2 - круг, 3 - синусоида)")
    class_columns = [f"accuracy_class{i}_percent" for i in range(4)]
    class_means = data.groupby("network")[class_columns].mean().reset_index()
    say(add_table("Классы", class_means).to_string(index=False))
    if data["classes"].nunique() > 1:
        say()
        say(add_table("Классы:задача", data.groupby(["network", "classes"])[class_columns].mean()
                      .reset_index()).to_string(index=False))

    section("10. Порог точности и досрочная остановка")
    stopping = (data.groupby(["network", "epochs_limit", "epochs_done"])
                .agg(runs=("run", "size"), accuracy=("accuracy_percent", "mean"))
                .reset_index())
    say(add_table("Остановка", stopping).to_string(index=False))
    early = data[data["epochs_done"] < data["epochs_limit"]]
    say(f"Прогонов с досрочной остановкой: {len(early)} из {len(data)}")

    section("11. Скорость обучения")
    speed = (data.groupby(["network"]).agg(runs=("run", "size"),
                                           total_seconds=("train_seconds", "sum"),
                                           mean_seconds=("train_seconds", "mean"),
                                           median_seconds=("train_seconds", "median"))
             .reset_index())
    say(add_table("Скорость", speed).to_string(index=False))
    say(f"Суммарное машинное время обучения: {data['train_seconds'].sum() / 60:.1f} мин")

    with open(os.path.join(RESULTS, "report.txt"), "w", encoding="utf-8") as handle:
        handle.write("\n".join(LINES) + "\n")

    excel = os.path.join(RESULTS, "analysis.xlsx")
    with pd.ExcelWriter(excel, engine="xlsxwriter") as writer:
        for name, frame in TABLES.items():
            frame.to_excel(writer, sheet_name=name[:31], index=False)
    say()
    say("Отчёт: " + os.path.join(RESULTS, "report.txt"))
    say("Таблицы: " + excel)


if __name__ == "__main__":
    main()
