using System;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;

namespace PROJECT__4
{
    public partial class DASHBOARD_FORM : Form
    {
        int vpb_sy, vpb_ly;
        int TempL, HumL;
        string Temp, Hum, TempResult, HumResult;
        float TempToProgressBar;
        int ChartLimit = 30;
        string StrSerialIn, StrSerialInRam;

        public DASHBOARD_FORM()
        {
            InitializeComponent();
        }

        private void DASHBOARD_FORM_Load(object sender, EventArgs e)
        {
            this.CenterToScreen();
            CONNECTION_PANEL.Focus();
            HUMIDITY_PROGRESS_BAR.Value = 0;
            BAUDRATE_COMBOBOX.Items.AddRange(new string[] { "9600", "115200" });

            if (BAUDRATE_COMBOBOX.Items.Count > 0)
            {
                BAUDRATE_COMBOBOX.SelectedIndex = 0;
            }

            for (int i = 0; i <= 30; i++)
            {
                HUMIDITY_CHART.Series["Humidity"].Points.AddY(0);
                if (HUMIDITY_CHART.Series[0].Points.Count == ChartLimit)
                {
                    HUMIDITY_CHART.Series[0].Points.RemoveAt(0);
                }

                TEMPERATURE_CHART.Series["Temperature"].Points.AddY(0);
                if (TEMPERATURE_CHART.Series[0].Points.Count == ChartLimit)
                {
                    TEMPERATURE_CHART.Series[0].Points.RemoveAt(0);
                }
            }

            HUMIDITY_CHART.ChartAreas[0].AxisY.Maximum = 180;
            HUMIDITY_CHART.ChartAreas[0].AxisY.Minimum = -20;
            HUMIDITY_CHART.ChartAreas[0].AxisX.LabelStyle.Enabled = false;
            TEMPERATURE_CHART.ChartAreas[0].AxisY.Maximum = 70;
            TEMPERATURE_CHART.ChartAreas[0].AxisY.Minimum = -10;
            TEMPERATURE_CHART.ChartAreas[0].AxisX.LabelStyle.Enabled = false;

            ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX.Height = 0;
        }

        private void SCAN_PORT_BUTTON_Click(object sender, EventArgs e)
        {
            CONNECTION_PANEL.Focus();
            if (STATUS_LABEL.Text == "Status : Connected")
            {
                MessageBox.Show("Connection in progress, please Disconnect to scan the new port.", "Warning !!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SCAN_PORT_COMBOBOX.Items.Clear();
            string[] myPort = SerialPort.GetPortNames();
            SCAN_PORT_COMBOBOX.Items.AddRange(myPort);

            if (SCAN_PORT_COMBOBOX.Items.Count > 0)
            {
                SCAN_PORT_COMBOBOX.SelectedIndex = 0;
                CONNECT_BUTTON.Enabled = true;
                SCAN_PORT_COMBOBOX.DroppedDown = true;
            }
            else
            {
                MessageBox.Show("Com port not detected", "Warning !!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                SCAN_PORT_COMBOBOX.Text = "";
                SCAN_PORT_COMBOBOX.Items.Clear();
                CONNECT_BUTTON.Enabled = false;
            }
        }

        private void CONNECT_BUTTON_Click(object sender, EventArgs e)
        {
            CONNECTION_PANEL.Focus();
            try
            {
                SERIAL_PORT1.BaudRate = int.Parse(BAUDRATE_COMBOBOX.SelectedItem.ToString());
                SERIAL_PORT1.PortName = "COM3";
                SERIAL_PORT1.Open();
                TIMER_SERIAL1.Start();

                STATUS_LABEL.Text = "Status : Connected";
                CONNECT_BUTTON.SendToBack();
                DISCONNECT_BUTTON.BringToFront();
                STATUS_PICTUREBOX.BackColor = Color.Green;
            }
            catch (Exception)
            {
                MessageBox.Show("Please check the Hardware, COM, Baud Rate and try again.", "Connection failed !!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DISCONNECT_BUTTON_Click(object sender, EventArgs e)
        {
            CONNECTION_PANEL.Focus();
            TIMER_SERIAL1.Stop();
            SERIAL_PORT1.Close();
            DISCONNECT_BUTTON.SendToBack();
            CONNECT_BUTTON.BringToFront();
            STATUS_LABEL.Text = "Status : Disconnect";
            STATUS_PICTUREBOX.Visible = true;
            STATUS_PICTUREBOX.BackColor = Color.Red;
        }

        private void TIMER_SERIAL1_Tick(object sender, EventArgs e)
        {
            try
            {
                StrSerialIn = SERIAL_PORT1.ReadExisting();

                TextBox TB = new TextBox
                {
                    Multiline = true,
                    Text = StrSerialIn
                };

                // Check if we have at least two lines
                if (TB.Lines.Length >= 2)
                {
                    if (TB.Lines[0] == "Failed to read from DHT sensor!")
                    {
                        // Handle failure to read from sensor
                        HandleSensorFailure();
                        return;
                    }

                    if (TB.Lines[0].StartsWith("H"))
                    {
                        Hum = TB.Lines[0];
                        HumL = Hum.Length;
                        HumResult = Hum.Substring(1, HumL - 1);

                        if (int.TryParse(HumResult, out int humidityValue))
                        {
                            UpdateHumidity(humidityValue); // Update humidity progress bar and chart
                        }
                    }

                    if (TB.Lines[1].StartsWith("T"))
                    {
                        Temp = TB.Lines[1];
                        TempL = Temp.Length;
                        TempResult = Temp.Substring(1, TempL - 1);

                        if (float.TryParse(TempResult, out float temperatureValue))
                        {
                            // Debug output
                            Console.WriteLine($"Parsed temperature: {temperatureValue}");

                            // Check if the temperature exceeds the chart's Y-axis bounds
                            if (temperatureValue > TEMPERATURE_CHART.ChartAreas[0].AxisY.Maximum)
                            {
                                temperatureValue = (float)TEMPERATURE_CHART.ChartAreas[0].AxisY.Maximum;
                            }
                            else if (temperatureValue < TEMPERATURE_CHART.ChartAreas[0].AxisY.Minimum)
                            {
                                temperatureValue = (float)TEMPERATURE_CHART.ChartAreas[0].AxisY.Minimum;
                            }

                            UpdateTemperature(temperatureValue); // Update temperature progress bar, chart, and visualized line
                        }
                        else
                        {
                            // Debug output
                            Console.WriteLine($"Failed to parse temperature: {TempResult}");
                        }
                    }

                    ToggleStatusIndicator(); // Toggle the status indicator
                }
            }
            catch (Exception ex)
            {
                HandleConnectionError(ex.Message); // Handle connection error
            }
        }

        private void ToggleStatusIndicator()
        {
            STATUS_PICTUREBOX.Visible = !STATUS_PICTUREBOX.Visible;
        }

        private void HandleConnectionError(string errorMessage)
        {
            TIMER_SERIAL1.Stop();
            SERIAL_PORT1.Close();
            STATUS_LABEL.Text = "Status : Disconnect";
            DISCONNECT_BUTTON.SendToBack();
            CONNECT_BUTTON.BringToFront();
            STATUS_PICTUREBOX.BackColor = Color.Red;
            MessageBox.Show("Please check the Hardware and Please connect again." + errorMessage, "Connection failed !!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void HandleSensorFailure()
        {
            TIMER_SERIAL1.Stop();
            SERIAL_PORT1.Close();
            STATUS_LABEL.Text = "Status : Disconnect";
            DISCONNECT_BUTTON.SendToBack();
            CONNECT_BUTTON.BringToFront();
            STATUS_PICTUREBOX.Visible = true;
            STATUS_PICTUREBOX.BackColor = Color.Red;
            MessageBox.Show("Failed to read from DHT sensor !!!, Please check the Hardware and Please connect again.", "Connection failed !!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private int MapVPB(float X, float In_min, float In_max, float Out_min, float Out_max)
        {
            float A = X - In_min;
            float B = Out_max - Out_min;
            A = A * B;
            B = In_max - In_min;
            A = A / B;
            return (int)(A + Out_min);
        }

        private void HUMIDITY_PROGRESS_BAR_Click(object sender, EventArgs e) { }
        private void CONNECTION_PANEL_Paint(object sender, PaintEventArgs e) { }
        private void HUMIDITY_PANEL_Paint(object sender, EventArgs e) { }
        private void ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX_Click(object sender, EventArgs e) { }
        private void MAX_TEMPERATURE_LEVEL_PICTUREBOX_Click(object sender, EventArgs e) { }
        private void TEMPERATURE_UNIT_LABEL_Click(object sender, EventArgs e) { }
        private void MAX_TEMPERATURE_LABEL_Click(object sender, EventArgs e) { }
        private void MIN_TEMPERATURE_LABEL_Click(object sender, EventArgs e) { }
        private void TEMPERATURE_PANEL_Paint(object sender, PaintEventArgs e) { }
        private void STATUS_LABEL_Click(object sender, EventArgs e) { }
        private void STATUS_PICTUREBOX_Click(object sender, EventArgs e) { }
        private void HUMIDITY_CHART_Click(object sender, EventArgs e) { }
        private void TEMPERATURE_CHART_Click_1(object sender, EventArgs e){ }

        private void SCAN_PORT_COMBOBOX_DropDown_1(object sender, EventArgs e)
        {
            CONNECTION_PANEL.Focus();
        }

        private void SCAN_PORT_COMBOBOX_Click_1(object sender, EventArgs e)
        {
            if (STATUS_LABEL.Text == "Status : Connected")
            {
                MessageBox.Show("Connection in progress, please Disconnect to change COM.", "Warning !!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void BAUDRATE_COMBOBOX_DropDown_1(object sender, EventArgs e)
        {
            CONNECTION_PANEL.Focus();
        }

        private void BAUDRATE_COMBOBOX_Click_1(object sender, EventArgs e)
        {
            if (STATUS_LABEL.Text == "Status : Connected")
            {
                MessageBox.Show("Connection in progress, please Disconnect to change Baud Rate.", "Warning !!!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void SCAN_PORT_COMBOBOX_SelectedIndexChanged(object sender, EventArgs e)
        {
            CONNECTION_PANEL.Focus();
        }

        private void BAUDRATE_COMBOBOX_SelectedIndexChanged(object sender, EventArgs e)
        {
            CONNECTION_PANEL.Focus();
        }

        private void UpdateTemperature(float temperatureValue)
        {
            // Limit temperature to 60 degrees
            temperatureValue = Math.Min(temperatureValue, 60);

            TempToProgressBar = temperatureValue;
            TEMPERATURE_UNIT_LABEL.Text = TempResult + " °C";

            int maxTemperature = 60;
            int minTemperature = -20;
            int maxPictureBoxHeight = 100;
            int minPictureBoxHeight = 0;

            int pictureBoxHeight = (int)(((temperatureValue - minTemperature) / (maxTemperature - minTemperature)) * (maxPictureBoxHeight - minPictureBoxHeight) + minPictureBoxHeight);
            pictureBoxHeight = Math.Max(minPictureBoxHeight, Math.Min(maxPictureBoxHeight, pictureBoxHeight));

            ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX.Height = pictureBoxHeight;

            vpb_sy = MapVPB(TempToProgressBar, -20.0f, 60.0f, 0, 120);
            if (vpb_sy > 120) vpb_sy = 120;
            if (vpb_sy < 0) vpb_sy = 0;

            ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX.Height = MAX_TEMPERATURE_LEVEL_PICTUREBOX.Height * vpb_sy / 120;
            vpb_ly = (MAX_TEMPERATURE_LEVEL_PICTUREBOX.Height - vpb_sy) + MAX_TEMPERATURE_LEVEL_PICTUREBOX.Location.Y;
            ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX.Location = new Point(ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX.Location.X, vpb_ly);

            TEMPERATURE_CHART.Series["Temperature"].Points.AddY(temperatureValue);
            if (TEMPERATURE_CHART.Series[0].Points.Count >= ChartLimit)
            {
                TEMPERATURE_CHART.Series[0].Points.RemoveAt(0);
            }
        }

        private void UpdateHumidity(int humidityValue)
        {
            humidityValue = Math.Min(humidityValue, 100);

            HUMIDITY_PROGRESS_BAR.Value = humidityValue;
            HUMIDITY_PROGRESS_BAR.Text = HUMIDITY_PROGRESS_BAR.Value + " %";

            HUMIDITY_CHART.Series["Humidity"].Points.AddY(humidityValue);
            if (HUMIDITY_CHART.Series[0].Points.Count >= ChartLimit)
            {
                HUMIDITY_CHART.Series[0].Points.RemoveAt(0);
            }
        }
    }
}
