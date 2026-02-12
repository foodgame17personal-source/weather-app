namespace Wheater_Report
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtTemperature = new TextBox();
            txtWindSpeed = new TextBox();
            label5 = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            label6 = new Label();
            label7 = new Label();
            txtCoverage = new NumericUpDown();
            comboBoxCondition = new ComboBox();
            btnSave = new Button();
            ReportedBy = new TextBox();
            label10 = new Label();
            txtWaktu = new TextBox();
            timer1 = new System.Windows.Forms.Timer(components);
            txtDate = new TextBox();
            btnCancel = new Button();
            log = new Button();
            cboTemp = new ComboBox();
            cboWind = new ComboBox();
            pictureBox1 = new PictureBox();
            label8 = new Label();
            txtHumidity = new TextBox();
            label9 = new Label();
            label11 = new Label();
            txtAQI = new NumericUpDown();
            label12 = new Label();
            txtUltra = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)txtCoverage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtAQI).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtUltra).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(160, 9);
            label1.Name = "label1";
            label1.Size = new Size(166, 25);
            label1.TabIndex = 0;
            label1.Text = "WEATHER REPORT";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 58);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 1;
            label2.Text = "Date";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(293, 61);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 2;
            label3.Text = "Time";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(18, 93);
            label4.Name = "label4";
            label4.Size = new Size(73, 15);
            label4.TabIndex = 5;
            label4.Text = "Temperature";
            // 
            // txtTemperature
            // 
            txtTemperature.Location = new Point(18, 111);
            txtTemperature.Name = "txtTemperature";
            txtTemperature.Size = new Size(107, 23);
            txtTemperature.TabIndex = 6;
            txtTemperature.KeyPress += txtTemperature_KeyPress;
            // 
            // txtWindSpeed
            // 
            txtWindSpeed.Location = new Point(18, 171);
            txtWindSpeed.Name = "txtWindSpeed";
            txtWindSpeed.Size = new Size(107, 23);
            txtWindSpeed.TabIndex = 8;
            txtWindSpeed.KeyPress += txtWindSpeed_KeyPress;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(18, 153);
            label5.Name = "label5";
            label5.Size = new Size(70, 15);
            label5.TabIndex = 7;
            label5.Text = "Wind Speed";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(18, 213);
            label6.Name = "label6";
            label6.Size = new Size(107, 15);
            label6.TabIndex = 9;
            label6.Text = "Weather Condition";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(18, 276);
            label7.Name = "label7";
            label7.Size = new Size(92, 15);
            label7.TabIndex = 11;
            label7.Text = "Cloud Coverage";
            // 
            // txtCoverage
            // 
            txtCoverage.Location = new Point(18, 294);
            txtCoverage.Name = "txtCoverage";
            txtCoverage.Size = new Size(70, 23);
            txtCoverage.TabIndex = 13;
            // 
            // comboBoxCondition
            // 
            comboBoxCondition.FormattingEnabled = true;
            comboBoxCondition.ItemHeight = 15;
            comboBoxCondition.Items.AddRange(new object[] { "Blizzard", "Clear", "Clear Sky", "Cloudy", "Cyclone", "Drizzle", "Fair", "Foggy", "Hail", "Haze", "Heavy Rain", "Humid", "Hurricane", "Light Rain", "Light Snow", "Lightning", "Mist", "Mostly Sunny", "Overcast", "Partly Sunny", "Rain", "Sandstorm", "Shower", "Slurry", "Smoke", "Snow", "Storm", "Sunny", "Thunder Storm", "Tornado", "Typhoon", "Windstorm", "Windy" });
            comboBoxCondition.Location = new Point(18, 231);
            comboBoxCondition.Name = "comboBoxCondition";
            comboBoxCondition.Size = new Size(107, 23);
            comboBoxCondition.Sorted = true;
            comboBoxCondition.TabIndex = 14;
            comboBoxCondition.Text = "Sunny";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(419, 347);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 15;
            btnSave.Text = "Submit";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // ReportedBy
            // 
            ReportedBy.Location = new Point(108, 347);
            ReportedBy.Name = "ReportedBy";
            ReportedBy.Size = new Size(100, 23);
            ReportedBy.TabIndex = 19;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            label10.Location = new Point(18, 348);
            label10.Name = "label10";
            label10.Size = new Size(84, 19);
            label10.TabIndex = 20;
            label10.Text = "Reported by";
            // 
            // txtWaktu
            // 
            txtWaktu.Enabled = false;
            txtWaktu.Location = new Point(332, 55);
            txtWaktu.Name = "txtWaktu";
            txtWaktu.Size = new Size(100, 23);
            txtWaktu.TabIndex = 21;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // txtDate
            // 
            txtDate.Enabled = false;
            txtDate.Location = new Point(53, 55);
            txtDate.Name = "txtDate";
            txtDate.Size = new Size(100, 23);
            txtDate.TabIndex = 22;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(338, 347);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 16;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // log
            // 
            log.Location = new Point(257, 347);
            log.Name = "log";
            log.Size = new Size(75, 23);
            log.TabIndex = 23;
            log.Text = "View Log";
            log.UseVisualStyleBackColor = true;
            log.Click += log_Click;
            // 
            // cboTemp
            // 
            cboTemp.FormattingEnabled = true;
            cboTemp.Items.AddRange(new object[] { "°C", "°F", "K" });
            cboTemp.Location = new Point(131, 111);
            cboTemp.Name = "cboTemp";
            cboTemp.Size = new Size(36, 23);
            cboTemp.TabIndex = 24;
            cboTemp.Text = "°C";
            cboTemp.KeyDown += cboTemp_KeyDown;
            cboTemp.KeyPress += cboTemp_KeyPress;
            // 
            // cboWind
            // 
            cboWind.FormattingEnabled = true;
            cboWind.Items.AddRange(new object[] { "km/h", "Kn", "mph", "m/s" });
            cboWind.Location = new Point(131, 171);
            cboWind.Name = "cboWind";
            cboWind.Size = new Size(56, 23);
            cboWind.TabIndex = 25;
            cboWind.Text = "km/h";
            cboWind.KeyDown += cboWind_KeyDown;
            cboWind.KeyPress += cboWind_KeyPress;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.info_20;
            pictureBox1.Location = new Point(473, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(21, 22);
            pictureBox1.TabIndex = 26;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(293, 93);
            label8.Name = "label8";
            label8.Size = new Size(101, 15);
            label8.TabIndex = 27;
            label8.Text = "Relative Humidity";
            // 
            // txtHumidity
            // 
            txtHumidity.Location = new Point(293, 111);
            txtHumidity.Name = "txtHumidity";
            txtHumidity.Size = new Size(107, 23);
            txtHumidity.TabIndex = 28;
            txtHumidity.KeyPress += txtHumidity_KeyPress;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(293, 153);
            label9.Name = "label9";
            label9.Size = new Size(27, 15);
            label9.TabIndex = 29;
            label9.Text = "AQI";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(406, 114);
            label11.Name = "label11";
            label11.Size = new Size(17, 15);
            label11.TabIndex = 30;
            label11.Text = "%";
            // 
            // txtAQI
            // 
            txtAQI.Location = new Point(293, 172);
            txtAQI.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            txtAQI.Name = "txtAQI";
            txtAQI.Size = new Size(70, 23);
            txtAQI.TabIndex = 31;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(293, 213);
            label12.Name = "label12";
            label12.Size = new Size(25, 15);
            label12.TabIndex = 32;
            label12.Text = "UVI";
            // 
            // txtUltra
            // 
            txtUltra.Location = new Point(293, 232);
            txtUltra.Maximum = new decimal(new int[] { 15, 0, 0, 0 });
            txtUltra.Name = "txtUltra";
            txtUltra.Size = new Size(70, 23);
            txtUltra.TabIndex = 33;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(506, 381);
            Controls.Add(txtUltra);
            Controls.Add(label12);
            Controls.Add(txtAQI);
            Controls.Add(label11);
            Controls.Add(label9);
            Controls.Add(txtHumidity);
            Controls.Add(label8);
            Controls.Add(pictureBox1);
            Controls.Add(cboWind);
            Controls.Add(cboTemp);
            Controls.Add(log);
            Controls.Add(txtDate);
            Controls.Add(txtWaktu);
            Controls.Add(label10);
            Controls.Add(ReportedBy);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(comboBoxCondition);
            Controls.Add(txtCoverage);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtWindSpeed);
            Controls.Add(label5);
            Controls.Add(txtTemperature);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            HelpButton = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Weather Report";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)txtCoverage).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtAQI).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtUltra).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtTemperature;
        private TextBox txtWindSpeed;
        private Label label5;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Label label6;
        private Label label7;
        private NumericUpDown txtCoverage;
        private ComboBox comboBoxCondition;
        private Button btnSave;
        private TextBox ReportedBy;
        private Label label10;
        private TextBox txtWaktu;
        private System.Windows.Forms.Timer timer1;
        private TextBox txtDate;
        private Button btnCancel;
        private Button log;
        private ComboBox cboTemp;
        private ComboBox cboWind;
        private PictureBox pictureBox1;
        private Label label8;
        private TextBox txtHumidity;
        private Label label9;
        private Label label11;
        private NumericUpDown txtAQI;
        private Label label12;
        private NumericUpDown txtUltra;
    }
}