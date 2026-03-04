namespace PROJECT__4
{
    partial class DASHBOARD_FORM
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DASHBOARD_FORM));
            this.CONNECTION_PANEL = new System.Windows.Forms.Panel();
            this.DISCONNECT_BUTTON = new System.Windows.Forms.Button();
            this.CONNECT_BUTTON = new System.Windows.Forms.Button();
            this.BAUDRATE_COMBOBOX = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SCAN_PORT_COMBOBOX = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SCAN_PORT_BUTTON = new System.Windows.Forms.Button();
            this.HUMIDITY_PANEL = new System.Windows.Forms.Panel();
            this.HUMIDITY_PROGRESS_BAR = new CircularProgressBar.CircularProgressBar();
            this.label3 = new System.Windows.Forms.Label();
            this.TEMPERATURE_PANEL = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.TEMPERATURE_UNIT_LABEL = new System.Windows.Forms.Label();
            this.MIN_TEMPERATURE_LABEL = new System.Windows.Forms.Label();
            this.MAX_TEMPERATURE_LABEL = new System.Windows.Forms.Label();
            this.ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX = new System.Windows.Forms.PictureBox();
            this.MAX_TEMPERATURE_LEVEL_PICTUREBOX = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.HUMIDITY_CHART = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.TEMPERATURE_CHART = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.STATUS_LABEL = new System.Windows.Forms.Label();
            this.STATUS_PICTUREBOX = new System.Windows.Forms.PictureBox();
            this.SERIAL_PORT1 = new System.IO.Ports.SerialPort(this.components);
            this.TIMER_SERIAL1 = new System.Windows.Forms.Timer(this.components);
            this.CONNECTION_PANEL.SuspendLayout();
            this.HUMIDITY_PANEL.SuspendLayout();
            this.TEMPERATURE_PANEL.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MAX_TEMPERATURE_LEVEL_PICTUREBOX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.HUMIDITY_CHART)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TEMPERATURE_CHART)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.STATUS_PICTUREBOX)).BeginInit();
            this.SuspendLayout();
            // 
            // CONNECTION_PANEL
            // 
            this.CONNECTION_PANEL.Controls.Add(this.DISCONNECT_BUTTON);
            this.CONNECTION_PANEL.Controls.Add(this.CONNECT_BUTTON);
            this.CONNECTION_PANEL.Controls.Add(this.BAUDRATE_COMBOBOX);
            this.CONNECTION_PANEL.Controls.Add(this.label2);
            this.CONNECTION_PANEL.Controls.Add(this.SCAN_PORT_COMBOBOX);
            this.CONNECTION_PANEL.Controls.Add(this.label1);
            this.CONNECTION_PANEL.Controls.Add(this.SCAN_PORT_BUTTON);
            this.CONNECTION_PANEL.Location = new System.Drawing.Point(12, 12);
            this.CONNECTION_PANEL.Name = "CONNECTION_PANEL";
            this.CONNECTION_PANEL.Size = new System.Drawing.Size(600, 162);
            this.CONNECTION_PANEL.TabIndex = 0;
            this.CONNECTION_PANEL.Paint += new System.Windows.Forms.PaintEventHandler(this.CONNECTION_PANEL_Paint);
            // 
            // DISCONNECT_BUTTON
            // 
            this.DISCONNECT_BUTTON.BackColor = System.Drawing.Color.Salmon;
            this.DISCONNECT_BUTTON.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.DISCONNECT_BUTTON.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DISCONNECT_BUTTON.ForeColor = System.Drawing.Color.White;
            this.DISCONNECT_BUTTON.Location = new System.Drawing.Point(210, 108);
            this.DISCONNECT_BUTTON.Name = "DISCONNECT_BUTTON";
            this.DISCONNECT_BUTTON.Size = new System.Drawing.Size(89, 32);
            this.DISCONNECT_BUTTON.TabIndex = 5;
            this.DISCONNECT_BUTTON.Text = "Disconnect";
            this.DISCONNECT_BUTTON.UseVisualStyleBackColor = false;
            this.DISCONNECT_BUTTON.Click += new System.EventHandler(this.DISCONNECT_BUTTON_Click);
            // 
            // CONNECT_BUTTON
            // 
            this.CONNECT_BUTTON.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.CONNECT_BUTTON.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.CONNECT_BUTTON.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CONNECT_BUTTON.ForeColor = System.Drawing.Color.White;
            this.CONNECT_BUTTON.Location = new System.Drawing.Point(337, 108);
            this.CONNECT_BUTTON.Name = "CONNECT_BUTTON";
            this.CONNECT_BUTTON.Size = new System.Drawing.Size(89, 32);
            this.CONNECT_BUTTON.TabIndex = 4;
            this.CONNECT_BUTTON.Text = "Connect";
            this.CONNECT_BUTTON.UseVisualStyleBackColor = false;
            this.CONNECT_BUTTON.Click += new System.EventHandler(this.CONNECT_BUTTON_Click);
            // 
            // BAUDRATE_COMBOBOX
            // 
            this.BAUDRATE_COMBOBOX.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.BAUDRATE_COMBOBOX.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BAUDRATE_COMBOBOX.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BAUDRATE_COMBOBOX.FormattingEnabled = true;
            this.BAUDRATE_COMBOBOX.Location = new System.Drawing.Point(388, 50);
            this.BAUDRATE_COMBOBOX.Name = "BAUDRATE_COMBOBOX";
            this.BAUDRATE_COMBOBOX.Size = new System.Drawing.Size(177, 25);
            this.BAUDRATE_COMBOBOX.TabIndex = 1;
            this.BAUDRATE_COMBOBOX.DropDown += new System.EventHandler(this.BAUDRATE_COMBOBOX_DropDown_1);
            this.BAUDRATE_COMBOBOX.SelectedIndexChanged += new System.EventHandler(this.BAUDRATE_COMBOBOX_SelectedIndexChanged);
            this.BAUDRATE_COMBOBOX.Click += new System.EventHandler(this.BAUDRATE_COMBOBOX_Click_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(311, 54);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Baud Rate";
            // 
            // SCAN_PORT_COMBOBOX
            // 
            this.SCAN_PORT_COMBOBOX.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.SCAN_PORT_COMBOBOX.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.SCAN_PORT_COMBOBOX.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SCAN_PORT_COMBOBOX.FormattingEnabled = true;
            this.SCAN_PORT_COMBOBOX.Location = new System.Drawing.Point(130, 49);
            this.SCAN_PORT_COMBOBOX.Name = "SCAN_PORT_COMBOBOX";
            this.SCAN_PORT_COMBOBOX.Size = new System.Drawing.Size(166, 25);
            this.SCAN_PORT_COMBOBOX.TabIndex = 2;
            this.SCAN_PORT_COMBOBOX.DropDown += new System.EventHandler(this.SCAN_PORT_COMBOBOX_DropDown_1);
            this.SCAN_PORT_COMBOBOX.SelectedIndexChanged += new System.EventHandler(this.SCAN_PORT_COMBOBOX_SelectedIndexChanged);
            this.SCAN_PORT_COMBOBOX.Click += new System.EventHandler(this.SCAN_PORT_COMBOBOX_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(260, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Connection";
            // 
            // SCAN_PORT_BUTTON
            // 
            this.SCAN_PORT_BUTTON.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.SCAN_PORT_BUTTON.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.SCAN_PORT_BUTTON.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SCAN_PORT_BUTTON.ForeColor = System.Drawing.Color.White;
            this.SCAN_PORT_BUTTON.Location = new System.Drawing.Point(33, 50);
            this.SCAN_PORT_BUTTON.Name = "SCAN_PORT_BUTTON";
            this.SCAN_PORT_BUTTON.Size = new System.Drawing.Size(81, 23);
            this.SCAN_PORT_BUTTON.TabIndex = 1;
            this.SCAN_PORT_BUTTON.Text = "Scan Port";
            this.SCAN_PORT_BUTTON.UseVisualStyleBackColor = false;
            this.SCAN_PORT_BUTTON.Click += new System.EventHandler(this.SCAN_PORT_BUTTON_Click);
            // 
            // HUMIDITY_PANEL
            // 
            this.HUMIDITY_PANEL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.HUMIDITY_PANEL.Controls.Add(this.HUMIDITY_PROGRESS_BAR);
            this.HUMIDITY_PANEL.Controls.Add(this.label3);
            this.HUMIDITY_PANEL.Location = new System.Drawing.Point(12, 195);
            this.HUMIDITY_PANEL.Name = "HUMIDITY_PANEL";
            this.HUMIDITY_PANEL.Size = new System.Drawing.Size(299, 284);
            this.HUMIDITY_PANEL.TabIndex = 1;
            this.HUMIDITY_PANEL.Paint += new System.Windows.Forms.PaintEventHandler(this.HUMIDITY_PANEL_Paint);
            // 
            // HUMIDITY_PROGRESS_BAR
            // 
            this.HUMIDITY_PROGRESS_BAR.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.HUMIDITY_PROGRESS_BAR.AnimationFunction = WinFormAnimation.KnownAnimationFunctions.Liner;
            this.HUMIDITY_PROGRESS_BAR.AnimationSpeed = 500;
            this.HUMIDITY_PROGRESS_BAR.BackColor = System.Drawing.Color.Transparent;
            this.HUMIDITY_PROGRESS_BAR.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HUMIDITY_PROGRESS_BAR.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.HUMIDITY_PROGRESS_BAR.InnerColor = System.Drawing.Color.Transparent;
            this.HUMIDITY_PROGRESS_BAR.InnerMargin = 2;
            this.HUMIDITY_PROGRESS_BAR.InnerWidth = -1;
            this.HUMIDITY_PROGRESS_BAR.Location = new System.Drawing.Point(67, 77);
            this.HUMIDITY_PROGRESS_BAR.MarqueeAnimationSpeed = 2000;
            this.HUMIDITY_PROGRESS_BAR.Name = "HUMIDITY_PROGRESS_BAR";
            this.HUMIDITY_PROGRESS_BAR.OuterColor = System.Drawing.Color.Silver;
            this.HUMIDITY_PROGRESS_BAR.OuterMargin = -25;
            this.HUMIDITY_PROGRESS_BAR.OuterWidth = 26;
            this.HUMIDITY_PROGRESS_BAR.ProgressColor = System.Drawing.SystemColors.MenuHighlight;
            this.HUMIDITY_PROGRESS_BAR.ProgressWidth = 25;
            this.HUMIDITY_PROGRESS_BAR.SecondaryFont = new System.Drawing.Font("Century Gothic", 40.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HUMIDITY_PROGRESS_BAR.Size = new System.Drawing.Size(164, 157);
            this.HUMIDITY_PROGRESS_BAR.StartAngle = 90;
            this.HUMIDITY_PROGRESS_BAR.SubscriptColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.HUMIDITY_PROGRESS_BAR.SubscriptMargin = new System.Windows.Forms.Padding(10, -35, 0, 0);
            this.HUMIDITY_PROGRESS_BAR.SubscriptText = "";
            this.HUMIDITY_PROGRESS_BAR.SuperscriptColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(166)))), ((int)(((byte)(166)))));
            this.HUMIDITY_PROGRESS_BAR.SuperscriptMargin = new System.Windows.Forms.Padding(10, 35, 0, 0);
            this.HUMIDITY_PROGRESS_BAR.SuperscriptText = "";
            this.HUMIDITY_PROGRESS_BAR.TabIndex = 2;
            this.HUMIDITY_PROGRESS_BAR.Text = "0%";
            this.HUMIDITY_PROGRESS_BAR.TextMargin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.HUMIDITY_PROGRESS_BAR.Value = 68;
            this.HUMIDITY_PROGRESS_BAR.Click += new System.EventHandler(this.HUMIDITY_PROGRESS_BAR_Click);
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.label3.Location = new System.Drawing.Point(117, 13);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 17);
            this.label3.TabIndex = 0;
            this.label3.Text = "Humidity";
            // 
            // TEMPERATURE_PANEL
            // 
            this.TEMPERATURE_PANEL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.TEMPERATURE_PANEL.Controls.Add(this.label5);
            this.TEMPERATURE_PANEL.Controls.Add(this.TEMPERATURE_UNIT_LABEL);
            this.TEMPERATURE_PANEL.Controls.Add(this.MIN_TEMPERATURE_LABEL);
            this.TEMPERATURE_PANEL.Controls.Add(this.MAX_TEMPERATURE_LABEL);
            this.TEMPERATURE_PANEL.Controls.Add(this.ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX);
            this.TEMPERATURE_PANEL.Controls.Add(this.MAX_TEMPERATURE_LEVEL_PICTUREBOX);
            this.TEMPERATURE_PANEL.Controls.Add(this.label4);
            this.TEMPERATURE_PANEL.Location = new System.Drawing.Point(317, 195);
            this.TEMPERATURE_PANEL.Name = "TEMPERATURE_PANEL";
            this.TEMPERATURE_PANEL.Size = new System.Drawing.Size(295, 284);
            this.TEMPERATURE_PANEL.TabIndex = 2;
            this.TEMPERATURE_PANEL.Paint += new System.Windows.Forms.PaintEventHandler(this.TEMPERATURE_PANEL_Paint);
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(61, 128);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(22, 17);
            this.label5.TabIndex = 6;
            this.label5.Text = "20";
            // 
            // TEMPERATURE_UNIT_LABEL
            // 
            this.TEMPERATURE_UNIT_LABEL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.TEMPERATURE_UNIT_LABEL.AutoSize = true;
            this.TEMPERATURE_UNIT_LABEL.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TEMPERATURE_UNIT_LABEL.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.TEMPERATURE_UNIT_LABEL.Location = new System.Drawing.Point(121, 124);
            this.TEMPERATURE_UNIT_LABEL.Name = "TEMPERATURE_UNIT_LABEL";
            this.TEMPERATURE_UNIT_LABEL.Size = new System.Drawing.Size(72, 21);
            this.TEMPERATURE_UNIT_LABEL.TabIndex = 5;
            this.TEMPERATURE_UNIT_LABEL.Text = "00.00°C";
            this.TEMPERATURE_UNIT_LABEL.Click += new System.EventHandler(this.TEMPERATURE_UNIT_LABEL_Click);
            // 
            // MIN_TEMPERATURE_LABEL
            // 
            this.MIN_TEMPERATURE_LABEL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.MIN_TEMPERATURE_LABEL.AutoSize = true;
            this.MIN_TEMPERATURE_LABEL.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MIN_TEMPERATURE_LABEL.Location = new System.Drawing.Point(61, 233);
            this.MIN_TEMPERATURE_LABEL.Name = "MIN_TEMPERATURE_LABEL";
            this.MIN_TEMPERATURE_LABEL.Size = new System.Drawing.Size(26, 17);
            this.MIN_TEMPERATURE_LABEL.TabIndex = 4;
            this.MIN_TEMPERATURE_LABEL.Text = "-20";
            this.MIN_TEMPERATURE_LABEL.Click += new System.EventHandler(this.MIN_TEMPERATURE_LABEL_Click);
            // 
            // MAX_TEMPERATURE_LABEL
            // 
            this.MAX_TEMPERATURE_LABEL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.MAX_TEMPERATURE_LABEL.AutoSize = true;
            this.MAX_TEMPERATURE_LABEL.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MAX_TEMPERATURE_LABEL.Location = new System.Drawing.Point(61, 32);
            this.MAX_TEMPERATURE_LABEL.Name = "MAX_TEMPERATURE_LABEL";
            this.MAX_TEMPERATURE_LABEL.Size = new System.Drawing.Size(22, 17);
            this.MAX_TEMPERATURE_LABEL.TabIndex = 3;
            this.MAX_TEMPERATURE_LABEL.Text = "60";
            this.MAX_TEMPERATURE_LABEL.Click += new System.EventHandler(this.MAX_TEMPERATURE_LABEL_Click);
            // 
            // ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX
            // 
            this.ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX.Location = new System.Drawing.Point(23, 63);
            this.ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX.Name = "ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX";
            this.ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX.Size = new System.Drawing.Size(32, 190);
            this.ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX.TabIndex = 2;
            this.ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX.TabStop = false;
            this.ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX.Click += new System.EventHandler(this.ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX_Click);
            // 
            // MAX_TEMPERATURE_LEVEL_PICTUREBOX
            // 
            this.MAX_TEMPERATURE_LEVEL_PICTUREBOX.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.MAX_TEMPERATURE_LEVEL_PICTUREBOX.BackColor = System.Drawing.Color.Silver;
            this.MAX_TEMPERATURE_LEVEL_PICTUREBOX.Location = new System.Drawing.Point(23, 32);
            this.MAX_TEMPERATURE_LEVEL_PICTUREBOX.Name = "MAX_TEMPERATURE_LEVEL_PICTUREBOX";
            this.MAX_TEMPERATURE_LEVEL_PICTUREBOX.Size = new System.Drawing.Size(32, 221);
            this.MAX_TEMPERATURE_LEVEL_PICTUREBOX.TabIndex = 1;
            this.MAX_TEMPERATURE_LEVEL_PICTUREBOX.TabStop = false;
            this.MAX_TEMPERATURE_LEVEL_PICTUREBOX.Click += new System.EventHandler(this.MAX_TEMPERATURE_LEVEL_PICTUREBOX_Click);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.label4.Location = new System.Drawing.Point(111, 13);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 17);
            this.label4.TabIndex = 0;
            this.label4.Text = "Temperature";
            // 
            // HUMIDITY_CHART
            // 
            this.HUMIDITY_CHART.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            chartArea1.AxisX.IsLabelAutoFit = false;
            chartArea1.AxisX.LabelStyle.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisX.LabelStyle.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            chartArea1.AxisX.LineColor = System.Drawing.Color.Silver;
            chartArea1.AxisX.MajorGrid.LineColor = System.Drawing.Color.Silver;
            chartArea1.AxisX.MajorTickMark.LineColor = System.Drawing.Color.Silver;
            chartArea1.AxisY.IsLabelAutoFit = false;
            chartArea1.AxisY.LabelStyle.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea1.AxisY.LabelStyle.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            chartArea1.AxisY.LineColor = System.Drawing.Color.Silver;
            chartArea1.AxisY.MajorGrid.LineColor = System.Drawing.Color.Silver;
            chartArea1.AxisY.MajorTickMark.LineColor = System.Drawing.Color.Silver;
            chartArea1.Name = "ChartArea1";
            this.HUMIDITY_CHART.ChartAreas.Add(chartArea1);
            legend1.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            legend1.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            legend1.IsTextAutoFit = false;
            legend1.Name = "Legend1";
            this.HUMIDITY_CHART.Legends.Add(legend1);
            this.HUMIDITY_CHART.Location = new System.Drawing.Point(632, 12);
            this.HUMIDITY_CHART.Name = "HUMIDITY_CHART";
            series1.BorderColor = System.Drawing.Color.White;
            series1.BorderWidth = 2;
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series1.Color = System.Drawing.SystemColors.MenuHighlight;
            series1.Legend = "Legend1";
            series1.Name = "Humidity";
            this.HUMIDITY_CHART.Series.Add(series1);
            this.HUMIDITY_CHART.Size = new System.Drawing.Size(510, 226);
            this.HUMIDITY_CHART.TabIndex = 3;
            this.HUMIDITY_CHART.Text = "chart1";
            this.HUMIDITY_CHART.Click += new System.EventHandler(this.HUMIDITY_CHART_Click);
            // 
            // TEMPERATURE_CHART
            // 
            this.TEMPERATURE_CHART.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            chartArea2.AxisX.IsLabelAutoFit = false;
            chartArea2.AxisX.LabelStyle.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea2.AxisX.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            chartArea2.AxisX.LineColor = System.Drawing.Color.Silver;
            chartArea2.AxisX.MajorGrid.LineColor = System.Drawing.Color.Silver;
            chartArea2.AxisX.MajorTickMark.LineColor = System.Drawing.Color.Silver;
            chartArea2.AxisY.IsLabelAutoFit = false;
            chartArea2.AxisY.LabelStyle.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            chartArea2.AxisY.LabelStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            chartArea2.AxisY.LineColor = System.Drawing.Color.Silver;
            chartArea2.AxisY.MajorGrid.LineColor = System.Drawing.Color.Silver;
            chartArea2.AxisY.MajorTickMark.LineColor = System.Drawing.Color.Silver;
            chartArea2.Name = "ChartArea1";
            this.TEMPERATURE_CHART.ChartAreas.Add(chartArea2);
            legend2.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            legend2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            legend2.IsTextAutoFit = false;
            legend2.Name = "Legend1";
            this.TEMPERATURE_CHART.Legends.Add(legend2);
            this.TEMPERATURE_CHART.Location = new System.Drawing.Point(632, 253);
            this.TEMPERATURE_CHART.Name = "TEMPERATURE_CHART";
            series2.BorderColor = System.Drawing.Color.White;
            series2.BorderWidth = 2;
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Spline;
            series2.Color = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            series2.Legend = "Legend1";
            series2.Name = "Temperature";
            this.TEMPERATURE_CHART.Series.Add(series2);
            this.TEMPERATURE_CHART.Size = new System.Drawing.Size(510, 226);
            this.TEMPERATURE_CHART.TabIndex = 3;
            this.TEMPERATURE_CHART.Text = "chart2";
            this.TEMPERATURE_CHART.Click += new System.EventHandler(this.TEMPERATURE_CHART_Click_1);
            // 
            // pictureBox3
            // 
            this.pictureBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox3.BackColor = System.Drawing.Color.White;
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(1041, 47);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(55, 83);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 5;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox4.BackColor = System.Drawing.Color.White;
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(1041, 293);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(55, 83);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 6;
            this.pictureBox4.TabStop = false;
            // 
            // STATUS_LABEL
            // 
            this.STATUS_LABEL.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.STATUS_LABEL.AutoSize = true;
            this.STATUS_LABEL.Font = new System.Drawing.Font("Century Gothic", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.STATUS_LABEL.Location = new System.Drawing.Point(9, 491);
            this.STATUS_LABEL.Name = "STATUS_LABEL";
            this.STATUS_LABEL.Size = new System.Drawing.Size(126, 17);
            this.STATUS_LABEL.TabIndex = 7;
            this.STATUS_LABEL.Text = "Status: Disconnect";
            this.STATUS_LABEL.Click += new System.EventHandler(this.STATUS_LABEL_Click);
            // 
            // STATUS_PICTUREBOX
            // 
            this.STATUS_PICTUREBOX.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.STATUS_PICTUREBOX.BackColor = System.Drawing.Color.Red;
            this.STATUS_PICTUREBOX.Location = new System.Drawing.Point(137, 491);
            this.STATUS_PICTUREBOX.Name = "STATUS_PICTUREBOX";
            this.STATUS_PICTUREBOX.Size = new System.Drawing.Size(15, 16);
            this.STATUS_PICTUREBOX.TabIndex = 8;
            this.STATUS_PICTUREBOX.TabStop = false;
            this.STATUS_PICTUREBOX.Click += new System.EventHandler(this.STATUS_PICTUREBOX_Click);
            // 
            // TIMER_SERIAL1
            // 
            this.TIMER_SERIAL1.Tick += new System.EventHandler(this.TIMER_SERIAL1_Tick);
            // 
            // DASHBOARD_FORM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1154, 557);
            this.Controls.Add(this.STATUS_PICTUREBOX);
            this.Controls.Add(this.STATUS_LABEL);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.TEMPERATURE_CHART);
            this.Controls.Add(this.HUMIDITY_CHART);
            this.Controls.Add(this.TEMPERATURE_PANEL);
            this.Controls.Add(this.HUMIDITY_PANEL);
            this.Controls.Add(this.CONNECTION_PANEL);
            this.Name = "DASHBOARD_FORM";
            this.Text = "DASHBOARD";
            this.Load += new System.EventHandler(this.DASHBOARD_FORM_Load);
            this.CONNECTION_PANEL.ResumeLayout(false);
            this.CONNECTION_PANEL.PerformLayout();
            this.HUMIDITY_PANEL.ResumeLayout(false);
            this.HUMIDITY_PANEL.PerformLayout();
            this.TEMPERATURE_PANEL.ResumeLayout(false);
            this.TEMPERATURE_PANEL.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MAX_TEMPERATURE_LEVEL_PICTUREBOX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.HUMIDITY_CHART)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TEMPERATURE_CHART)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.STATUS_PICTUREBOX)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel CONNECTION_PANEL;
        private System.Windows.Forms.ComboBox SCAN_PORT_COMBOBOX;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button SCAN_PORT_BUTTON;
        private System.Windows.Forms.Button CONNECT_BUTTON;
        private System.Windows.Forms.ComboBox BAUDRATE_COMBOBOX;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button DISCONNECT_BUTTON;
        private System.Windows.Forms.Panel HUMIDITY_PANEL;
        private System.Windows.Forms.Label label3;
        private CircularProgressBar.CircularProgressBar HUMIDITY_PROGRESS_BAR;
        private System.Windows.Forms.Panel TEMPERATURE_PANEL;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label TEMPERATURE_UNIT_LABEL;
        private System.Windows.Forms.Label MIN_TEMPERATURE_LABEL;
        private System.Windows.Forms.Label MAX_TEMPERATURE_LABEL;
        private System.Windows.Forms.PictureBox ACTUAL_TEMPERATURE_LEVEL_PICTUREBOX;
        private System.Windows.Forms.PictureBox MAX_TEMPERATURE_LEVEL_PICTUREBOX;
        private System.Windows.Forms.DataVisualization.Charting.Chart HUMIDITY_CHART;
        private System.Windows.Forms.DataVisualization.Charting.Chart TEMPERATURE_CHART;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Label STATUS_LABEL;
        private System.Windows.Forms.PictureBox STATUS_PICTUREBOX;
        private System.IO.Ports.SerialPort SERIAL_PORT1;
        private System.Windows.Forms.Timer TIMER_SERIAL1;
        private System.Windows.Forms.Label label5;
    }
}

