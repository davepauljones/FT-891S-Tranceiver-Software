using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using static YAESU_FT_891_Front_End.Animations;

namespace YAESU_FT_891_Front_End
{
    // Custom arguments to carry our band change data to the MainWindow
    public class StepChangedEventArgs : RoutedEventArgs
    {
        public byte SelectedStep { get; }
        public long SelectedFrequency { get; }

        public StepChangedEventArgs(RoutedEvent routedEvent, byte step, long frequency) : base(routedEvent)
        {
            SelectedStep = step;
            SelectedFrequency = frequency;
        }
    }

    public delegate void StepChangedEventHandler(object sender, StepChangedEventArgs e);

    public partial class StepUserControl : UserControl
    {
        public struct Steps
        {
            public const byte _1 = 0;
            public const byte _10 = 1;
            public const byte _100 = 2;
            public const byte _500 = 3;
            public const byte _1K = 4;
            public const byte _2P5K = 5;
            public const byte _5K = 6;
            public const byte _6P25K = 7;
            public const byte _10K = 8;
            public const byte _12P5K = 9;
            public const byte _25K = 10;
            public const byte _100K = 11;
        }

        // --- ROUTED EVENT REGISTRATION ---
        public static readonly RoutedEvent StepChangedEvent = EventManager.RegisterRoutedEvent(
            "StepChanged", RoutingStrategy.Bubble, typeof(StepChangedEventHandler), typeof(StepUserControl));

        public event StepChangedEventHandler StepChanged
        {
            add => AddHandler(StepChangedEvent, value);
            remove => RemoveHandler(StepChangedEvent, value);
        }
        // ----------------------------------

        public static byte currentStep = Steps._1K;
        public static long currentStepFrequency = 14000000;

        public StepUserControl()
        {
            InitializeComponent();

            _1KHzBorder.Background = new SolidColorBrush(Colors.DodgerBlue);
            _1KHzTextBlock.Foreground = new SolidColorBrush(Colors.White);
        }

        private void StepWindowCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            var code = border.Tag.ToString();
            uint switchValue = uint.Parse(code);

            ChangeStep(Convert.ToByte(switchValue));
        }


        public void ChangeStep(byte step)
        {
            // Reset all borders and labels using the XAML control names
            Border[] stepBorders =
            {
                _1HzBorder,
                _10HzBorder,
                _100HzBorder,
                _500HzBorder,
                _1KHzBorder,
                _2P5KHzBorder,
                _5KHzBorder,
                _6P25KHzBorder,
                _10KHzBorder,
                _12P5KHzBorder,
                _25KHzBorder,
                _100KHzBorder
            };

            TextBlock[] stepTextBlocks =
            {
                _1HzTextBlock,
                _10HzTextBlock,
                _100HzTextBlock,
                _500HzTextBlock,
                _1KHzTextBlock,
                _2P5KHzTextBlock,
                _5KHzTextBlock,
                _6P25KHzTextBlock,
                _10KHzTextBlock,
                _12P5KHzTextBlock,
                _25KHzTextBlock,
                _100KHzTextBlock
            };

            // Reset appearance
            foreach (Border border in stepBorders)
                border.Background = Brushes.LightGray;

            foreach (TextBlock textBlock in stepTextBlocks)
                textBlock.Foreground = Brushes.Black;

            // Select the requested tuning step
            Border selectedBorder;
            TextBlock selectedTextBlock;

            switch (step)
            {
                case Steps._1:
                    currentStepFrequency = 1;
                    selectedBorder = _1HzBorder;
                    selectedTextBlock = _1HzTextBlock;
                    break;

                case Steps._10:
                    currentStepFrequency = 10;
                    selectedBorder = _10HzBorder;
                    selectedTextBlock = _10HzTextBlock;
                    break;

                case Steps._100:
                    currentStepFrequency = 100;
                    selectedBorder = _100HzBorder;
                    selectedTextBlock = _100HzTextBlock;
                    break;

                case Steps._500:
                    currentStepFrequency = 500;
                    selectedBorder = _500HzBorder;
                    selectedTextBlock = _500HzTextBlock;
                    break;

                case Steps._1K:
                    currentStepFrequency = 1000;
                    selectedBorder = _1KHzBorder;
                    selectedTextBlock = _1KHzTextBlock;
                    break;

                case Steps._2P5K:
                    currentStepFrequency = 2500;
                    selectedBorder = _2P5KHzBorder;
                    selectedTextBlock = _2P5KHzTextBlock;
                    break;

                case Steps._5K:
                    currentStepFrequency = 5000;
                    selectedBorder = _5KHzBorder;
                    selectedTextBlock = _5KHzTextBlock;
                    break;

                case Steps._6P25K:
                    currentStepFrequency = 6250;
                    selectedBorder = _6P25KHzBorder;
                    selectedTextBlock = _6P25KHzTextBlock;
                    break;

                case Steps._10K:
                    currentStepFrequency = 10000;
                    selectedBorder = _10KHzBorder;
                    selectedTextBlock = _10KHzTextBlock;
                    break;

                case Steps._12P5K:
                    currentStepFrequency = 12500;
                    selectedBorder = _12P5KHzBorder;
                    selectedTextBlock = _12P5KHzTextBlock;
                    break;

                case Steps._25K:
                    currentStepFrequency = 25000;
                    selectedBorder = _25KHzBorder;
                    selectedTextBlock = _25KHzTextBlock;
                    break;

                case Steps._100K:
                    currentStepFrequency = 100000;
                    selectedBorder = _100KHzBorder;
                    selectedTextBlock = _100KHzTextBlock;
                    break;

                default:
                    step = Steps._1K;
                    currentStepFrequency = 1000;
                    selectedBorder = _1KHzBorder;
                    selectedTextBlock = _1KHzTextBlock;
                    break;
            }

            // Highlight selected step
            selectedBorder.Background = Brushes.DodgerBlue;
            selectedTextBlock.Foreground = Brushes.White;

            currentStep = step;

            // Raise event to MainWindow
            RaiseEvent(new StepChangedEventArgs(
                StepChangedEvent,
                currentStep,
                currentStepFrequency));

            FadoutUserControl(this);
        }

    }
}