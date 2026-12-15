using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using AForge.Video;
using AForge.Video.DirectShow;

namespace AstroSymbols
{
    /// <summary>
    /// Описание камеры и поддерживаемых ею разрешений
    /// </summary>
    public sealed class CameraDevice
    {
        public string Name;
        public string Moniker;
        public Size[] Resolutions;

        public override string ToString()
        {
            return Name;
        }
    }

    /// <summary>
    /// Работа с веб-камерой (AForge.Video.DirectShow): перечисление устройств,
    /// запуск/остановка потока и выдача кадров подписчику.
    /// Логика взята из демонстрационного примера работы с камерой.
    /// </summary>
    public sealed class CameraController : IDisposable
    {
        private readonly Stopwatch fpsWatch = new Stopwatch();
        private VideoCaptureDevice device;
        private int frameCounter;

        /// <summary>
        /// Очередной кадр. Битмап переходит во владение подписчика (его нужно освободить).
        /// </summary>
        public event Action<Bitmap> FrameReady;

        /// <summary>
        /// Ошибка устройства
        /// </summary>
        public event Action<string> Error;

        public double Fps { get; private set; }

        public bool IsRunning
        {
            get { return device != null && device.IsRunning; }
        }

        /// <summary>
        /// Список подключённых камер
        /// </summary>
        public static List<CameraDevice> Enumerate()
        {
            var devices = new List<CameraDevice>();
            FilterInfoCollection collection;
            try
            {
                collection = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            }
            catch (Exception)
            {
                return devices;
            }

            foreach (FilterInfo info in collection)
            {
                var resolutions = new List<Size>();
                try
                {
                    var probe = new VideoCaptureDevice(info.MonikerString);
                    foreach (VideoCapabilities capability in probe.VideoCapabilities)
                    {
                        Size size = capability.FrameSize;
                        bool known = false;
                        for (int i = 0; i < resolutions.Count; i++)
                            if (resolutions[i] == size)
                            {
                                known = true;
                                break;
                            }
                        if (!known) resolutions.Add(size);
                    }
                }
                catch (Exception)
                {
                    // Камера может не отдавать список режимов – работаем с режимом по умолчанию
                }

                if (resolutions.Count == 0)
                    resolutions.Add(new Size(640, 480));

                resolutions.Sort((a, b) => (a.Width * a.Height).CompareTo(b.Width * b.Height));

                devices.Add(new CameraDevice
                {
                    Name = info.Name,
                    Moniker = info.MonikerString,
                    Resolutions = resolutions.ToArray()
                });
            }

            return devices;
        }

        public bool Start(string moniker, Size resolution)
        {
            Stop();
            if (string.IsNullOrEmpty(moniker)) return false;

            var capture = new VideoCaptureDevice(moniker);

            VideoCapabilities selected = null;
            try
            {
                foreach (VideoCapabilities capability in capture.VideoCapabilities)
                    if (capability.FrameSize == resolution)
                    {
                        selected = capability;
                        break;
                    }
            }
            catch (Exception)
            {
                // Оставляем режим по умолчанию
            }

            if (selected != null)
                capture.VideoResolution = selected;

            capture.NewFrame += OnNewFrame;
            capture.VideoSourceError += OnVideoSourceError;

            device = capture;
            frameCounter = 0;
            Fps = 0;
            fpsWatch.Restart();

            capture.Start();
            return capture.IsRunning;
        }

        public void Stop()
        {
            VideoCaptureDevice capture = device;
            device = null;
            fpsWatch.Reset();

            if (capture == null) return;

            capture.NewFrame -= OnNewFrame;
            capture.VideoSourceError -= OnVideoSourceError;
            try
            {
                if (capture.IsRunning)
                {
                    capture.SignalToStop();
                    capture.WaitForStop();
                }
            }
            catch (Exception)
            {
                // Устройство могло быть уже отключено
            }
        }

        private void OnNewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap frame;
            try
            {
                frame = (Bitmap)eventArgs.Frame.Clone();
            }
            catch (Exception)
            {
                return;
            }

            ++frameCounter;
            if (fpsWatch.ElapsedMilliseconds >= 1000)
            {
                Fps = frameCounter * 1000.0 / fpsWatch.ElapsedMilliseconds;
                frameCounter = 0;
                fpsWatch.Restart();
            }

            Action<Bitmap> handler = FrameReady;
            if (handler == null)
            {
                frame.Dispose();
                return;
            }

            try
            {
                handler(frame);
            }
            catch (Exception)
            {
                frame.Dispose();
            }
        }

        private void OnVideoSourceError(object sender, VideoSourceErrorEventArgs eventArgs)
        {
            Action<string> handler = Error;
            if (handler != null)
                handler(eventArgs.Description);
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
