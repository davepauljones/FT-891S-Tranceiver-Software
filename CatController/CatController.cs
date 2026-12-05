using FT891S_CatControl;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace YAESU_FT_891_Front_End
{
    public class CatController
    {
        private SerialPort catControllerSerialPort;
        private readonly StringBuilder _rxBuffer = new StringBuilder();
        private bool _isUpdatingUiFromSerial = false;

        // Simulated Radio State
        private long _vfoAFreq = 14250000;
        private string _modeHex = "2"; // 2 = USB
        private int _txPower = 25;
        //private int _afGain = 120;
        //private int _rfGain = 30;
        private int _sMeter = 85;
        private int _nbMode = 0;
        private int _nrMode = 0;
        private int _fastStep = 0;

        MainWindow mainWindow;
        String catControllerComPortName;

        public CatController(MainWindow mainWindow)
        {
            this.mainWindow = mainWindow;
        }


        private void Init_ComPort()
        {
            if (catControllerSerialPort != null && catControllerSerialPort.IsOpen)
            {
                DisconnectCATControllerSerialPort();
                return;
            }

            if (catControllerSerialPort != null)
            {
                Console.WriteLine("Error connecting to com port.");
                return;
            }

            try
            {
                catControllerSerialPort = new SerialPort(catControllerComPortName, 38400, Parity.None, 8, StopBits.One)
                {
                    Encoding = Encoding.ASCII,
                    // Note: Opening the port on M5Stack/ESP32 usually toggles DTR/RTS and reboots the M5Stack,
                    // allowing you to catch its boot-up FA/MD/PC commands immediately.
                    DtrEnable = true,
                    RtsEnable = true
                };
                catControllerSerialPort.DataReceived += SerialPort_DataReceived;
                catControllerSerialPort.Open();

                mainWindow.CATControllerComportTextBlock.Text = catControllerSerialPort.PortName;
                mainWindow.CATControllerComportGreenRectangle.Opacity = 0.5;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to open port: {ex.Message}");
            }
        }

        public void DisconnectCATControllerSerialPort()
        {
            if (catControllerSerialPort != null)
            {
                catControllerSerialPort.DataReceived -= SerialPort_DataReceived;
                if (catControllerSerialPort.IsOpen) catControllerSerialPort.Close();
                catControllerSerialPort.Dispose();
                catControllerSerialPort = null;
            }
            mainWindow.CATControllerComportTextBlock.Text = catControllerSerialPort.PortName;
            mainWindow.CATControllerComportGreenRectangle.Opacity = 0.2;
        }

        public void ConnectToCATControllerComPort(String catControllerComPortName)
        {
            this.catControllerComPortName = catControllerComPortName;
            Init_ComPort();
        }

        // =========================================================================
        // SERIAL RX & CAT SIMULATOR ENGINE
        // =========================================================================

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (catControllerSerialPort == null || !catControllerSerialPort.IsOpen) return;

            try
            {
                string incoming = catControllerSerialPort.ReadExisting();
                lock (_rxBuffer)
                {
                    foreach (char c in incoming)
                    {
                        if (c == '\r' || c == '\n') continue;

                        if (c == ';')
                        {
                            string cmd = _rxBuffer.ToString();
                            _rxBuffer.Clear();
                            if (cmd.Length >= 2)
                            {
                                mainWindow.Dispatcher.BeginInvoke(new Action(() => ProcessCatCommand(cmd)));
                            }
                        }
                        else
                        {
                            _rxBuffer.Append(c);
                        }
                    }
                }
            }
            catch { /* Port closed during read */ }
        }

        private async void ProcessCatCommand(string cmd)
        {
            string opCode = cmd.Substring(0, 2);
            string payload = cmd.Length > 2 ? cmd.Substring(2) : "";
            bool isRoutinePoll = false;

            switch (opCode)
            {
                case "BY": // Busy status read
                    isRoutinePoll = true;
                    SendCat("BY00;", isRoutinePoll);
                    break;

                case "ID": // Radio ID read (FT-891 = 0650)
                    isRoutinePoll = true;
                    SendCat("ID0650;", isRoutinePoll);
                    break;

                case "FA": // VFO A Frequency
                    if (payload.Length == 0)
                    {
                        isRoutinePoll = true;
                        SendCat($"FA{_vfoAFreq:D9};", isRoutinePoll);
                    }
                    else if (long.TryParse(payload, out long newFreq))
                    {
                        _vfoAFreq = newFreq;
                        //UpdateUi(() => TxtFreqA.Text = _vfoAFreq.ToString());
                    }
                    break;

                case "MD": // Operating Mode (e.g., MD0; is read, MD02; is set)
                    if (payload.Length == 1)
                    {
                        isRoutinePoll = true;
                        SendCat($"MD0{_modeHex};", isRoutinePoll);
                    }
                    else if (payload.Length >= 2)
                    {
                        _modeHex = payload.Substring(1, 1).ToUpper();
                        //UpdateUi(() => SelectModeByTag(_modeHex));
                    }
                    break;

                case "PC": // TX Power (PC; is read, PC025; is set)
                    if (payload.Length == 0)
                    {
                        isRoutinePoll = true;
                        SendCat($"PC{_txPower:D3};", isRoutinePoll);
                    }
                    else if (int.TryParse(payload, out int newPwr))
                    {
                        _txPower = newPwr;
                        //UpdateUi(() => SldPower.Value = _txPower);
                    }
                    break;

                case "RM": // Meter Read (RM0; S-meter, RM5; PO meter)
                    isRoutinePoll = true;
                    if (payload == "5")
                        SendCat("RM5000;", isRoutinePoll); // 000 = Not transmitting
                    else
                        SendCat($"RM1{_sMeter:D3};", isRoutinePoll);
                    break;

                //case "AG": // AF Gain (AG0; read)
                //    isRoutinePoll = true;
                //    SendCat($"AG0{_afGain:D3};", isRoutinePoll);
                //    break;
                case "AG": // AF Gain: AG0; is read, AG0xxx; is set
                    if (payload.Length <= 1)
                    {
                        isRoutinePoll = true;
                        SendCat($"AG0{FT891S_CatManager.currentRadioState.AFGain:D3};", isRoutinePoll);
                    }
                    else
                    {
                        // Payload format from setAFGain is "0" + 3-digit gain (e.g., "0150")
                        string numPart = payload.Length >= 4 ? payload.Substring(1, 3) : payload;
                        if (int.TryParse(numPart, out int newAf))
                        {
                            if (newAf < 0) newAf = 0;
                            if (newAf > 255) newAf = 255;
                            FT891S_CatManager.currentRadioState.AFGain = newAf;
                            isRoutinePoll = false; // Show write commands even when hiding routine polls
                            UpdateUi(async() =>
                            {
                                FT891S_CatManager.currentRadioState.AFGain = Math.Min(Math.Max(FT891S_CatManager.currentRadioState.AFGain, 0), 255);

                                if (FT891S_CatManager.currentRadioState.AFGain == 0)
                                    mainWindow.AFGainTextBlock.Foreground = new SolidColorBrush(Colors.Red);
                                else
                                    mainWindow.Foreground = new SolidColorBrush(Colors.White);

                                mainWindow.AFGainTextBlock.Text = FT891S_CatManager.currentRadioState.AFGain.ToString() + " AF";

                                await mainWindow._catManager.SendCatCommandAsync("AG", new object[] { 0, FT891S_CatManager.currentRadioState.AFGain }, mainWindow._catManager.OutGoingDataLoopDelay);
                            });
                        }
                    }
                    break;

                case "RG": // RF Gain (RG0; read)
                    if (payload.Length <= 1)
                    {
                        isRoutinePoll = true;
                        SendCat($"RG0{FT891S_CatManager.currentRadioState.RFGain:D3};", isRoutinePoll);
                    }
                    else
                    {
                        // Payload format from setRFGain is "0" + 3-digit gain (e.g., "0150")
                        string numPart = payload.Length >= 4 ? payload.Substring(1, 3) : payload;
                        if (int.TryParse(numPart, out int newRf))
                        {
                            if (newRf < 0) newRf = 0;
                            if (newRf > FT891S_CatManager.currentRadioState.RFGainMaxValue) newRf = FT891S_CatManager.currentRadioState.RFGainMaxValue;

                            FT891S_CatManager.currentRadioState.RFGain = newRf;
                            isRoutinePoll = false; // Show write commands even when hiding routine polls
                            UpdateUi(async () =>
                            {
                                FT891S_CatManager.currentRadioState.RFGain = Math.Min(Math.Max(FT891S_CatManager.currentRadioState.RFGain, 0), FT891S_CatManager.currentRadioState.RFGainMaxValue);

                                if (FT891S_CatManager.currentRadioState.RFGain == 0)
                                    mainWindow.RFGainTextBlock.Foreground = new SolidColorBrush(Colors.Red);
                                else
                                    mainWindow.Foreground = new SolidColorBrush(Colors.White);

                                mainWindow.RFGainTextBlock.Text = FT891S_CatManager.currentRadioState.RFGain.ToString() + " RF";

                                await mainWindow._catManager.SendCatCommandAsync("RG", new object[] { 0, FT891S_CatManager.currentRadioState.RFGain }, mainWindow._catManager.OutGoingDataLoopDelay);
                            });
                        }
                    }
                    break;

                case "NB": // Noise Blanker (NB0; read)
                    isRoutinePoll = true;
                    SendCat($"NB0{_nbMode};", isRoutinePoll);
                    break;

                case "NR": // DNR (NR0; read)
                    isRoutinePoll = true;
                    SendCat($"NR0{_nrMode};", isRoutinePoll);
                    break;

                case "FS": // Fast Step (FS; read)
                    isRoutinePoll = true;
                    SendCat($"FS{_fastStep};", isRoutinePoll);
                    break;
            }

            //AppendLog($"M5 -> PC : {cmd};", !isRoutinePoll);
        }

        private void UpdateUi(Action action)
        {
            _isUpdatingUiFromSerial = true;
            try { action(); }
            finally { _isUpdatingUiFromSerial = false; }
        }

        private void SendCat(string message, bool isRoutinePoll = false)
        {
            if (catControllerSerialPort == null || !catControllerSerialPort.IsOpen) return;
            try
            {
                catControllerSerialPort.Write(message);
                //AppendLog($"PC -> M5 : {message}", !isRoutinePoll);
            }
            catch (Exception ex)
            {
                //AppendLog($"[TX Error] {ex.Message}", true);
            }
        }
    }
}