namespace 迈瑞连续光源
{
    /// <summary>
    /// 主窗体类
    /// 作者: mkx
    /// 日期: 2025-09-23
    /// 功能: 激光控制系统主界面，实现串口连接、设备控制等功能
    /// </summary>
    public partial class Form1 : Form
    {
        private SerialPortManager? _serialPortManager;
        private System.Windows.Forms.Timer? _statusTimer;

        public Form1()
        {
            InitializeComponent();
            InitializeForm();
        }

        /// <summary>
        /// 初始化窗体
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void InitializeForm()
        {
            // 初始化串口管理器
            _serialPortManager = new SerialPortManager();
            _serialPortManager.ConnectionStatusChanged += OnConnectionStatusChanged;
            _serialPortManager.DataReceived += OnDataReceived;
            _serialPortManager.ErrorOccurred += OnErrorOccurred;

            // 初始化定时器用于定期查询状态
            _statusTimer = new System.Windows.Forms.Timer();
            _statusTimer.Interval = 2000; // 2秒间隔
            _statusTimer.Tick += OnStatusTimerTick;

            // 绑定事件处理程序
            BindEventHandlers();

            // 刷新串口列表
            RefreshPortList();

            // 记录日志
            LogMessage("系统初始化完成");
        }

        /// <summary>
        /// 绑定事件处理程序
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void BindEventHandlers()
        {
            // 串口连接相关
            buttonConnect.Click += ButtonConnect_Click;
            buttonDisconnect.Click += ButtonDisconnect_Click;
            comboBoxPorts.DropDown += ComboBoxPorts_DropDown;

            // 设备状态查询
            buttonQueryStatus.Click += ButtonQueryStatus_Click;

            // 功率控制
            buttonQueryPower.Click += ButtonQueryPower_Click;
            buttonSetPower.Click += ButtonSetPower_Click;

            // 频率控制
            buttonQueryFrequency.Click += ButtonQueryFrequency_Click;
            buttonSetFrequency.Click += ButtonSetFrequency_Click;

            // 脉宽控制
            buttonQueryDuration.Click += ButtonQueryDuration_Click;
            buttonSetDuration.Click += ButtonSetDuration_Click;

            // 激光控制
            buttonQueryLaserStatus.Click += ButtonQueryLaserStatus_Click;
            buttonLaserOn.Click += ButtonLaserOn_Click;
            buttonLaserOff.Click += ButtonLaserOff_Click;

            // 窗体关闭事件
            this.FormClosing += Form1_FormClosing;
        }

        /// <summary>
        /// 刷新串口列表
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void RefreshPortList()
        {
            try
            {
                comboBoxPorts.Items.Clear();
                string[] ports = SerialPortManager.GetAvailablePorts();
                comboBoxPorts.Items.AddRange(ports);

                if (ports.Length > 0)
                {
                    comboBoxPorts.SelectedIndex = 0;
                }

                LogMessage($"发现 {ports.Length} 个可用串口");
            }
            catch (Exception ex)
            {
                LogMessage($"刷新串口列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 串口下拉框展开事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ComboBoxPorts_DropDown(object? sender, EventArgs e)
        {
            RefreshPortList();
        }

        /// <summary>
        /// 连接按钮点击事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ButtonConnect_Click(object? sender, EventArgs e)
        {
            try
            {
                if (comboBoxPorts.SelectedItem == null)
                {
                    MessageBox.Show("请选择串口", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string portName = comboBoxPorts.SelectedItem.ToString()!;
                LogMessage($"正在连接串口 {portName}...");

                // 禁用连接按钮防止重复点击
                buttonConnect.Enabled = false;

                if (_serialPortManager!.Connect(portName))
                {
                    LogMessage($"串口 {portName} 连接成功");
                    _statusTimer!.Start(); // 开始定期查询状态
                }
                else
                {
                    LogMessage($"串口 {portName} 连接失败");
                    MessageBox.Show($"串口 {portName} 连接失败，请检查串口是否被其他程序占用",
                                  "连接失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    buttonConnect.Enabled = true; // 重新启用连接按钮
                }
            }
            catch (Exception ex)
            {
                LogMessage($"连接串口异常: {ex.Message}");
                MessageBox.Show($"连接串口异常: {ex.Message}", "系统错误",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                buttonConnect.Enabled = true; // 重新启用连接按钮
            }
        }

        /// <summary>
        /// 断开按钮点击事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ButtonDisconnect_Click(object? sender, EventArgs e)
        {
            _statusTimer!.Stop(); // 停止定期查询
            _serialPortManager!.Disconnect();
            LogMessage("串口已断开");
        }

        /// <summary>
        /// 连接状态改变事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void OnConnectionStatusChanged(object? sender, bool isConnected)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<object?, bool>(OnConnectionStatusChanged), sender, isConnected);
                return;
            }

            if (isConnected)
            {
                labelConnectionStatus.Text = $"状态：已连接 ({_serialPortManager!.CurrentPortName})";
                labelConnectionStatus.ForeColor = Color.Green;
                buttonConnect.Enabled = false;
                buttonDisconnect.Enabled = true;
                comboBoxPorts.Enabled = false;

                // 启用控制按钮
                EnableControlButtons(true);
            }
            else
            {
                labelConnectionStatus.Text = "状态：未连接";
                labelConnectionStatus.ForeColor = Color.Red;
                buttonConnect.Enabled = true;
                buttonDisconnect.Enabled = false;
                comboBoxPorts.Enabled = true;

                // 禁用控制按钮
                EnableControlButtons(false);

                // 清空状态显示
                ClearStatusDisplay();
            }
        }

        /// <summary>
        /// 启用或禁用控制按钮
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void EnableControlButtons(bool enabled)
        {
            buttonQueryStatus.Enabled = enabled;
            buttonQueryPower.Enabled = enabled;
            buttonSetPower.Enabled = enabled;
            buttonQueryFrequency.Enabled = enabled;
            buttonSetFrequency.Enabled = enabled;
            buttonQueryDuration.Enabled = enabled;
            buttonSetDuration.Enabled = enabled;
            buttonQueryLaserStatus.Enabled = enabled;
            buttonLaserOn.Enabled = enabled;
            buttonLaserOff.Enabled = enabled;
        }

        /// <summary>
        /// 清空状态显示
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ClearStatusDisplay()
        {
            labelCurrent1.Text = "电流读数1：--mA";
            labelCurrent2.Text = "电流读数2：--mA";
            labelCurrent3.Text = "电流读数3：--mA";
            labelTemp1.Text = "LD温度1：--℃";
            labelTemp2.Text = "LD温度2：--℃";
            labelTemp3.Text = "LD温度3：--℃";
            labelCurrentPower.Text = "当前功率：--W";
            labelCurrentFrequency.Text = "当前脉冲数：--个";
            labelCurrentDuration.Text = "当前持续时间：--ms";
            labelLaserStatus.Text = "激光状态：未知";
        }

        /// <summary>
        /// 数据接收事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void OnDataReceived(object? sender, byte[] data)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<object?, byte[]>(OnDataReceived), sender, data);
                return;
            }

            string hexString = SerialPortManager.ConvertBytesToHexString(data);
            LogMessage($"接收数据: {hexString} (长度: {data.Length} 字节)");

            // 详细解析接收数据格式
            if (data.Length >= 5)
            {
                LogMessage($"  包头: {data[0]:X2} {data[1]:X2}");
                LogMessage($"  长度: {data[2]:X2} ({data[2]})");
                LogMessage($"  地址: {data[3]:X2}");
                if (data.Length > 5)
                {
                    string dataHex = "";
                    for (int i = 4; i < data.Length - 1; i++)
                    {
                        dataHex += $"{data[i]:X2} ";
                    }
                    LogMessage($"  数据: {dataHex.Trim()}");
                }
                LogMessage($"  校验: {data[^1]:X2}");
            }

            // 解析接收到的数据
            var parseResult = LaserProtocol.ParseReceivedPacket(data);
            if (parseResult.Success)
            {
                ProcessReceivedData(parseResult.Address, parseResult.Data);
            }
            else
            {
                LogMessage($"数据解析失败: {parseResult.ErrorMessage}");
            }
        }

        /// <summary>
        /// 处理接收到的数据
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ProcessReceivedData(byte address, byte[] data)
        {
            // 记录详细的接收信息
            string dataHex = data.Length > 0 ? SerialPortManager.ConvertBytesToHexString(data) : "无数据";
            LogMessage($"解析成功 - 地址位: 0x{address:X2}, 数据长度: {data.Length}, 数据: {dataHex}");

            switch (address)
            {
                case LaserProtocol.ADDR_DEVICE_STATUS:
                    LogMessage("处理设备状态响应");
                    ProcessDeviceStatusResponse(data);
                    break;
                case LaserProtocol.ADDR_TARGET_POWER_QUERY:
                    LogMessage("处理目标功率查询响应");
                    ProcessTargetPowerResponse(data);
                    break;
                case LaserProtocol.ADDR_FREQUENCY_QUERY:
                    LogMessage("处理脉冲数查询响应");
                    ProcessFrequencyResponse(data);
                    break;
                case LaserProtocol.ADDR_DURATION_QUERY:
                    LogMessage("处理脉冲持续时间查询响应");
                    ProcessDurationResponse(data);
                    break;
                case LaserProtocol.ADDR_SOFT_ACTIVE_QUERY:
                    LogMessage("处理软激活状态查询响应");
                    ProcessSoftActiveResponse(data);
                    break;
                default:
                    LogMessage($"未知地址位响应: 0x{address:X2}, 数据: {dataHex}");
                    break;
            }
        }

        /// <summary>
        /// 错误发生事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void OnErrorOccurred(object? sender, string errorMessage)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<object?, string>(OnErrorOccurred), sender, errorMessage);
                return;
            }

            LogMessage($"错误: {errorMessage}");
        }

        /// <summary>
        /// 记录日志消息
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void LogMessage(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(LogMessage), message);
                return;
            }

            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            string logEntry = $"[{timestamp}] {message}";

            textBoxLog.AppendText(logEntry + Environment.NewLine);
            textBoxLog.SelectionStart = textBoxLog.Text.Length;
            textBoxLog.ScrollToCaret();
        }

        /// <summary>
        /// 定时器事件，定期查询设备状态
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void OnStatusTimerTick(object? sender, EventArgs e)
        {
            if (_serialPortManager != null && _serialPortManager.IsConnected)
            {
                // 定期查询设备状态
                SendCommand(LaserProtocol.BuildDeviceStatusQuery(), "查询设备状态");
            }
        }

        /// <summary>
        /// 查询设备状态按钮点击事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ButtonQueryStatus_Click(object? sender, EventArgs e)
        {
            SendCommand(LaserProtocol.BuildDeviceStatusQuery(), "查询设备状态");
        }

        /// <summary>
        /// 查询功率按钮点击事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ButtonQueryPower_Click(object? sender, EventArgs e)
        {
            SendCommand(LaserProtocol.BuildTargetPowerQuery(), "查询目标功率");
        }

        /// <summary>
        /// 设置功率按钮点击事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ButtonSetPower_Click(object? sender, EventArgs e)
        {
            try
            {
                decimal powerW = numericUpDownPower.Value;
                int powerMw = (int)(powerW * 1000); // 转换为毫瓦

                // 数据验证
                if (powerW < 0 || powerW > 20)
                {
                    MessageBox.Show("功率值必须在0-20W范围内", "参数错误",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SendCommand(LaserProtocol.BuildTargetPowerSet(powerMw), $"设置目标功率为 {powerW}W");
            }
            catch (Exception ex)
            {
                LogMessage($"设置功率失败: {ex.Message}");
                MessageBox.Show($"设置功率失败: {ex.Message}", "错误",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 查询脉冲数按钮点击事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ButtonQueryFrequency_Click(object? sender, EventArgs e)
        {
            SendCommand(LaserProtocol.BuildFrequencyQuery(), "查询脉冲数");
        }

        /// <summary>
        /// 设置脉冲数按钮点击事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ButtonSetFrequency_Click(object? sender, EventArgs e)
        {
            try
            {
                int pulseCount = (int)numericUpDownFrequency.Value;

                // 数据验证
                if (pulseCount < 1 || pulseCount > 500)
                {
                    MessageBox.Show("脉冲数必须在1-500个范围内", "参数错误",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SendCommand(LaserProtocol.BuildFrequencySet(pulseCount), $"设置脉冲数为 {pulseCount}个");
            }
            catch (Exception ex)
            {
                LogMessage($"设置脉冲数失败: {ex.Message}");
                MessageBox.Show($"设置脉冲数失败: {ex.Message}", "错误",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 查询脉冲持续时间按钮点击事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ButtonQueryDuration_Click(object? sender, EventArgs e)
        {
            SendCommand(LaserProtocol.BuildDurationQuery(), "查询脉冲持续时间");
        }

        /// <summary>
        /// 设置脉冲持续时间按钮点击事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ButtonSetDuration_Click(object? sender, EventArgs e)
        {
            try
            {
                decimal durationMs = numericUpDownDuration.Value;
                int durationUs = (int)(durationMs * 1000); // 转换为微秒

                // 数据验证
                if (durationMs < 1 || durationMs > 10)
                {
                    MessageBox.Show("脉冲持续时间必须在1-10ms范围内", "参数错误",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SendCommand(LaserProtocol.BuildDurationSet(durationUs), $"设置脉冲持续时间为 {durationMs}ms");
            }
            catch (Exception ex)
            {
                LogMessage($"设置脉冲持续时间失败: {ex.Message}");
                MessageBox.Show($"设置脉冲持续时间失败: {ex.Message}", "错误",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 查询激光状态按钮点击事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ButtonQueryLaserStatus_Click(object? sender, EventArgs e)
        {
            SendCommand(LaserProtocol.BuildSoftActiveQuery(), "查询激光状态");
        }

        /// <summary>
        /// 开启激光按钮点击事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ButtonLaserOn_Click(object? sender, EventArgs e)
        {
            SendCommand(LaserProtocol.BuildSoftActiveSet(true), "开启激光");
        }

        /// <summary>
        /// 关闭激光按钮点击事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ButtonLaserOff_Click(object? sender, EventArgs e)
        {
            SendCommand(LaserProtocol.BuildSoftActiveSet(false), "关闭激光");
        }

        /// <summary>
        /// 发送命令
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void SendCommand(byte[] command, string description)
        {
            try
            {
                if (_serialPortManager == null || !_serialPortManager.IsConnected)
                {
                    LogMessage("串口未连接，无法发送命令");
                    MessageBox.Show("串口未连接，请先连接串口", "连接错误",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string hexString = SerialPortManager.ConvertBytesToHexString(command);
                LogMessage($"发送命令: {description}");
                LogMessage($"发送数据: {hexString} (长度: {command.Length} 字节)");

                // 验证发送的命令格式
                if (command.Length >= 5)
                {
                    LogMessage($"  包头: {command[0]:X2} {command[1]:X2}");
                    LogMessage($"  长度: {command[2]:X2} ({command[2]})");
                    LogMessage($"  地址: {command[3]:X2}");
                    if (command.Length > 5)
                    {
                        string dataHex = "";
                        for (int i = 4; i < command.Length - 1; i++)
                        {
                            dataHex += $"{command[i]:X2} ";
                        }
                        LogMessage($"  数据: {dataHex.Trim()}");
                    }
                    LogMessage($"  校验: {command[command.Length - 1]:X2}");
                }

                if (!_serialPortManager.SendData(command))
                {
                    LogMessage($"命令发送失败: {description}");
                    MessageBox.Show($"命令发送失败: {description}", "通信错误",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    LogMessage("命令发送成功，等待响应...");
                }
            }
            catch (Exception ex)
            {
                LogMessage($"发送命令异常: {ex.Message}");
                MessageBox.Show($"发送命令异常: {ex.Message}", "系统错误",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 处理设备状态响应
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ProcessDeviceStatusResponse(byte[] data)
        {
            var status = LaserProtocol.ParseDeviceStatus(data);
            if (status != null)
            {
                labelCurrent1.Text = $"电流读数1：{status.CurrentRead1}mA";
                labelCurrent2.Text = $"电流读数2：{status.CurrentRead2}mA";
                labelCurrent3.Text = $"电流读数3：{status.CurrentRead3}mA";
                labelTemp1.Text = $"LD温度1：{status.LdTemperature1:F2}℃";
                labelTemp2.Text = $"LD温度2：{status.LdTemperature2:F2}℃";
                labelTemp3.Text = $"LD温度3：{status.LdTemperature3:F2}℃";

                LogMessage("设备状态更新成功");
            }
            else
            {
                LogMessage("设备状态解析失败");
            }
        }

        /// <summary>
        /// 处理目标功率响应
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ProcessTargetPowerResponse(byte[] data)
        {
            int powerMw = LaserProtocol.ParseTargetPower(data);
            decimal powerW = powerMw / 1000.0m; // 转换为瓦特
            labelCurrentPower.Text = $"当前功率：{powerW:F1}W";
            LogMessage($"目标功率：{powerW:F1}W");
        }

        /// <summary>
        /// 处理脉冲数响应
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ProcessFrequencyResponse(byte[] data)
        {
            int pulseCount = LaserProtocol.ParseFrequency(data);
            labelCurrentFrequency.Text = $"当前脉冲数：{pulseCount}个";
            LogMessage($"脉冲数：{pulseCount}个");
        }

        /// <summary>
        /// 处理脉冲持续时间响应
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ProcessDurationResponse(byte[] data)
        {
            int durationUs = LaserProtocol.ParseDuration(data);
            decimal durationMs = durationUs / 1000.0m; // 转换为毫秒
            labelCurrentDuration.Text = $"当前持续时间：{durationMs:F1}ms";
            LogMessage($"脉冲持续时间：{durationMs:F1}ms");
        }

        /// <summary>
        /// 处理软激活状态响应
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void ProcessSoftActiveResponse(byte[] data)
        {
            bool isActive = LaserProtocol.ParseSoftActive(data);
            labelLaserStatus.Text = $"激光状态：{(isActive ? "激活" : "关断")}";
            labelLaserStatus.ForeColor = isActive ? Color.Green : Color.Red;
            LogMessage($"激光状态：{(isActive ? "激活" : "关断")}");
        }

        /// <summary>
        /// 窗体关闭事件
        /// 修改记录: 2025-09-23 mkx 创建
        /// </summary>
        private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _statusTimer?.Stop();
            _serialPortManager?.Dispose();
        }
    }
}
