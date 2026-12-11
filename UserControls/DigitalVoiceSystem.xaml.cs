using CWDecoder;
using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace YAESU_FT_891_Front_End
{
    /// <summary>
    /// Interaction logic for MorseCode.xaml
    /// </summary>
    public enum DvsRecordState
    {
        Stopped = 0,
        RecordingCh1 = 1,
        RecordingCh2 = 2,
        RecordingCh3 = 3,
        RecordingCh4 = 4,
        RecordingCh5 = 5
    }
    public enum DvsPlaybackState
    {
        Stopped = 0,
        PlayingCh1 = 1,
        PlayingCh2 = 2,
        PlayingCh3 = 3,
        PlayingCh4 = 4,
        PlayingCh5 = 5
    }
    public enum LoadMessage
    {
        DVS_RecordingStop,
        DVS_CH1_RecordingStartStop,
        DVS_CH2_RecordingStartStop,
        DVS_CH3_RecordingStartStop,
        DVS_CH4_RecordingStartStop,
        DVS_CH5_RecordingStartStop
    }
    public enum PlayBack
    {
        DVS_PlaybackStop,
        DVS_CH1_PlaybackStart,
        DVS_CH2_PlaybackStart,
        DVS_CH3_PlaybackStart,
        DVS_CH4_PlaybackStart,
        DVS_CH5_PlaybackStart
    }
    public class DigitalVoiceSystemClass
    {
        public int Slot {  get; set; }
        public String RecordText { get; set; }
        public TimeSpan RecordingDuration { get; set; }

    }
    public partial class DigitalVoiceSystem : UserControl
    {
        public CWDecoderEngine decoder;

        private readonly DispatcherTimer uiTelemetryTimer;
        private double latestPower;
        private bool hasPendingPower;
        private CWDecoderDiagnostic latestDiagnostic;
        private bool hasPendingDiagnostic;

        public DigitalVoiceSystem()
        {
            InitializeComponent();

            uiTelemetryTimer = new DispatcherTimer(DispatcherPriority.Background)
            {
                Interval = TimeSpan.FromMilliseconds(60)
            };
            uiTelemetryTimer.Tick += UiTelemetryTimer_Tick;
            uiTelemetryTimer.Start();

            Init_MorseCode();
        }

        private void Init_MorseCode()
        {

        }

        

        private void Decoder_SignalPowerUpdated(object sender, double power)
        {
            latestPower = power;
            Volatile.Write(ref hasPendingPower, true);
        }

        private void Decoder_DiagnosticUpdated(object sender, CWDecoderDiagnostic diag)
        {
            latestDiagnostic = diag;
            Volatile.Write(ref hasPendingDiagnostic, true);
        }

        private void UiTelemetryTimer_Tick(object sender, EventArgs e)
        {
           
        }

        private void MorseCodeButtons_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            var code = border.Tag.ToString();
            uint switchValue = uint.Parse(code);

            ButtonSelection(Convert.ToByte(switchValue));
        }

        public void ButtonSelection(byte buttonClicked)
        {
            //if (buttonClicked != ScanBands._START && buttonClicked != ScanBands._STOP)
            //{
            //    if (IsScanning) return;
            //    mainWindow._160MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            //    mainWindow._80MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            //    mainWindow._40MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            //    mainWindow._30MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            //    mainWindow._20MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            //    mainWindow._15MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            //    mainWindow._12MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            //    mainWindow._11MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            //    mainWindow._10MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            //    mainWindow._6MATextBlock.Foreground = new SolidColorBrush(Colors.White);
            //}

            //switch (buttonClicked)
            //{
            //    case ScanBands._160M:
            //}

            if (decoder.IsRunning)
            {
                decoder.Stop();
            }
            else
            {
                
                decoder.Start();
            }
        }

        private void DvsButtons_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void DvsTransportButtons_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }
    }
}