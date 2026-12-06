using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using static YAESU_FT_891_Front_End.Animations;

namespace YAESU_FT_891_Front_End
{
    public enum Ft891CatFunction
    {
        NONE,
        A_B,
        AC,
        AG,
        AI,
        AM,
        BA,
        BD,
        BI,
        BM,
        BP,
        BS,
        BU,
        BY,
        CH,
        CN,
        CO,
        CS,
        CT,
        EX,
        FA,
        FB,
        GT,
        ID,
        IF,
        IS,
        KP,
        KS,
        LK,
        LM,
        MD,
        ML,
        MR,
        MS,
        MW,
        MX,
        NA,
        NB,
        NL,
        NR,
        NT,
        PA,
        PC,
        PR,
        RA,
        RG,
        RI,
        RM,
        RT,
        SH,
        SQ,
        ST,
        SV,
        TS,
        TX,
        UL,
        UP,
        VX
    }

    public sealed class Ft891CatControlDefinition
    {
        public Ft891CatFunction Function { get; set; }
        public string ShortLabel { get; set; }
        public string CatReadCommand { get; set; }
        public string CatWritePrefix { get; set; }
        public string Description { get; set; }
    }

    public sealed class CatFunctionPickedEventArgs : RoutedEventArgs
    {
        public Ft891CatFunction Function { get; private set; }
        public Ft891CatControlDefinition ControlDefinition { get; private set; }

        public CatFunctionPickedEventArgs(
            RoutedEvent routedEvent,
            Ft891CatFunction function,
            Ft891CatControlDefinition controlDefinition)
            : base(routedEvent)
        {
            Function = function;
            ControlDefinition = controlDefinition;
        }
    }

    public delegate void CatFunctionPickedEventHandler(object sender, CatFunctionPickedEventArgs e);

    public partial class FunctionKeyPickerControl : UserControl
    {
        public static readonly RoutedEvent CatFunctionPickedEvent =
            EventManager.RegisterRoutedEvent(
                "CatFunctionPicked",
                RoutingStrategy.Bubble,
                typeof(CatFunctionPickedEventHandler),
                typeof(FunctionKeyPickerControl));

        public event CatFunctionPickedEventHandler CatFunctionPicked
        {
            add { AddHandler(CatFunctionPickedEvent, value); }
            remove { RemoveHandler(CatFunctionPickedEvent, value); }
        }

        public Ft891CatFunction SelectedFunction { get; private set; }

        private readonly Dictionary<Ft891CatFunction, Tuple<Border, TextBlock>> _ui;
        private readonly Dictionary<Ft891CatFunction, Ft891CatControlDefinition> _catControls;

        public FunctionKeyPickerControl()
        {
            InitializeComponent();

            SelectedFunction = Ft891CatFunction.NONE;

            _ui = new Dictionary<Ft891CatFunction, Tuple<Border, TextBlock>>
            {
                { Ft891CatFunction.A_B, Tuple.Create(ABBorder, ABBorder.Child as TextBlock) },
                { Ft891CatFunction.AC, Tuple.Create(ACBorder, ACBorder.Child as TextBlock) },
                { Ft891CatFunction.AG, Tuple.Create(AGBorder, AGBorder.Child as TextBlock) },
                { Ft891CatFunction.AI, Tuple.Create(AIBorder, AIBorder.Child as TextBlock) },
                { Ft891CatFunction.AM, Tuple.Create(AMBorder, AMBorder.Child as TextBlock) },
                { Ft891CatFunction.BA, Tuple.Create(BABorder, BABorder.Child as TextBlock) },
                { Ft891CatFunction.BD, Tuple.Create(BDBorder, BDBorder.Child as TextBlock) },
                { Ft891CatFunction.BI, Tuple.Create(BIBorder, BIBorder.Child as TextBlock) },
                { Ft891CatFunction.BM, Tuple.Create(BMBorder, BMBorder.Child as TextBlock) },
                { Ft891CatFunction.BP, Tuple.Create(BPBorder, BPBorder.Child as TextBlock) },
                { Ft891CatFunction.BS, Tuple.Create(BSBorder, BSBorder.Child as TextBlock) },
                { Ft891CatFunction.BU, Tuple.Create(BUBorder, BUBorder.Child as TextBlock) },
                { Ft891CatFunction.BY, Tuple.Create(BYBorder, BYBorder.Child as TextBlock) },
                { Ft891CatFunction.CH, Tuple.Create(CHBorder, CHBorder.Child as TextBlock) },
                { Ft891CatFunction.CN, Tuple.Create(CNBorder, CNBorder.Child as TextBlock) },
                { Ft891CatFunction.CO, Tuple.Create(COBorder, COBorder.Child as TextBlock) },
                { Ft891CatFunction.CS, Tuple.Create(CSBorder, CSBorder.Child as TextBlock) },
                { Ft891CatFunction.CT, Tuple.Create(CTBorder, CTBorder.Child as TextBlock) },
                { Ft891CatFunction.EX, Tuple.Create(EXBorder, EXBorder.Child as TextBlock) },
                { Ft891CatFunction.FA, Tuple.Create(FABorder, FABorder.Child as TextBlock) },
                { Ft891CatFunction.FB, Tuple.Create(FBBorder, FBBorder.Child as TextBlock) },
                { Ft891CatFunction.GT, Tuple.Create(GTBorder, GTBorder.Child as TextBlock) },
                { Ft891CatFunction.ID, Tuple.Create(IDBorder, IDBorder.Child as TextBlock) },
                { Ft891CatFunction.IF, Tuple.Create(IFBorder, IFBorder.Child as TextBlock) },
                { Ft891CatFunction.IS, Tuple.Create(ISBorder, ISBorder.Child as TextBlock) },
                { Ft891CatFunction.KP, Tuple.Create(KPBorder, KPBorder.Child as TextBlock) },
                { Ft891CatFunction.KS, Tuple.Create(KSBorder, KSBorder.Child as TextBlock) },
                { Ft891CatFunction.LK, Tuple.Create(LKBorder, LKBorder.Child as TextBlock) },
                { Ft891CatFunction.LM, Tuple.Create(LMBorder, LMBorder.Child as TextBlock) },
                { Ft891CatFunction.MD, Tuple.Create(MDBorder, MDBorder.Child as TextBlock) },
                { Ft891CatFunction.ML, Tuple.Create(MLBorder, MLBorder.Child as TextBlock) },
                { Ft891CatFunction.MR, Tuple.Create(MRBorder, MRBorder.Child as TextBlock) },
                { Ft891CatFunction.MS, Tuple.Create(MSBorder, MSBorder.Child as TextBlock) },
                { Ft891CatFunction.MW, Tuple.Create(MWBorder, MWBorder.Child as TextBlock) },
                { Ft891CatFunction.MX, Tuple.Create(MXBorder, MXBorder.Child as TextBlock) },
                { Ft891CatFunction.NA, Tuple.Create(NABorder, NABorder.Child as TextBlock) },
                { Ft891CatFunction.NB, Tuple.Create(NBBorder, NBBorder.Child as TextBlock) },
                { Ft891CatFunction.NL, Tuple.Create(NLBorder, NLBorder.Child as TextBlock) },
                { Ft891CatFunction.NR, Tuple.Create(NRBorder, NRBorder.Child as TextBlock) },
                { Ft891CatFunction.NT, Tuple.Create(NTBorder, NTBorder.Child as TextBlock) },
                { Ft891CatFunction.PA, Tuple.Create(PABorder, PABorder.Child as TextBlock) },
                { Ft891CatFunction.PC, Tuple.Create(PCBorder, PCBorder.Child as TextBlock) },
                { Ft891CatFunction.PR, Tuple.Create(PRBorder, PRBorder.Child as TextBlock) },
                { Ft891CatFunction.RA, Tuple.Create(RABorder, RABorder.Child as TextBlock) },
                { Ft891CatFunction.RG, Tuple.Create(RGBorder, RGBorder.Child as TextBlock) },
                { Ft891CatFunction.RI, Tuple.Create(RIBorder, RIBorder.Child as TextBlock) },
                { Ft891CatFunction.RM, Tuple.Create(RMBorder, RMBorder.Child as TextBlock) },
                { Ft891CatFunction.RT, Tuple.Create(RTBorder, RTBorder.Child as TextBlock) },
                { Ft891CatFunction.SH, Tuple.Create(SHBorder, SHBorder.Child as TextBlock) },
                { Ft891CatFunction.SQ, Tuple.Create(SQBorder, SQBorder.Child as TextBlock) },
                { Ft891CatFunction.ST, Tuple.Create(STBorder, STBorder.Child as TextBlock) },
                { Ft891CatFunction.SV, Tuple.Create(SVBorder, SVBorder.Child as TextBlock) },
                { Ft891CatFunction.TS, Tuple.Create(TSBorder, TSBorder.Child as TextBlock) },
                { Ft891CatFunction.TX, Tuple.Create(TXBorder, TXBorder.Child as TextBlock) },
                { Ft891CatFunction.UL, Tuple.Create(ULBorder, ULBorder.Child as TextBlock) },
                { Ft891CatFunction.UP, Tuple.Create(UPBorder, UPBorder.Child as TextBlock) },
                { Ft891CatFunction.VX, Tuple.Create(VXBorder, VXBorder.Child as TextBlock) },
                { Ft891CatFunction.NONE, Tuple.Create(CLEARBorder, CLEARBorder.Child as TextBlock) }
            };

            _catControls = new Dictionary<Ft891CatFunction, Ft891CatControlDefinition>
            {
                { Ft891CatFunction.NONE, new Ft891CatControlDefinition { Function = Ft891CatFunction.NONE, ShortLabel = "NONE", Description = "Unassigned" } },
                { Ft891CatFunction.A_B, new Ft891CatControlDefinition { Function = Ft891CatFunction.A_B, ShortLabel = "A/B", CatReadCommand = "FA;", CatWritePrefix = "FB", Description = "VFO A / B" } },
                { Ft891CatFunction.AC, new Ft891CatControlDefinition { Function = Ft891CatFunction.AC, ShortLabel = "TUNER", CatReadCommand = "AC;", CatWritePrefix = "AC", Description = "Antenna Tuner" } },
                { Ft891CatFunction.AG, new Ft891CatControlDefinition { Function = Ft891CatFunction.AG, ShortLabel = "AF GAIN", CatReadCommand = "AG0;", CatWritePrefix = "AG0", Description = "AF Gain" } },
                { Ft891CatFunction.AI, new Ft891CatControlDefinition { Function = Ft891CatFunction.AI, ShortLabel = "AUTO INFO", CatReadCommand = "AI;", CatWritePrefix = "AI", Description = "Auto Information" } },
                { Ft891CatFunction.AM, new Ft891CatControlDefinition { Function = Ft891CatFunction.AM, ShortLabel = "AM WIDE", CatReadCommand = "AM0;", CatWritePrefix = "AM0", Description = "AM Bandwidth" } },
                { Ft891CatFunction.BA, new Ft891CatControlDefinition { Function = Ft891CatFunction.BA, ShortLabel = "B TO A", CatReadCommand = "BA0;", CatWritePrefix = "BA0", Description = "VFO B to A" } },
                { Ft891CatFunction.BD, new Ft891CatControlDefinition { Function = Ft891CatFunction.BD, ShortLabel = "BAND DN", CatReadCommand = "BD0;", CatWritePrefix = "BD0", Description = "Band Down" } },
                { Ft891CatFunction.BI, new Ft891CatControlDefinition { Function = Ft891CatFunction.BI, ShortLabel = "BK-IN", CatReadCommand = "BI0;", CatWritePrefix = "BI0", Description = "Break-In Mode" } },
                { Ft891CatFunction.BM, new Ft891CatControlDefinition { Function = Ft891CatFunction.BM, ShortLabel = "BAND SEL", CatReadCommand = "BM0;", CatWritePrefix = "BM0", Description = "Band Select" } },
                { Ft891CatFunction.BP, new Ft891CatControlDefinition { Function = Ft891CatFunction.BP, ShortLabel = "MAN NOTCH", CatReadCommand = "BP00;", CatWritePrefix = "BP00", Description = "Manual Notch" } },
                { Ft891CatFunction.BS, new Ft891CatControlDefinition { Function = Ft891CatFunction.BS, ShortLabel = "BAND SWAP", CatReadCommand = "BS0;", CatWritePrefix = "BS0", Description = "Band Swap" } },
                { Ft891CatFunction.BU, new Ft891CatControlDefinition { Function = Ft891CatFunction.BU, ShortLabel = "BAND UP", CatReadCommand = "BU0;", CatWritePrefix = "BU0", Description = "Band Up" } },
                { Ft891CatFunction.BY, new Ft891CatControlDefinition { Function = Ft891CatFunction.BY, ShortLabel = "BUSY", CatReadCommand = "BY;", CatWritePrefix = "BY", Description = "Busy Status" } },
                { Ft891CatFunction.CH, new Ft891CatControlDefinition { Function = Ft891CatFunction.CH, ShortLabel = "CH STEP", CatReadCommand = "CH0;", CatWritePrefix = "CH0", Description = "Channel Step" } },
                { Ft891CatFunction.CN, new Ft891CatControlDefinition { Function = Ft891CatFunction.CN, ShortLabel = "CTC/DCS", CatReadCommand = "CN0;", CatWritePrefix = "CN0", Description = "CTCSS / DCS Code" } },
                { Ft891CatFunction.CO, new Ft891CatControlDefinition { Function = Ft891CatFunction.CO, ShortLabel = "CONTOUR/APF", CatReadCommand = "CO0;", CatWritePrefix = "CO0", Description = "Contour / APF" } },
                { Ft891CatFunction.CS, new Ft891CatControlDefinition { Function = Ft891CatFunction.CS, ShortLabel = "CW SPOT", CatReadCommand = "CS0;", CatWritePrefix = "CS0", Description = "CW Spot" } },
                { Ft891CatFunction.CT, new Ft891CatControlDefinition { Function = Ft891CatFunction.CT, ShortLabel = "CTCSS/DCS", CatReadCommand = "CT0;", CatWritePrefix = "CT0", Description = "CTCSS / DCS Mode" } },
                { Ft891CatFunction.EX, new Ft891CatControlDefinition { Function = Ft891CatFunction.EX, ShortLabel = "EX MENU", CatReadCommand = "EX;", CatWritePrefix = "EX", Description = "Extension Menu" } },
                { Ft891CatFunction.FA, new Ft891CatControlDefinition { Function = Ft891CatFunction.FA, ShortLabel = "VFO A", CatReadCommand = "FA;", CatWritePrefix = "FA", Description = "VFO A Frequency" } },
                { Ft891CatFunction.FB, new Ft891CatControlDefinition { Function = Ft891CatFunction.FB, ShortLabel = "VFO B", CatReadCommand = "FB;", CatWritePrefix = "FB", Description = "VFO B Frequency" } },
                { Ft891CatFunction.GT, new Ft891CatControlDefinition { Function = Ft891CatFunction.GT, ShortLabel = "AGC", CatReadCommand = "GT0;", CatWritePrefix = "GT0", Description = "AGC Function" } },
                { Ft891CatFunction.ID, new Ft891CatControlDefinition { Function = Ft891CatFunction.ID, ShortLabel = "CAT ID", CatReadCommand = "ID;", CatWritePrefix = "ID", Description = "Transceiver ID" } },
                { Ft891CatFunction.IF, new Ft891CatControlDefinition { Function = Ft891CatFunction.IF, ShortLabel = "IF INFO", CatReadCommand = "IF;", CatWritePrefix = "IF", Description = "Status / IF Information" } },
                { Ft891CatFunction.IS, new Ft891CatControlDefinition { Function = Ft891CatFunction.IS, ShortLabel = "IF SHIFT", CatReadCommand = "IS0;", CatWritePrefix = "IS0", Description = "IF Shift" } },
                { Ft891CatFunction.KP, new Ft891CatControlDefinition { Function = Ft891CatFunction.KP, ShortLabel = "KEY PITCH", CatReadCommand = "KP0;", CatWritePrefix = "KP0", Description = "CW Key Pitch" } },
                { Ft891CatFunction.KS, new Ft891CatControlDefinition { Function = Ft891CatFunction.KS, ShortLabel = "KEY SPEED", CatReadCommand = "KS;", CatWritePrefix = "KS", Description = "CW Keyer Speed" } },
                { Ft891CatFunction.LK, new Ft891CatControlDefinition { Function = Ft891CatFunction.LK, ShortLabel = "LOCK", CatReadCommand = "LK0;", CatWritePrefix = "LK0", Description = "Lock" } },
                { Ft891CatFunction.LM, new Ft891CatControlDefinition { Function = Ft891CatFunction.LM, ShortLabel = "LOAD MEM", CatReadCommand = "LM0;", CatWritePrefix = "LM0", Description = "Load Memory" } },
                { Ft891CatFunction.MD, new Ft891CatControlDefinition { Function = Ft891CatFunction.MD, ShortLabel = "MODE", CatReadCommand = "MD0;", CatWritePrefix = "MD0", Description = "Operating Mode" } },
                { Ft891CatFunction.ML, new Ft891CatControlDefinition { Function = Ft891CatFunction.ML, ShortLabel = "MONI LVL", CatReadCommand = "ML0;", CatWritePrefix = "ML0", Description = "Monitor Level" } },
                { Ft891CatFunction.MR, new Ft891CatControlDefinition { Function = Ft891CatFunction.MR, ShortLabel = "MEM READ", CatReadCommand = "MR0;", CatWritePrefix = "MR0", Description = "Memory Channel Read" } },
                { Ft891CatFunction.MS, new Ft891CatControlDefinition { Function = Ft891CatFunction.MS, ShortLabel = "METER", CatReadCommand = "MS0;", CatWritePrefix = "MS0", Description = "Meter Function" } },
                { Ft891CatFunction.MW, new Ft891CatControlDefinition { Function = Ft891CatFunction.MW, ShortLabel = "MEM WRITE", CatReadCommand = "MW0;", CatWritePrefix = "MW0", Description = "Memory Channel Write" } },
                { Ft891CatFunction.MX, new Ft891CatControlDefinition { Function = Ft891CatFunction.MX, ShortLabel = "MOX", CatReadCommand = "MX;", CatWritePrefix = "MX", Description = "MOX Transmit" } },
                { Ft891CatFunction.NA, new Ft891CatControlDefinition { Function = Ft891CatFunction.NA, ShortLabel = "NARROW", CatReadCommand = "NA0;", CatWritePrefix = "NA0", Description = "Narrow Selection" } },
                { Ft891CatFunction.NB, new Ft891CatControlDefinition { Function = Ft891CatFunction.NB, ShortLabel = "NB", CatReadCommand = "NB0;", CatWritePrefix = "NB0", Description = "Noise Blanker" } },
                { Ft891CatFunction.NL, new Ft891CatControlDefinition { Function = Ft891CatFunction.NL, ShortLabel = "NB LEVEL", CatReadCommand = "NL0;", CatWritePrefix = "NL0", Description = "Noise Blanker Level" } },
                { Ft891CatFunction.NR, new Ft891CatControlDefinition { Function = Ft891CatFunction.NR, ShortLabel = "DNR", CatReadCommand = "NR0;", CatWritePrefix = "NR0", Description = "Noise Reduction" } },
                { Ft891CatFunction.NT, new Ft891CatControlDefinition { Function = Ft891CatFunction.NT, ShortLabel = "NOTCH", CatReadCommand = "NT0;", CatWritePrefix = "NT0", Description = "Auto Notch" } },
                { Ft891CatFunction.PA, new Ft891CatControlDefinition { Function = Ft891CatFunction.PA, ShortLabel = "IPO/AMP", CatReadCommand = "PA0;", CatWritePrefix = "PA0", Description = "Preamp / IPO" } },
                { Ft891CatFunction.PC, new Ft891CatControlDefinition { Function = Ft891CatFunction.PC, ShortLabel = "TX PWR", CatReadCommand = "PC;", CatWritePrefix = "PC", Description = "Power Control" } },
                { Ft891CatFunction.PR, new Ft891CatControlDefinition { Function = Ft891CatFunction.PR, ShortLabel = "PROC", CatReadCommand = "PR0;", CatWritePrefix = "PR0", Description = "Speech Processor" } },
                { Ft891CatFunction.RA, new Ft891CatControlDefinition { Function = Ft891CatFunction.RA, ShortLabel = "ATT", CatReadCommand = "RA0;", CatWritePrefix = "RA0", Description = "RF Attenuator" } },
                { Ft891CatFunction.RG, new Ft891CatControlDefinition { Function = Ft891CatFunction.RG, ShortLabel = "RF GAIN", CatReadCommand = "RG0;", CatWritePrefix = "RG0", Description = "RF Gain" } },
                { Ft891CatFunction.RI, new Ft891CatControlDefinition { Function = Ft891CatFunction.RI, ShortLabel = "RPT SHIFT", CatReadCommand = "RI0;", CatWritePrefix = "RI0", Description = "Repeater Shift" } },
                { Ft891CatFunction.RM, new Ft891CatControlDefinition { Function = Ft891CatFunction.RM, ShortLabel = "MTR MODE", CatReadCommand = "RM0;", CatWritePrefix = "RM0", Description = "Read Meter" } },
                { Ft891CatFunction.RT, new Ft891CatControlDefinition { Function = Ft891CatFunction.RT, ShortLabel = "CLAR", CatReadCommand = "RT0;", CatWritePrefix = "RT0", Description = "RX Clarifier" } },
                { Ft891CatFunction.SH, new Ft891CatControlDefinition { Function = Ft891CatFunction.SH, ShortLabel = "WIDTH", CatReadCommand = "SH0;", CatWritePrefix = "SH0", Description = "DSP Filter Width" } },
                { Ft891CatFunction.SQ, new Ft891CatControlDefinition { Function = Ft891CatFunction.SQ, ShortLabel = "SQUELCH", CatReadCommand = "SQ0;", CatWritePrefix = "SQ0", Description = "Squelch Level" } },
                { Ft891CatFunction.ST, new Ft891CatControlDefinition { Function = Ft891CatFunction.ST, ShortLabel = "SPLIT", CatReadCommand = "ST0;", CatWritePrefix = "ST0", Description = "Split Operation" } },
                { Ft891CatFunction.SV, new Ft891CatControlDefinition { Function = Ft891CatFunction.SV, ShortLabel = "SWAP VFO", CatReadCommand = "SV;", CatWritePrefix = "SV", Description = "Swap VFO A/B" } },
                { Ft891CatFunction.TS, new Ft891CatControlDefinition { Function = Ft891CatFunction.TS, ShortLabel = "TX STOP", CatReadCommand = "TS;", CatWritePrefix = "TS", Description = "TX Set / Stop" } },
                { Ft891CatFunction.TX, new Ft891CatControlDefinition { Function = Ft891CatFunction.TX, ShortLabel = "TX SET", CatReadCommand = "TX;", CatWritePrefix = "TX", Description = "Transmit Status / Control" } },
                { Ft891CatFunction.UL, new Ft891CatControlDefinition { Function = Ft891CatFunction.UL, ShortLabel = "PLL LOCK", CatReadCommand = "UL;", CatWritePrefix = "UL", Description = "PLL Unlock Status" } },
                { Ft891CatFunction.UP, new Ft891CatControlDefinition { Function = Ft891CatFunction.UP, ShortLabel = "MIC UP", CatReadCommand = "UP;", CatWritePrefix = "UP", Description = "Microphone Up" } },
                { Ft891CatFunction.VX, new Ft891CatControlDefinition { Function = Ft891CatFunction.VX, ShortLabel = "VOX", CatReadCommand = "VX;", CatWritePrefix = "VX", Description = "VOX Control" } }
            };
        }

        private void ControlBorder_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var border = sender as Border;
            if (border == null || border.Tag == null)
                return;

            Ft891CatFunction function;
            if (!Enum.TryParse(border.Tag.ToString(), out function))
                return;

            SelectedFunction = function;
            HighlightSelection(function);

            var definition = _catControls[function];
            RaiseEvent(new CatFunctionPickedEventArgs(CatFunctionPickedEvent, function, definition));

            FadoutUserControl(this);
        }

        private void HighlightSelection(Ft891CatFunction selected)
        {
            foreach (var kvp in _ui)
            {
                bool isClear = kvp.Key == Ft891CatFunction.NONE;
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