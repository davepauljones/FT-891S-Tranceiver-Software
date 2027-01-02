using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using static YAESU_FT_891_Front_End.Animations;

namespace YAESU_FT_891_Front_End
{
    public enum Displays
    {
        NONE,
        BootUp,
        MainWaterfall,
        StationScope,
        NoiseFilters,
        MorseCode,
        DigitalVoiceSystem,
        SWRBandSweep
    }

    public sealed class Ft891CatControlDefinition
    {
        public Displays Display { get; set; }
        public string ShortLabel { get; set; }
        public string CatReadCommand { get; set; }
        public string CatWritePrefix { get; set; }
        public string Description { get; set; }
    }

    public sealed class CatFunctionPickedEventArgs : RoutedEventArgs
    {
        public Displays Display { get; private set; }
        public Ft891CatControlDefinition ControlDefinition { get; private set; }

        public CatFunctionPickedEventArgs(
            RoutedEvent routedEvent,
            Displays display,
            Ft891CatControlDefinition controlDefinition)
            : base(routedEvent)
        {
            Display = display;
            ControlDefinition = controlDefinition;
        }
    }

    public delegate void CatFunctionPickedEventHandler(object sender, CatFunctionPickedEventArgs e);

    public partial class DisplayPickerControl : UserControl
    {
        public static readonly RoutedEvent CatFunctionPickedEvent =
            EventManager.RegisterRoutedEvent(
                "CatFunctionPicked",
                RoutingStrategy.Bubble,
                typeof(CatFunctionPickedEventHandler),
                typeof(DisplayPickerControl));

        public event CatFunctionPickedEventHandler CatFunctionPicked
        {
            add { AddHandler(CatFunctionPickedEvent, value); }
            remove { RemoveHandler(CatFunctionPickedEvent, value); }
        }

        public Displays SelectedDisplay { get; private set; }

        private readonly Dictionary<Displays, Tuple<Border, TextBlock>> _ui;
        private readonly Dictionary<Displays, Ft891CatControlDefinition> _catControls;

        public DisplayPickerControl()
        {
            InitializeComponent();

            SelectedDisplay = Displays.NONE;

            _ui = new Dictionary<Displays, Tuple<Border, TextBlock>>
            {
                { Displays.BootUp, Tuple.Create(BootUpBorder, BootUpBorder.Child as TextBlock) },
                { Displays.MainWaterfall, Tuple.Create(MainWaterfallBorder, MainWaterfallBorder.Child as TextBlock) },
                { Displays.StationScope, Tuple.Create(StationScopeBorder, StationScopeBorder.Child as TextBlock) },
                
                { Displays.NoiseFilters, Tuple.Create(NoiseFiltersBorder, NoiseFiltersBorder.Child as TextBlock) },
                { Displays.MorseCode, Tuple.Create(MorseCodeBorder, MorseCodeBorder.Child as TextBlock) },
                { Displays.DigitalVoiceSystem, Tuple.Create(DigitalVoiceSystemBorder, DigitalVoiceSystemBorder.Child as TextBlock) },
                { Displays.SWRBandSweep, Tuple.Create(SWRBandSweepBorder, SWRBandSweepBorder.Child as TextBlock) },

                { Displays.NONE, Tuple.Create(CLEARBorder, CLEARBorder.Child as TextBlock) }
            };

            _catControls = new Dictionary<Displays, Ft891CatControlDefinition>
            {
                { Displays.NONE, new Ft891CatControlDefinition { Display = Displays.NONE, ShortLabel = "NONE", Description = "Unassigned" } },
                { Displays.BootUp, new Ft891CatControlDefinition { Display = Displays.BootUp, ShortLabel = "BootUp", CatReadCommand = "FA;", CatWritePrefix = "FB", Description = "Boot Up" } },
                { Displays.MainWaterfall, new Ft891CatControlDefinition { Display = Displays.MainWaterfall, ShortLabel = "Waterfall", CatReadCommand = "FA;", CatWritePrefix = "FB", Description = "Boot Up" } },
                { Displays.StationScope, new Ft891CatControlDefinition { Display = Displays.StationScope, ShortLabel = "StationScope", CatReadCommand = "FA;", CatWritePrefix = "FB", Description = "Station Scope" } },
                { Displays.NoiseFilters, new Ft891CatControlDefinition { Display = Displays.NoiseFilters, ShortLabel = "NoiseFilters", CatReadCommand = "FA;", CatWritePrefix = "FB", Description = "Noise Filters" } },
                { Displays.MorseCode, new Ft891CatControlDefinition { Display = Displays.MorseCode, ShortLabel = "MorseCode", CatReadCommand = "FA;", CatWritePrefix = "FB", Description = "Morse Code" } },
                { Displays.DigitalVoiceSystem, new Ft891CatControlDefinition { Display = Displays.DigitalVoiceSystem, ShortLabel = "VoiceSystem", CatReadCommand = "FA;", CatWritePrefix = "FB", Description = "Voice System" } },
                { Displays.SWRBandSweep, new Ft891CatControlDefinition { Display = Displays.SWRBandSweep, ShortLabel = "SWRSweep", CatReadCommand = "FA;", CatWritePrefix = "FB", Description = "SWR Sweep" } }
            };
        }

        private void ControlBorder_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            if (border == null || border.Tag == null)
                return;

            Displays display;
            if (!Enum.TryParse(border.Tag.ToString(), out display))
                return;

            SelectedDisplay = display;
            HighlightSelection(display);

            var definition = _catControls[display];
            RaiseEvent(new CatFunctionPickedEventArgs(CatFunctionPickedEvent, display, definition));

            FadoutUserControl(this);
        }

        private void HighlightSelection(Displays selected)
        {
            foreach (var kvp in _ui)
            {
                bool isClear = kvp.Key == Displays.NONE;
                bool isSelected = kvp.Key == selected;
                var border = kvp.Value.Item1;
                var text = kvp.Value.Item2;

                border.Background = isSelected
                    ? Brushes.DodgerBlue
                    : (isClear ? Brushes.Gray : Brushes.LightGray);

                if (text != null)
                {
                    text.Foreground = isSelected || isClear
                        ? Brushes.White
                        : Brushes.Black;
                }
            }
        }
    }
}