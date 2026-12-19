using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace AstroSymbols
{
    /// <summary>
    /// Просмотр изображений, на которых обучается сеть: исходные фотографии,
    /// нормализованные образы и все искажённые варианты, попавшие в выборку.
    /// Вкладки строятся по классам, содержимое вкладки – по первому показу,
    /// чтобы окно открывалось мгновенно даже на большой выборке.
    /// </summary>
    public sealed class PhotoViewerForm : Form
    {
        private const int ThumbSize = 132;
        private const int CellWidth = 148;
        private const int CellHeight = 178;

        /// <summary>
        /// Предел ячеек на вкладке: каждая ячейка – три окна и картинка, а на процесс
        /// приходится ограниченное число дескрипторов. Без предела вкладка с сотнями
        /// вариантов исчерпывает их и окно перестаёт создаваться.
        /// </summary>
        private const int MaxCellsPerTab = 240;

        private readonly PhotoSet photoSet;
        private readonly List<PhotoVariant> variants;
        private readonly List<Bitmap> owned = new List<Bitmap>();
        private readonly List<bool> populated = new List<bool>();
        private readonly List<int> tabSymbols = new List<int>();
        private readonly TabControl tabs = new TabControl();
        private readonly Label header = new Label();
        private readonly Font captionFont = new Font("Segoe UI", 7.5F);

        /// <summary>Содержимое вкладок строится только после создания окна</summary>
        private bool ready;

        public PhotoViewerForm(PhotoSet photoSet, List<PhotoVariant> variants)
        {
            this.photoSet = photoSet;
            this.variants = variants ?? new List<PhotoVariant>();

            Text = "Обучающие изображения";
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 9F);
            ClientSize = new Size(1100, 760);
            MinimumSize = new Size(720, 480);
            Padding = new Padding(8);

            header.Dock = DockStyle.Fill;
            header.TextAlign = ContentAlignment.MiddleLeft;
            header.Text = BuildHeader();

            tabs.Dock = DockStyle.Fill;
            tabs.SelectedIndexChanged += (sender, args) =>
            {
                if (ready) PopulateSelected();
            };

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.Controls.Add(header, 0, 0);
            layout.Controls.Add(tabs, 0, 1);
            Controls.Add(layout);

            BuildTabs();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ready = true;
            PopulateSelected();
        }

        private string BuildHeader()
        {
            int photos = photoSet == null ? 0 : photoSet.Count;
            int found = photoSet == null ? 0 : photoSet.FoundCount;
            return string.Format(
                "Фотографий: {0} (образ найден на {1}) · искажённых вариантов в выборке: {2}{3}" +
                "Оригиналы в обучение не входят – сеть учится только на искажённых копиях " +
                "(поворот, отражение, масштаб, сдвиг, толщина штриха, шум).",
                photos, found, variants.Count, Environment.NewLine);
        }

        private void BuildTabs()
        {
            tabs.TabPages.Clear();
            populated.Clear();
            tabSymbols.Clear();

            foreach (int symbol in Symbols.ActiveIndices())
            {
                var page = new TabPage(string.Format("{0} {1}", Symbols.Signs[symbol], Symbols.Names[symbol]))
                {
                    Padding = new Padding(4),
                    Tag = symbol
                };

                var flow = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    WrapContents = true,
                    FlowDirection = FlowDirection.LeftToRight,
                    Padding = new Padding(4),
                    Tag = symbol
                };

                page.Controls.Add(flow);
                tabs.TabPages.Add(page);
                populated.Add(false);
                tabSymbols.Add(symbol);
            }

            if (tabs.TabPages.Count > 0)
                tabs.SelectedIndex = 0;
        }

        private void PopulateSelected()
        {
            int index = tabs.SelectedIndex;
            if (index < 0 || index >= populated.Count || populated[index]) return;
            populated[index] = true;

            TabPage page = tabs.TabPages[index];
            var flow = page.Controls.Count > 0 ? page.Controls[0] as FlowLayoutPanel : null;
            if (flow == null) return;

            int symbol = index < tabSymbols.Count ? tabSymbols[index] : index;
            flow.SuspendLayout();

            try
            {
                int cells = 0;
                int skipped = 0;

                foreach (PhotoEntry entry in photoSet.Entries)
                {
                    if (entry.Class != symbol) continue;
                    if (entry.Split) continue;

                    if (cells >= MaxCellsPerTab) { ++skipped; continue; }

                    if (entry.Preview != null)
                    {
                        flow.Controls.Add(CreateCell(entry.Preview, "фото" + Environment.NewLine + entry.FileName, false));
                        ++cells;
                    }

                    if (entry.Glyph != null)
                    {
                        using (Bitmap raw = entry.Glyph.ToBitmap())
                            flow.Controls.Add(CreateCell(ScaleNearest(raw, ThumbSize),
                                "образ" + Environment.NewLine + "(нормализован)", false));
                        ++cells;
                    }
                    else
                    {
                        flow.Controls.Add(CreateCell(null, "образ не найден" + Environment.NewLine + entry.Note, true));
                        ++cells;
                    }
                }

                int number = 0;
                foreach (PhotoVariant variant in variants)
                {
                    if (variant.Class != symbol) continue;
                    ++number;
                    if (cells >= MaxCellsPerTab) { ++skipped; continue; }

                    using (Bitmap raw = variant.Glyph.ToBitmap())
                        flow.Controls.Add(CreateCell(ScaleNearest(raw, ThumbSize), "вариант " + number, false));
                    ++cells;
                }

                if (skipped > 0)
                    flow.Controls.Add(CreateCell(null,
                        "показаны не все" + Environment.NewLine + "скрыто " + skipped, true));
            }
            catch (Exception exception)
            {
                flow.Controls.Add(CreateCell(null, "ошибка отображения" + Environment.NewLine + exception.Message, true));
            }
            finally
            {
                flow.ResumeLayout();
            }
        }

        private Control CreateCell(Bitmap image, string caption, bool warning)
        {
            var panel = new Panel
            {
                Width = CellWidth,
                Height = CellHeight,
                Margin = new Padding(4),
                BackColor = Color.White
            };

            var picture = new PictureBox
            {
                Left = 4,
                Top = 4,
                Width = ThumbSize,
                Height = ThumbSize,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Image = image
            };

            var label = new Label
            {
                Left = 2,
                Top = ThumbSize + 8,
                Width = CellWidth - 4,
                Height = CellHeight - ThumbSize - 10,
                Text = caption,
                TextAlign = ContentAlignment.TopCenter,
                ForeColor = warning ? Color.Firebrick : Color.DimGray,
                Font = captionFont
            };

            panel.Controls.Add(picture);
            panel.Controls.Add(label);
            return panel;
        }

        /// <summary>
        /// Увеличение бинарного образа без сглаживания – штрихи остаются чёткими.
        /// Исходная картинка остаётся во владении вызывающего кода.
        /// </summary>
        private Bitmap ScaleNearest(Bitmap source, int side)
        {
            var result = new Bitmap(side, side, PixelFormat.Format24bppRgb);
            using (Graphics graphics = Graphics.FromImage(result))
            {
                graphics.Clear(Color.White);
                graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
                graphics.PixelOffsetMode = PixelOffsetMode.Half;
                graphics.DrawImage(source, new Rectangle(0, 0, side, side));
            }

            owned.Add(result);
            return result;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (Bitmap bitmap in owned)
                    bitmap.Dispose();
                owned.Clear();
                captionFont.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
