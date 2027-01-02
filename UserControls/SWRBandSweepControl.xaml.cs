using FT891S_CatControl;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using YAESU_FT_891_Front_End.Models;
using static YAESU_FT_891_Front_End.MyStructs;

namespace YAESU_FT_891_Front_End
{
    public partial class SWRBandSweepControl : UserControl
    {
        public struct SweepBands
        {
            public const byte _160M = 0;
            public const byte _80M = 1;
            public const byte _60M = 2;
            public const byte _40M = 3;
            public const byte _30M = 4;
            public const byte _20M = 5;
            public const byte _17M = 6;
            public const byte _15M = 7;
            public const byte _12M = 8;
            public const byte _10M = 9;
            public const byte _6M = 10;
            public const byte _START = 11;
            public const byte _STOP = 12;
        }
        public struct SwrSweepPoint
        {
            public long FrequencyHz { get; set; }
            public double Swr { get; set; }

            public SwrSweepPoint(long frequencyHz, double swr)
            {
                FrequencyHz = frequencyHz;
                Swr = swr;
            }
        }
        
        private sealed class BandDefinition
        {
            public int Index { get; }
            public string Name { get; }
            public long StartHz { get; }
            public long EndHz { get; }

            public BandDefinition(int index, string name, long startHz, long endHz)
            {
                Index = index;
                Name = name;
                StartHz = startHz;
                EndHz = endHz;
            }
        }

        private const double PlotWidth = 640.0;
        private const double PlotHeight = 114.0;
        private const double MinSwr = 1.0;
        private const double MaxSwr = 5.0;
        private const double Reference3To1Swr = 3.0;
        private const long GridStepHz = 5000;

        // Region 1 / ITU-style HF+6m band edges (adjust if you want strict national allocations)
        private static readonly BandDefinition[] Bands =
        {
            new BandDefinition(0,  "160M", 1_800_000,  2_000_000),
            new BandDefinition(1,  "80M",  3_500_000,  3_800_000),
            new BandDefinition(2,  "60M",  5_351_500,  5_366_500),
            new BandDefinition(3,  "40M",  7_000_000,  7_200_000),
            new BandDefinition(4,  "30M", 10_100_000, 10_150_000),
            new BandDefinition(5,  "20M", 14_000_000, 14_350_000),
            new BandDefinition(6,  "17M", 18_068_000, 18_168_000),
            new BandDefinition(7,  "15M", 21_000_000, 21_450_000),
            new BandDefinition(8,  "12M", 24_890_000, 24_990_000),
            new BandDefinition(9,  "10M", 28_000_000, 29_700_000),
            new BandDefinition(10, "6M",  50_000_000, 52_000_000),
        };

        MainWindow mainWindow;
        private readonly List<Polygon> dynamicVerticalLines = new List<Polygon>();
        private readonly ArrayList[] bandSweepPoints;
        private readonly ArrayList[] bandPreviousSweepPoints;

        private int selectedBandIndex = SweepBands._20M;
        private bool isSweeping;

        public event EventHandler<int> BandSelected;
        public event EventHandler<bool> SweepToggleRequested;

        public int SelectedBandIndex => selectedBandIndex;
        public ArrayList SweepPoints => bandSweepPoints[selectedBandIndex];

        public SWRBandSweepControl()
        {
            bandSweepPoints = new ArrayList[Bands.Length];
            bandPreviousSweepPoints = new ArrayList[Bands.Length];
            for (int i = 0; i < Bands.Length; i++)
            {
                bandSweepPoints[i] = new ArrayList();
                bandPreviousSweepPoints[i] = new ArrayList();
            }

            InitializeComponent();
            Loaded += OnLoaded;
        }

        public void SetMainWindow(MainWindow mainWindow)
        {
            this.mainWindow = mainWindow;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            PositionReferenceLines();
            ButtonSelection(Convert.ToByte(selectedBandIndex));
            SelectBand(selectedBandIndex);
        }

        private void PositionReferenceLines()
        {
            double y3To1 = SwrToY(Reference3To1Swr);
            Canvas.SetTop(RedHorizontalLine3Point1, y3To1);
        }

        public void SelectBand(int bandIndex)
        {
            if (bandIndex < 0 || bandIndex >= Bands.Length)
                return;

            selectedBandIndex = bandIndex;
            RebuildVerticalGridLines(Bands[selectedBandIndex]);
            RedrawCurve();
            RedrawPreviousCurve();

            BandSelected?.Invoke(this, selectedBandIndex);
        }

        public void SetBandMinSwrReadout(int bandIndex, double minSwr)
        {
            string formatted = string.Format(CultureInfo.InvariantCulture, "{0:0.0}-1", minSwr);
            switch (bandIndex)
            {
                case 0: _160MSWRTextBlock.Text = formatted; break;
                case 1: _80MSWRTextBlock.Text = formatted; break;
                case 2: _60MSWRTextBlock.Text = formatted; break;
                case 3: _40MSWRTextBlock.Text = formatted; break;
                case 4: _30MSWRTextBlock.Text = formatted; break;
                case 5: _20MSWRTextBlock.Text = formatted; break;
                case 6: _17MSWRTextBlock.Text = formatted; break;
                case 7: _15MSWRTextBlock.Text = formatted; break;
                case 8: _12MSWRTextBlock.Text = formatted; break;
                case 9: _10MSWRTextBlock.Text = formatted; break;
                case 10: _6MSWRTextBlock.Text = formatted; break;
            }
        }

        public ArrayList GetSweepData(int bandIndex)
        {
            if (bandIndex < 0 || bandIndex >= bandSweepPoints.Length)
                return null;

            return bandSweepPoints[bandIndex];
        }

        /// <summary>
        /// Replaces the ArrayList for a band with points from your CAT sweep algorithm.
        /// Accepts SwrSweepPoint, Tuple&lt;long, double&gt;, or KeyValuePair&lt;long, double&gt;.
        /// </summary>
        public void SetSweepData(ArrayList points, int? bandIndex = null)
        {
            int targetBand = bandIndex ?? selectedBandIndex;
            if (targetBand < 0 || targetBand >= bandSweepPoints.Length)
                return;

            ArrayList targetList = bandSweepPoints[targetBand];
            targetList.Clear();
            if (points != null)
            {
                foreach (object item in points)
                {
                    targetList.Add(item);
                }
            }

            if (targetBand == selectedBandIndex)
            {
                RedrawCurve();
            }
        }

        public void AddSweepPoint(long frequencyHz, double swr, int? bandIndex = null)
        {
            int targetBand = bandIndex ?? selectedBandIndex;
            if (targetBand < 0 || targetBand >= bandSweepPoints.Length)
                return;

            bandSweepPoints[targetBand].Add(new SwrSweepPoint(frequencyHz, swr));

            if (targetBand == selectedBandIndex)
            {
                RedrawCurve();
            }
        }

        public void ClearSweepData(int? bandIndex = null)
        {
            int targetBand = bandIndex ?? selectedBandIndex;
            if (targetBand < 0 || targetBand >= bandSweepPoints.Length)
                return;

            bandSweepPoints[targetBand].Clear();

            if (targetBand == selectedBandIndex)
            {
                SwrCurvePolyline.Points.Clear();
            }
        }

        public void ClearAllSweepData()
        {
            for (int i = 0; i < bandSweepPoints.Length; i++)
            {
                bandSweepPoints[i].Clear();
            }

            SwrCurvePolyline.Points.Clear();
        }

        public void SetSweepingState(bool sweeping)
        {
            isSweeping = sweeping;
            StartStopTextBlock.Text = sweeping ? "STOP" : "SWEEP";
        }

        private static long GetGridStepHz(long spanHz)
        {
            long[] candidateStepsHz =
            {
                1_000, 2_000, 5_000,
                10_000, 25_000, 50_000,
                100_000, 250_000, 500_000
            };

            // Aim for ~10 divisions across the 640px plot width
            const int targetDivisions = 10;
            long bestStep = candidateStepsHz[candidateStepsHz.Length - 1];
            double bestError = double.MaxValue;

            foreach (long step in candidateStepsHz)
            {
                double divisions = (double)spanHz / step;
                if (divisions < 2)
                    continue;

                double error = Math.Abs(divisions - targetDivisions);
                if (error < bestError)
                {
                    bestError = error;
                    bestStep = step;
                }
            }

            return bestStep;
        }

        private void RebuildVerticalGridLines(BandDefinition band)
        {
            DynamicGridCanvas.Children.Clear();
            dynamicVerticalLines.Clear();

            long spanHz = band.EndHz - band.StartHz;
            if (spanHz <= 0)
                return;

            long stepHz = GetGridStepHz(spanHz);
            long firstTickHz = ((band.StartHz + stepHz - 1) / stepHz) * stepHz;

            for (long freqHz = firstTickHz; freqHz < band.EndHz; freqHz += stepHz)
            {
                double x = Math.Round(FreqToX(freqHz, band));

                // Vertical grid line
                Polygon tick = new Polygon
                {
                    Points = FirstVerticalGrayLine.Points.Clone(),
                    Fill = FirstVerticalGrayLine.Fill,
                    Width = FirstVerticalGrayLine.Width,
                    Height = FirstVerticalGrayLine.Height,
                    SnapsToDevicePixels = true
                };

                Canvas.SetLeft(tick, x);
                Canvas.SetTop(tick, Canvas.GetTop(FirstVerticalGrayLine));

                DynamicGridCanvas.Children.Add(tick);
                dynamicVerticalLines.Add(tick);

                // Skip labels too close to the left SWR legends or the right edge
                if (x < 34 || x > PlotWidth - 36)
                    continue;

                TextBlock freqLabel = new TextBlock
                {
                    Text = FormatFreqLabel(freqHz, stepHz),
                    Foreground = new SolidColorBrush(Color.FromRgb(0xCC, 0xCC, 0xCC)),
                    FontSize = 9,
                    FontFamily = new FontFamily("Consolas"),
                    Background = new SolidColorBrush(Color.FromArgb(0xAA, 0x44, 0x44, 0x44)),
                    IsHitTestVisible = false
                };

                // Measure so we can center the label horizontally on the vertical line
                freqLabel.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                double halfWidth = freqLabel.DesiredSize.Width / 2.0;

                Canvas.SetLeft(freqLabel, Math.Round(x - halfWidth));
                Canvas.SetTop(freqLabel, 102);
                Panel.SetZIndex(freqLabel, 5);

                DynamicGridCanvas.Children.Add(freqLabel);
            }
        }

        private static string FormatFreqLabel(long freqHz, long stepHz)
        {
            double freqMhz = freqHz / 1_000_000.0;

            // Show more decimal places for narrow bands (e.g., 60M / 30M)
            if (stepHz < 10_000)
                return freqMhz.ToString("0.000", CultureInfo.InvariantCulture);

            if (stepHz < 100_000)
                return freqMhz.ToString("0.00", CultureInfo.InvariantCulture);

            return freqMhz.ToString("0.0", CultureInfo.InvariantCulture);
        }

        private void RedrawCurve()
        {
            PointCollection pts = new PointCollection();
            BandDefinition band = Bands[selectedBandIndex];
            ArrayList points = bandSweepPoints[selectedBandIndex];

            double minObservedSwr = double.MaxValue;

            foreach (object item in points)
            {
                if (!TryExtractPoint(item, out long freqHz, out double swr))
                    continue;

                if (swr < minObservedSwr)
                    minObservedSwr = swr;

                double x = FreqToX(freqHz, band);
                double y = SwrToY(swr);
                pts.Add(new Point(x, y));
            }

            SwrCurvePolyline.Points = pts;

            if (minObservedSwr < double.MaxValue)
            {
                SetBandMinSwrReadout(selectedBandIndex, minObservedSwr);
            }
        }

        private static bool TryExtractPoint(object item, out long freqHz, out double swr)
        {
            if (item is SwrSweepPoint p)
            {
                freqHz = p.FrequencyHz;
                swr = p.Swr;
                return true;
            }

            if (item is Tuple<long, double> t)
            {
                freqHz = t.Item1;
                swr = t.Item2;
                return true;
            }

            if (item is KeyValuePair<long, double> kv)
            {
                freqHz = kv.Key;
                swr = kv.Value;
                return true;
            }

            freqHz = 0;
            swr = 0;
            return false;
        }

        private static double FreqToX(long freqHz, BandDefinition band)
        {
            double ratio = (double)(freqHz - band.StartHz) / (band.EndHz - band.StartHz);
            ratio = Math.Max(0.0, Math.Min(1.0, ratio));
            return ratio * PlotWidth;
        }

        private static double SwrToY(double swr)
        {
            double clamped = Math.Max(MinSwr, Math.Min(MaxSwr, swr));
            double ratio = (MaxSwr - clamped) / (MaxSwr - MinSwr); // 5:1 -> 0, 1:1 -> 1
            return ratio * PlotHeight;
        }

        public void PromoteCurrentSweepToPrevious(int? bandIndex = null)
        {
            int targetBand = bandIndex ?? selectedBandIndex;
            if (targetBand < 0 || targetBand >= bandSweepPoints.Length)
                return;

            ArrayList current = bandSweepPoints[targetBand];
            if (current.Count == 0)
                return; // Nothing to keep from a prior sweep

            ArrayList previous = bandPreviousSweepPoints[targetBand];
            previous.Clear();
            foreach (object item in current)
            {
                previous.Add(item);
            }

            if (targetBand == selectedBandIndex)
            {
                RedrawPreviousCurve();
            }
        }

        private void RedrawPreviousCurve()
        {
            PointCollection pts = new PointCollection();
            BandDefinition band = Bands[selectedBandIndex];
            ArrayList points = bandPreviousSweepPoints[selectedBandIndex];

            foreach (object item in points)
            {
                if (!TryExtractPoint(item, out long freqHz, out double swr))
                    continue;

                pts.Add(new Point(FreqToX(freqHz, band), SwrToY(swr)));
            }

            PreviousSwrCurvePolyline.Points = pts;
        }

        private void SWRBandSweepButtons_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            var code = border.Tag.ToString();
            uint switchValue = uint.Parse(code);

            ButtonSelection(Convert.ToByte(switchValue));

            if (mainWindow.ConsoleDebugLevel == ConsoleDebugLevels.All)
            {
                Console.Write("SWRBandSweepButtons_MouseLeftButtonDown = ");
                Console.WriteLine(switchValue);
            }
        }

        private void ButtonSelection(byte buttonClicked)
        {
            if (isSweeping)
                return;

            _160MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            _80MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            _60MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            _40MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            _30MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            _20MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            _17MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            _15MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            _12MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            _10MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            _6MATextBlock.Foreground = new SolidColorBrush(Colors.White);

            switch (buttonClicked)
            {
                case SweepBands._160M:
                    selectedBandIndex = SweepBands._160M;
                    _160MATextBlock.Foreground = new SolidColorBrush(Colors.Orange);
                    break;
                case SweepBands._80M:
                    selectedBandIndex = SweepBands._80M;
                    _80MATextBlock.Foreground = new SolidColorBrush(Colors.Orange);
                    break;
                case SweepBands._60M:
                    selectedBandIndex = SweepBands._60M;
                    _60MATextBlock.Foreground = new SolidColorBrush(Colors.Orange);
                    break;
                case SweepBands._40M:
                    selectedBandIndex = SweepBands._40M;
                    _40MATextBlock.Foreground = new SolidColorBrush(Colors.Orange);
                    break;
                case SweepBands._30M:
                    selectedBandIndex = SweepBands._30M;
                    _30MATextBlock.Foreground = new SolidColorBrush(Colors.Orange);
                    break;
                case SweepBands._20M:
                    selectedBandIndex = SweepBands._20M;
                    _20MATextBlock.Foreground = new SolidColorBrush(Colors.Orange);
                    break;
                case SweepBands._17M:
                    selectedBandIndex = SweepBands._17M;
                    _17MATextBlock.Foreground = new SolidColorBrush(Colors.Orange);
                    break;
                case SweepBands._15M:
                    selectedBandIndex = SweepBands._15M;
                    _15MATextBlock.Foreground = new SolidColorBrush(Colors.Orange);
                    break;
                case SweepBands._12M:
                    selectedBandIndex = SweepBands._12M;
                    _12MATextBlock.Foreground = new SolidColorBrush(Colors.Orange);
                    break;
                case SweepBands._10M:
                    selectedBandIndex = SweepBands._10M;
                    _10MATextBlock.Foreground = new SolidColorBrush(Colors.Orange);
                    break;
                case SweepBands._6M:
                    selectedBandIndex = SweepBands._6M;
                    _6MATextBlock.Foreground = new SolidColorBrush(Colors.Orange);
                    break;
            }
            SelectBand(selectedBandIndex);
        }

        private void SWRBandSweepStartStopButtons_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (isSweeping)
            {
                StartStopTextBlock.Foreground = new SolidColorBrush(Colors.White);
                CancelDummySweep();
                SetSweepingState(false);
                SweepToggleRequested?.Invoke(this, false);
            }
            else
            {
                DialogCompletedEventArgs dceaw = mainWindow.guruMeditationHelper.ShowGuruMeditation(GuruMeditationType.GM_Warning_SWRBandSweep);

                if (dceaw?.Decision == DialogDecision.Primary)
                {
                    StartStopTextBlock.Foreground = new SolidColorBrush(Colors.Orange);
                    SetSweepingState(true);
                    SweepToggleRequested?.Invoke(this, true);
                    _ = RunSweepAsync(stepHz: 5000, delayMs: 5, streamLive: true);

                    // _ = RunDummySweepAsync(stepHz: 5000, delayMs: 20, streamLive: true);
                }
            }
        }
        public async Task RunSweepAsync(long stepHz = 5000, int delayMs = 25, bool streamLive = true, int? bandIndex = null)
        {
            mainWindow._catManager.StopOutgoingDataLoop();

            CancelDummySweep();
            dummySweepCts = new CancellationTokenSource();
            CancellationToken token = dummySweepCts.Token;

            int targetBand = bandIndex ?? selectedBandIndex;
            if (targetBand < 0 || targetBand >= Bands.Length)
                return;

            BandDefinition band = Bands[targetBand];
            long spanHz = band.EndHz - band.StartHz;
            if (spanHz <= 0 || stepHz <= 0)
                return;

            // Pick a realistic resonance point inside the band and a mild dip depth
            long centerHz = band.StartHz + (long)(spanHz * 0.42);
            double bandwidthHz = Math.Max(15_000.0, spanHz * 0.16);
            double minResonantSwr = 1.25;
            double maxDetunedSwr = 4.6;

            var rng = new Random(band.Index * 1009 + 7);
            var dummyData = new ArrayList();

            PromoteCurrentSweepToPrevious(targetBand);
            SetSweepingState(true);
            if (streamLive)
            {
                ClearSweepData(targetBand);
            }

            try
            {
                if (streamLive)
                {
                    await mainWindow._catManager.SendCatCommandAsync("FA", new object[] { band.StartHz }, delayMs);

                    mainWindow.frequencyManagement.SetFrequencyUI(MemorySlot.MemorySlots.VFO_A, band.StartHz, mainWindow.MainFrequencyTextBlock);
                    mainWindow.LargeFrequencyDisplay.Frequency = band.StartHz;

                    mainWindow.UpdateTranceiverTXRXState(TranceiverStates.RadioTXOn);

                    await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_ON }, delayMs);

                    await mainWindow._catManager.SendCatCommandAsync("RM", new object[] { (int)MeterTypes.SWR }, delayMs);
                }

                for (long freqHz = band.StartHz; freqHz <= band.EndHz; freqHz += stepHz)
                {
                    token.ThrowIfCancellationRequested();

                    double normalizedOffset = (freqHz - centerHz) / bandwidthHz;
                    double dipFactor = 1.0 / (1.0 + normalizedOffset * normalizedOffset); // Lorentzian-style curve
                    double swr = maxDetunedSwr - (maxDetunedSwr - minResonantSwr) * dipFactor;

                    // Slight measurement jitter + clamp to 1.0..5.0
                    swr += (rng.NextDouble() - 0.5) * 0.12;
                    swr = Math.Max(MinSwr, Math.Min(MaxSwr, swr));

                    var point = new SwrSweepPoint(freqHz, swr);
                    dummyData.Add(point);

                    if (streamLive)
                    {
                        await mainWindow._catManager.SendCatCommandAsync("FA", new object[] { freqHz }, delayMs);

                        mainWindow.frequencyManagement.SetFrequencyUI(MemorySlot.MemorySlots.VFO_A, freqHz, mainWindow.MainFrequencyTextBlock);
                        mainWindow.LargeFrequencyDisplay.Frequency = freqHz;

                        mainWindow.UpdateTranceiverTXRXState(TranceiverStates.RadioTXOn);

                        await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_ON }, delayMs);

                        await mainWindow._catManager.SendCatCommandAsync("RM", new object[] { (int)MeterTypes.SWR }, delayMs);

                        swr = MainWindow.GetSMeterInteger(FT891S_CatManager.currentRadioState.CurrentMeterReading);

                        Console.Write("Current SWR = ");
                        Console.WriteLine(swr);

                        AddSweepPoint(freqHz, swr, targetBand);
                        
                        if (delayMs > 0)
                        {
                            //await Task.Delay(delayMs, token);
                        }
                    }
                }

                if (!streamLive)
                {
                    SetSweepData(dummyData, targetBand);
                }
            }
            catch (OperationCanceledException)
            {
                // Sweep stopped by user or new sweep started
            }
            finally
            {
                await mainWindow._catManager.SendCatCommandAsync("TX", new object[] { (int)TXState.TXState_OFF }, delayMs);
                mainWindow.UpdateTranceiverTXRXState(TranceiverStates.RadioTXOff);
                SetSweepingState(false);
                mainWindow._catManager.StartOutgoingDataLoop();
            }
        }
        private CancellationTokenSource dummySweepCts;

        /// <summary>
        /// Runs a simulated SWR sweep across a band using its own ArrayList.
        /// </summary>
        /// <param name="stepHz">Frequency step size in Hz (default 5 kHz).</param>
        /// <param name="delayMs">Delay between points in ms; 0 plots immediately.</param>
        /// <param name="streamLive">If true, adds points one-by-one; if false, sets the ArrayList at the end.</param>
        /// <param name="bandIndex">Target band index, or null to use the currently selected band.</param>
        public async Task RunDummySweepAsync(long stepHz = 5000, int delayMs = 25, bool streamLive = true, int? bandIndex = null)
        {
            CancelDummySweep();
            dummySweepCts = new CancellationTokenSource();
            CancellationToken token = dummySweepCts.Token;

            int targetBand = bandIndex ?? selectedBandIndex;
            if (targetBand < 0 || targetBand >= Bands.Length)
                return;

            BandDefinition band = Bands[targetBand];
            long spanHz = band.EndHz - band.StartHz;
            if (spanHz <= 0 || stepHz <= 0)
                return;

            // Pick a realistic resonance point inside the band and a mild dip depth
            long centerHz = band.StartHz + (long)(spanHz * 0.42);
            double bandwidthHz = Math.Max(15_000.0, spanHz * 0.16);
            double minResonantSwr = 1.25;
            double maxDetunedSwr = 4.6;

            var rng = new Random(band.Index * 1009 + 7);
            var dummyData = new ArrayList();

            SetSweepingState(true);
            if (streamLive)
            {
                ClearSweepData(targetBand);
            }

            try
            {
                for (long freqHz = band.StartHz; freqHz <= band.EndHz; freqHz += stepHz)
                {
                    token.ThrowIfCancellationRequested();

                    double normalizedOffset = (freqHz - centerHz) / bandwidthHz;
                    double dipFactor = 1.0 / (1.0 + normalizedOffset * normalizedOffset); // Lorentzian-style curve
                    double swr = maxDetunedSwr - (maxDetunedSwr - minResonantSwr) * dipFactor;

                    // Slight measurement jitter + clamp to 1.0..5.0
                    swr += (rng.NextDouble() - 0.5) * 0.12;
                    swr = Math.Max(MinSwr, Math.Min(MaxSwr, swr));

                    var point = new SwrSweepPoint(freqHz, swr);
                    dummyData.Add(point);

                    if (streamLive)
                    {
                        AddSweepPoint(freqHz, swr, targetBand);
                        if (delayMs > 0)
                        {
                            await Task.Delay(delayMs, token);
                        }
                    }
                }

                if (!streamLive)
                {
                    SetSweepData(dummyData, targetBand);
                }
            }
            catch (OperationCanceledException)
            {
                // Sweep stopped by user or new sweep started
            }
            finally
            {
                SetSweepingState(false);
            }
        }

        public void CancelDummySweep()
        {
            if (dummySweepCts != null)
            {
                dummySweepCts.Cancel();
                dummySweepCts.Dispose();
                dummySweepCts = null;
            }
        }
    }
}