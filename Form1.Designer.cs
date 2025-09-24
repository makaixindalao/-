namespace 迈瑞连续光源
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

        private System.Windows.Forms.GroupBox groupBoxConnection;
        private System.Windows.Forms.Button buttonDisconnect;
        private System.Windows.Forms.Button buttonConnect;
        private System.Windows.Forms.ComboBox comboBoxPorts;
        private System.Windows.Forms.Label labelPort;
        private System.Windows.Forms.Label labelConnectionStatus;
        private System.Windows.Forms.GroupBox groupBoxDeviceStatus;
        private System.Windows.Forms.Button buttonQueryStatus;
        private System.Windows.Forms.Label labelTemp3;
        private System.Windows.Forms.Label labelTemp2;
        private System.Windows.Forms.Label labelTemp1;
        private System.Windows.Forms.Label labelCurrent3;
        private System.Windows.Forms.Label labelCurrent2;
        private System.Windows.Forms.Label labelCurrent1;
        private System.Windows.Forms.GroupBox groupBoxPowerControl;
        private System.Windows.Forms.Button buttonSetPower;
        private System.Windows.Forms.Button buttonQueryPower;
        private System.Windows.Forms.NumericUpDown numericUpDownPower;
        private System.Windows.Forms.Label labelPowerUnit;
        private System.Windows.Forms.Label labelPower;
        private System.Windows.Forms.Label labelCurrentPower;
        private System.Windows.Forms.GroupBox groupBoxFrequencyControl;
        private System.Windows.Forms.Button buttonSetFrequency;
        private System.Windows.Forms.Button buttonQueryFrequency;
        private System.Windows.Forms.NumericUpDown numericUpDownFrequency;
        private System.Windows.Forms.Label labelFrequencyUnit;
        private System.Windows.Forms.Label labelFrequency;
        private System.Windows.Forms.Label labelCurrentFrequency;
        private System.Windows.Forms.GroupBox groupBoxDurationControl;
        private System.Windows.Forms.Button buttonSetDuration;
        private System.Windows.Forms.Button buttonQueryDuration;
        private System.Windows.Forms.NumericUpDown numericUpDownDuration;
        private System.Windows.Forms.Label labelDurationUnit;
        private System.Windows.Forms.Label labelDuration;
        private System.Windows.Forms.Label labelCurrentDuration;
        private System.Windows.Forms.GroupBox groupBoxIntervalControl;
        private System.Windows.Forms.Button buttonSetInterval;
        private System.Windows.Forms.Button buttonQueryInterval;
        private System.Windows.Forms.NumericUpDown numericUpDownInterval;
        private System.Windows.Forms.Label labelIntervalUnit;
        private System.Windows.Forms.Label labelInterval;
        private System.Windows.Forms.Label labelCurrentInterval;
        private System.Windows.Forms.GroupBox groupBoxLaserControl;
        private System.Windows.Forms.Button buttonLaserOff;
        private System.Windows.Forms.Button buttonLaserOn;
        private System.Windows.Forms.Button buttonQueryLaserStatus;
        private System.Windows.Forms.Label labelLaserStatus;
        private System.Windows.Forms.TextBox textBoxLog;
        private System.Windows.Forms.Label labelLog;

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBoxConnection = new System.Windows.Forms.GroupBox();
            this.buttonDisconnect = new System.Windows.Forms.Button();
            this.buttonConnect = new System.Windows.Forms.Button();
            this.comboBoxPorts = new System.Windows.Forms.ComboBox();
            this.labelPort = new System.Windows.Forms.Label();
            this.labelConnectionStatus = new System.Windows.Forms.Label();
            this.groupBoxDeviceStatus = new System.Windows.Forms.GroupBox();
            this.buttonQueryStatus = new System.Windows.Forms.Button();
            this.labelTemp3 = new System.Windows.Forms.Label();
            this.labelTemp2 = new System.Windows.Forms.Label();
            this.labelTemp1 = new System.Windows.Forms.Label();
            this.labelCurrent3 = new System.Windows.Forms.Label();
            this.labelCurrent2 = new System.Windows.Forms.Label();
            this.labelCurrent1 = new System.Windows.Forms.Label();
            this.groupBoxPowerControl = new System.Windows.Forms.GroupBox();
            this.buttonSetPower = new System.Windows.Forms.Button();
            this.buttonQueryPower = new System.Windows.Forms.Button();
            this.numericUpDownPower = new System.Windows.Forms.NumericUpDown();
            this.labelPowerUnit = new System.Windows.Forms.Label();
            this.labelPower = new System.Windows.Forms.Label();
            this.labelCurrentPower = new System.Windows.Forms.Label();
            this.groupBoxFrequencyControl = new System.Windows.Forms.GroupBox();
            this.buttonSetFrequency = new System.Windows.Forms.Button();
            this.buttonQueryFrequency = new System.Windows.Forms.Button();
            this.numericUpDownFrequency = new System.Windows.Forms.NumericUpDown();
            this.labelFrequencyUnit = new System.Windows.Forms.Label();
            this.labelFrequency = new System.Windows.Forms.Label();
            this.labelCurrentFrequency = new System.Windows.Forms.Label();
            this.groupBoxDurationControl = new System.Windows.Forms.GroupBox();
            this.buttonSetDuration = new System.Windows.Forms.Button();
            this.buttonQueryDuration = new System.Windows.Forms.Button();
            this.numericUpDownDuration = new System.Windows.Forms.NumericUpDown();
            this.labelDurationUnit = new System.Windows.Forms.Label();
            this.labelDuration = new System.Windows.Forms.Label();
            this.labelCurrentDuration = new System.Windows.Forms.Label();
            this.groupBoxLaserControl = new System.Windows.Forms.GroupBox();
            this.buttonLaserOff = new System.Windows.Forms.Button();
            this.buttonLaserOn = new System.Windows.Forms.Button();
            this.buttonQueryLaserStatus = new System.Windows.Forms.Button();
            this.labelLaserStatus = new System.Windows.Forms.Label();
            this.textBoxLog = new System.Windows.Forms.TextBox();
            this.labelLog = new System.Windows.Forms.Label();
            this.groupBoxConnection.SuspendLayout();
            this.groupBoxDeviceStatus.SuspendLayout();
            this.groupBoxPowerControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPower)).BeginInit();
            this.groupBoxFrequencyControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownFrequency)).BeginInit();
            this.groupBoxDurationControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDuration)).BeginInit();
            this.groupBoxLaserControl.SuspendLayout();
            this.SuspendLayout();
            //
            // groupBoxConnection
            //
            this.groupBoxConnection.Controls.Add(this.buttonDisconnect);
            this.groupBoxConnection.Controls.Add(this.buttonConnect);
            this.groupBoxConnection.Controls.Add(this.comboBoxPorts);
            this.groupBoxConnection.Controls.Add(this.labelPort);
            this.groupBoxConnection.Controls.Add(this.labelConnectionStatus);
            this.groupBoxConnection.Location = new System.Drawing.Point(12, 12);
            this.groupBoxConnection.Name = "groupBoxConnection";
            this.groupBoxConnection.Size = new System.Drawing.Size(300, 100);
            this.groupBoxConnection.TabIndex = 0;
            this.groupBoxConnection.TabStop = false;
            this.groupBoxConnection.Text = "串口连接";
            //
            // buttonDisconnect
            //
            this.buttonDisconnect.Enabled = false;
            this.buttonDisconnect.Location = new System.Drawing.Point(219, 45);
            this.buttonDisconnect.Name = "buttonDisconnect";
            this.buttonDisconnect.Size = new System.Drawing.Size(75, 23);
            this.buttonDisconnect.TabIndex = 4;
            this.buttonDisconnect.Text = "断开";
            this.buttonDisconnect.UseVisualStyleBackColor = true;
            //
            // buttonConnect
            //
            this.buttonConnect.Location = new System.Drawing.Point(138, 45);
            this.buttonConnect.Name = "buttonConnect";
            this.buttonConnect.Size = new System.Drawing.Size(75, 23);
            this.buttonConnect.TabIndex = 3;
            this.buttonConnect.Text = "连接";
            this.buttonConnect.UseVisualStyleBackColor = true;
            //
            // comboBoxPorts
            //
            this.comboBoxPorts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxPorts.FormattingEnabled = true;
            this.comboBoxPorts.Location = new System.Drawing.Point(60, 45);
            this.comboBoxPorts.Name = "comboBoxPorts";
            this.comboBoxPorts.Size = new System.Drawing.Size(72, 23);
            this.comboBoxPorts.TabIndex = 2;
            //
            // labelPort
            //
            this.labelPort.AutoSize = true;
            this.labelPort.Location = new System.Drawing.Point(6, 48);
            this.labelPort.Name = "labelPort";
            this.labelPort.Size = new System.Drawing.Size(44, 15);
            this.labelPort.TabIndex = 1;
            this.labelPort.Text = "端口：";
            //
            // labelConnectionStatus
            //
            this.labelConnectionStatus.AutoSize = true;
            this.labelConnectionStatus.ForeColor = System.Drawing.Color.Red;
            this.labelConnectionStatus.Location = new System.Drawing.Point(6, 19);
            this.labelConnectionStatus.Name = "labelConnectionStatus";
            this.labelConnectionStatus.Size = new System.Drawing.Size(56, 15);
            this.labelConnectionStatus.TabIndex = 0;
            this.labelConnectionStatus.Text = "状态：未连接";
            //
            // groupBoxDeviceStatus
            //
            this.groupBoxDeviceStatus.Controls.Add(this.buttonQueryStatus);
            this.groupBoxDeviceStatus.Controls.Add(this.labelTemp3);
            this.groupBoxDeviceStatus.Controls.Add(this.labelTemp2);
            this.groupBoxDeviceStatus.Controls.Add(this.labelTemp1);
            this.groupBoxDeviceStatus.Controls.Add(this.labelCurrent3);
            this.groupBoxDeviceStatus.Controls.Add(this.labelCurrent2);
            this.groupBoxDeviceStatus.Controls.Add(this.labelCurrent1);
            this.groupBoxDeviceStatus.Location = new System.Drawing.Point(330, 12);
            this.groupBoxDeviceStatus.Name = "groupBoxDeviceStatus";
            this.groupBoxDeviceStatus.Size = new System.Drawing.Size(300, 150);
            this.groupBoxDeviceStatus.TabIndex = 1;
            this.groupBoxDeviceStatus.TabStop = false;
            this.groupBoxDeviceStatus.Text = "设备状态";
            //
            // buttonQueryStatus
            //
            this.buttonQueryStatus.Location = new System.Drawing.Point(219, 19);
            this.buttonQueryStatus.Name = "buttonQueryStatus";
            this.buttonQueryStatus.Size = new System.Drawing.Size(75, 23);
            this.buttonQueryStatus.TabIndex = 6;
            this.buttonQueryStatus.Text = "查询状态";
            this.buttonQueryStatus.UseVisualStyleBackColor = true;
            //
            // labelTemp3
            //
            this.labelTemp3.AutoSize = true;
            this.labelTemp3.Location = new System.Drawing.Point(6, 125);
            this.labelTemp3.Name = "labelTemp3";
            this.labelTemp3.Size = new System.Drawing.Size(80, 15);
            this.labelTemp3.TabIndex = 5;
            this.labelTemp3.Text = "LD温度3：--℃";
            //
            // labelTemp2
            //
            this.labelTemp2.AutoSize = true;
            this.labelTemp2.Location = new System.Drawing.Point(6, 105);
            this.labelTemp2.Name = "labelTemp2";
            this.labelTemp2.Size = new System.Drawing.Size(80, 15);
            this.labelTemp2.TabIndex = 4;
            this.labelTemp2.Text = "LD温度2：--℃";
            //
            // labelTemp1
            //
            this.labelTemp1.AutoSize = true;
            this.labelTemp1.Location = new System.Drawing.Point(6, 85);
            this.labelTemp1.Name = "labelTemp1";
            this.labelTemp1.Size = new System.Drawing.Size(80, 15);
            this.labelTemp1.TabIndex = 3;
            this.labelTemp1.Text = "LD温度1：--℃";
            //
            // labelCurrent3
            //
            this.labelCurrent3.AutoSize = true;
            this.labelCurrent3.Location = new System.Drawing.Point(6, 65);
            this.labelCurrent3.Name = "labelCurrent3";
            this.labelCurrent3.Size = new System.Drawing.Size(76, 15);
            this.labelCurrent3.TabIndex = 2;
            this.labelCurrent3.Text = "电流读数3：--mA";
            //
            // labelCurrent2
            //
            this.labelCurrent2.AutoSize = true;
            this.labelCurrent2.Location = new System.Drawing.Point(6, 45);
            this.labelCurrent2.Name = "labelCurrent2";
            this.labelCurrent2.Size = new System.Drawing.Size(76, 15);
            this.labelCurrent2.TabIndex = 1;
            this.labelCurrent2.Text = "电流读数2：--mA";
            //
            // labelCurrent1
            //
            this.labelCurrent1.AutoSize = true;
            this.labelCurrent1.Location = new System.Drawing.Point(6, 25);
            this.labelCurrent1.Name = "labelCurrent1";
            this.labelCurrent1.Size = new System.Drawing.Size(76, 15);
            this.labelCurrent1.TabIndex = 0;
            this.labelCurrent1.Text = "电流读数1：--mA";
            //
            // groupBoxPowerControl
            //
            this.groupBoxPowerControl.Controls.Add(this.buttonSetPower);
            this.groupBoxPowerControl.Controls.Add(this.buttonQueryPower);
            this.groupBoxPowerControl.Controls.Add(this.numericUpDownPower);
            this.groupBoxPowerControl.Controls.Add(this.labelPowerUnit);
            this.groupBoxPowerControl.Controls.Add(this.labelPower);
            this.groupBoxPowerControl.Controls.Add(this.labelCurrentPower);
            this.groupBoxPowerControl.Location = new System.Drawing.Point(12, 118);
            this.groupBoxPowerControl.Name = "groupBoxPowerControl";
            this.groupBoxPowerControl.Size = new System.Drawing.Size(300, 100);
            this.groupBoxPowerControl.TabIndex = 2;
            this.groupBoxPowerControl.TabStop = false;
            this.groupBoxPowerControl.Text = "功率控制";
            //
            // buttonSetPower
            //
            this.buttonSetPower.Location = new System.Drawing.Point(219, 45);
            this.buttonSetPower.Name = "buttonSetPower";
            this.buttonSetPower.Size = new System.Drawing.Size(75, 23);
            this.buttonSetPower.TabIndex = 5;
            this.buttonSetPower.Text = "设置";
            this.buttonSetPower.UseVisualStyleBackColor = true;
            //
            // buttonQueryPower
            //
            this.buttonQueryPower.Location = new System.Drawing.Point(138, 45);
            this.buttonQueryPower.Name = "buttonQueryPower";
            this.buttonQueryPower.Size = new System.Drawing.Size(75, 23);
            this.buttonQueryPower.TabIndex = 4;
            this.buttonQueryPower.Text = "查询";
            this.buttonQueryPower.UseVisualStyleBackColor = true;
            //
            // numericUpDownPower
            //
            this.numericUpDownPower.DecimalPlaces = 1;
            this.numericUpDownPower.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numericUpDownPower.Location = new System.Drawing.Point(60, 45);
            this.numericUpDownPower.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numericUpDownPower.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numericUpDownPower.Name = "numericUpDownPower";
            this.numericUpDownPower.Size = new System.Drawing.Size(72, 23);
            this.numericUpDownPower.TabIndex = 3;
            this.numericUpDownPower.Value = new decimal(new int[] {
            10,
            0,
            0,
            65536});
            //
            // labelPowerUnit
            //
            this.labelPowerUnit.AutoSize = true;
            this.labelPowerUnit.Location = new System.Drawing.Point(138, 48);
            this.labelPowerUnit.Name = "labelPowerUnit";
            this.labelPowerUnit.Size = new System.Drawing.Size(15, 15);
            this.labelPowerUnit.TabIndex = 2;
            this.labelPowerUnit.Text = "W";
            //
            // labelPower
            //
            this.labelPower.AutoSize = true;
            this.labelPower.Location = new System.Drawing.Point(6, 48);
            this.labelPower.Name = "labelPower";
            this.labelPower.Size = new System.Drawing.Size(44, 15);
            this.labelPower.TabIndex = 1;
            this.labelPower.Text = "功率：";
            //
            // labelCurrentPower
            //
            this.labelCurrentPower.AutoSize = true;
            this.labelCurrentPower.Location = new System.Drawing.Point(6, 19);
            this.labelCurrentPower.Name = "labelCurrentPower";
            this.labelCurrentPower.Size = new System.Drawing.Size(68, 15);
            this.labelCurrentPower.TabIndex = 0;
            this.labelCurrentPower.Text = "当前功率：--W";
            //
            // groupBoxFrequencyControl
            //
            this.groupBoxFrequencyControl.Controls.Add(this.buttonSetFrequency);
            this.groupBoxFrequencyControl.Controls.Add(this.buttonQueryFrequency);
            this.groupBoxFrequencyControl.Controls.Add(this.numericUpDownFrequency);
            this.groupBoxFrequencyControl.Controls.Add(this.labelFrequencyUnit);
            this.groupBoxFrequencyControl.Controls.Add(this.labelFrequency);
            this.groupBoxFrequencyControl.Controls.Add(this.labelCurrentFrequency);
            this.groupBoxFrequencyControl.Location = new System.Drawing.Point(12, 224);
            this.groupBoxFrequencyControl.Name = "groupBoxFrequencyControl";
            this.groupBoxFrequencyControl.Size = new System.Drawing.Size(300, 100);
            this.groupBoxFrequencyControl.TabIndex = 3;
            this.groupBoxFrequencyControl.TabStop = false;
            this.groupBoxFrequencyControl.Text = "脉冲数控制";
            //
            // buttonSetFrequency
            //
            this.buttonSetFrequency.Location = new System.Drawing.Point(219, 45);
            this.buttonSetFrequency.Name = "buttonSetFrequency";
            this.buttonSetFrequency.Size = new System.Drawing.Size(75, 23);
            this.buttonSetFrequency.TabIndex = 5;
            this.buttonSetFrequency.Text = "设置";
            this.buttonSetFrequency.UseVisualStyleBackColor = true;
            //
            // buttonQueryFrequency
            //
            this.buttonQueryFrequency.Location = new System.Drawing.Point(138, 45);
            this.buttonQueryFrequency.Name = "buttonQueryFrequency";
            this.buttonQueryFrequency.Size = new System.Drawing.Size(75, 23);
            this.buttonQueryFrequency.TabIndex = 4;
            this.buttonQueryFrequency.Text = "查询";
            this.buttonQueryFrequency.UseVisualStyleBackColor = true;
            //
            // numericUpDownFrequency
            //
            this.numericUpDownFrequency.Location = new System.Drawing.Point(60, 45);
            this.numericUpDownFrequency.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numericUpDownFrequency.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownFrequency.Name = "numericUpDownFrequency";
            this.numericUpDownFrequency.Size = new System.Drawing.Size(72, 23);
            this.numericUpDownFrequency.TabIndex = 3;
            this.numericUpDownFrequency.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            //
            // labelFrequencyUnit
            //
            this.labelFrequencyUnit.AutoSize = true;
            this.labelFrequencyUnit.Location = new System.Drawing.Point(138, 48);
            this.labelFrequencyUnit.Name = "labelFrequencyUnit";
            this.labelFrequencyUnit.Size = new System.Drawing.Size(19, 15);
            this.labelFrequencyUnit.TabIndex = 2;
            this.labelFrequencyUnit.Text = "个";
            //
            // labelFrequency
            //
            this.labelFrequency.AutoSize = true;
            this.labelFrequency.Location = new System.Drawing.Point(6, 48);
            this.labelFrequency.Name = "labelFrequency";
            this.labelFrequency.Size = new System.Drawing.Size(56, 15);
            this.labelFrequency.TabIndex = 1;
            this.labelFrequency.Text = "脉冲数：";
            //
            // labelCurrentFrequency
            //
            this.labelCurrentFrequency.AutoSize = true;
            this.labelCurrentFrequency.Location = new System.Drawing.Point(6, 19);
            this.labelCurrentFrequency.Name = "labelCurrentFrequency";
            this.labelCurrentFrequency.Size = new System.Drawing.Size(80, 15);
            this.labelCurrentFrequency.TabIndex = 0;
            this.labelCurrentFrequency.Text = "当前脉冲数：--个";
            //
            // groupBoxDurationControl
            //
            this.groupBoxDurationControl.Controls.Add(this.buttonSetDuration);
            this.groupBoxDurationControl.Controls.Add(this.buttonQueryDuration);
            this.groupBoxDurationControl.Controls.Add(this.numericUpDownDuration);
            this.groupBoxDurationControl.Controls.Add(this.labelDurationUnit);
            this.groupBoxDurationControl.Controls.Add(this.labelDuration);
            this.groupBoxDurationControl.Controls.Add(this.labelCurrentDuration);
            this.groupBoxDurationControl.Location = new System.Drawing.Point(330, 168);
            this.groupBoxDurationControl.Name = "groupBoxDurationControl";
            this.groupBoxDurationControl.Size = new System.Drawing.Size(300, 100);
            this.groupBoxDurationControl.TabIndex = 4;
            this.groupBoxDurationControl.TabStop = false;
            this.groupBoxDurationControl.Text = "脉冲持续时间控制";
            //
            // buttonSetDuration
            //
            this.buttonSetDuration.Location = new System.Drawing.Point(219, 45);
            this.buttonSetDuration.Name = "buttonSetDuration";
            this.buttonSetDuration.Size = new System.Drawing.Size(75, 23);
            this.buttonSetDuration.TabIndex = 5;
            this.buttonSetDuration.Text = "设置";
            this.buttonSetDuration.UseVisualStyleBackColor = true;
            //
            // buttonQueryDuration
            //
            this.buttonQueryDuration.Location = new System.Drawing.Point(138, 45);
            this.buttonQueryDuration.Name = "buttonQueryDuration";
            this.buttonQueryDuration.Size = new System.Drawing.Size(75, 23);
            this.buttonQueryDuration.TabIndex = 4;
            this.buttonQueryDuration.Text = "查询";
            this.buttonQueryDuration.UseVisualStyleBackColor = true;
            //
            // numericUpDownDuration
            //
            this.numericUpDownDuration.DecimalPlaces = 1;
            this.numericUpDownDuration.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numericUpDownDuration.Location = new System.Drawing.Point(60, 45);
            this.numericUpDownDuration.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDownDuration.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownDuration.Name = "numericUpDownDuration";
            this.numericUpDownDuration.Size = new System.Drawing.Size(72, 23);
            this.numericUpDownDuration.TabIndex = 3;
            this.numericUpDownDuration.Value = new decimal(new int[] {
            20,
            0,
            0,
            65536});
            //
            // labelDurationUnit
            //
            this.labelDurationUnit.AutoSize = true;
            this.labelDurationUnit.Location = new System.Drawing.Point(138, 48);
            this.labelDurationUnit.Name = "labelDurationUnit";
            this.labelDurationUnit.Size = new System.Drawing.Size(23, 15);
            this.labelDurationUnit.TabIndex = 2;
            this.labelDurationUnit.Text = "ms";
            //
            // labelDuration
            //
            this.labelDuration.AutoSize = true;
            this.labelDuration.Location = new System.Drawing.Point(6, 48);
            this.labelDuration.Name = "labelDuration";
            this.labelDuration.Size = new System.Drawing.Size(56, 15);
            this.labelDuration.TabIndex = 1;
            this.labelDuration.Text = "持续时间：";
            //
            // labelCurrentDuration
            //
            this.labelCurrentDuration.AutoSize = true;
            this.labelCurrentDuration.Location = new System.Drawing.Point(6, 19);
            this.labelCurrentDuration.Name = "labelCurrentDuration";
            this.labelCurrentDuration.Size = new System.Drawing.Size(98, 15);
            this.labelCurrentDuration.TabIndex = 0;
            this.labelCurrentDuration.Text = "当前持续时间：--ms";
            //
            // groupBoxLaserControl
            //
            this.groupBoxLaserControl.Controls.Add(this.buttonLaserOff);
            this.groupBoxLaserControl.Controls.Add(this.buttonLaserOn);
            this.groupBoxLaserControl.Controls.Add(this.buttonQueryLaserStatus);
            this.groupBoxLaserControl.Controls.Add(this.labelLaserStatus);
            this.groupBoxLaserControl.Location = new System.Drawing.Point(330, 274);
            this.groupBoxLaserControl.Name = "groupBoxLaserControl";
            this.groupBoxLaserControl.Size = new System.Drawing.Size(300, 100);
            this.groupBoxLaserControl.TabIndex = 5;
            this.groupBoxLaserControl.TabStop = false;
            this.groupBoxLaserControl.Text = "激光控制";
            //
            // buttonLaserOff
            //
            this.buttonLaserOff.Location = new System.Drawing.Point(219, 45);
            this.buttonLaserOff.Name = "buttonLaserOff";
            this.buttonLaserOff.Size = new System.Drawing.Size(75, 23);
            this.buttonLaserOff.TabIndex = 3;
            this.buttonLaserOff.Text = "关闭激光";
            this.buttonLaserOff.UseVisualStyleBackColor = true;
            //
            // buttonLaserOn
            //
            this.buttonLaserOn.Location = new System.Drawing.Point(138, 45);
            this.buttonLaserOn.Name = "buttonLaserOn";
            this.buttonLaserOn.Size = new System.Drawing.Size(75, 23);
            this.buttonLaserOn.TabIndex = 2;
            this.buttonLaserOn.Text = "开启激光";
            this.buttonLaserOn.UseVisualStyleBackColor = true;
            //
            // buttonQueryLaserStatus
            //
            this.buttonQueryLaserStatus.Location = new System.Drawing.Point(6, 45);
            this.buttonQueryLaserStatus.Name = "buttonQueryLaserStatus";
            this.buttonQueryLaserStatus.Size = new System.Drawing.Size(75, 23);
            this.buttonQueryLaserStatus.TabIndex = 1;
            this.buttonQueryLaserStatus.Text = "查询状态";
            this.buttonQueryLaserStatus.UseVisualStyleBackColor = true;
            //
            // labelLaserStatus
            //
            this.labelLaserStatus.AutoSize = true;
            this.labelLaserStatus.Location = new System.Drawing.Point(6, 19);
            this.labelLaserStatus.Name = "labelLaserStatus";
            this.labelLaserStatus.Size = new System.Drawing.Size(80, 15);
            this.labelLaserStatus.TabIndex = 0;
            this.labelLaserStatus.Text = "激光状态：未知";
            //
            // textBoxLog
            //
            this.textBoxLog.Location = new System.Drawing.Point(12, 350);
            this.textBoxLog.Multiline = true;
            this.textBoxLog.Name = "textBoxLog";
            this.textBoxLog.ReadOnly = true;
            this.textBoxLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxLog.Size = new System.Drawing.Size(618, 120);
            this.textBoxLog.TabIndex = 6;
            //
            // labelLog
            //
            this.labelLog.AutoSize = true;
            this.labelLog.Location = new System.Drawing.Point(12, 332);
            this.labelLog.Name = "labelLog";
            this.labelLog.Size = new System.Drawing.Size(56, 15);
            this.labelLog.TabIndex = 7;
            this.labelLog.Text = "操作日志";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(642, 482);
            this.Controls.Add(this.labelLog);
            this.Controls.Add(this.textBoxLog);
            this.Controls.Add(this.groupBoxLaserControl);
            this.Controls.Add(this.groupBoxDurationControl);
            this.Controls.Add(this.groupBoxFrequencyControl);
            this.Controls.Add(this.groupBoxPowerControl);
            this.Controls.Add(this.groupBoxDeviceStatus);
            this.Controls.Add(this.groupBoxConnection);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "迈瑞激光控制系统";
            this.groupBoxConnection.ResumeLayout(false);
            this.groupBoxConnection.PerformLayout();
            this.groupBoxDeviceStatus.ResumeLayout(false);
            this.groupBoxDeviceStatus.PerformLayout();
            this.groupBoxPowerControl.ResumeLayout(false);
            this.groupBoxPowerControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownPower)).EndInit();
            this.groupBoxFrequencyControl.ResumeLayout(false);
            this.groupBoxFrequencyControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownFrequency)).EndInit();
            this.groupBoxDurationControl.ResumeLayout(false);
            this.groupBoxDurationControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDuration)).EndInit();
            this.groupBoxLaserControl.ResumeLayout(false);
            this.groupBoxLaserControl.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}
