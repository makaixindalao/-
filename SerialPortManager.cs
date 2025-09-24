using System.IO.Ports;
using System.Text;

namespace 迈瑞连续光源
{
    /// <summary>
    /// 串口通信管理类
    /// 作者: mkx
    /// 日期: 2025-09-23
    /// 功能: 管理串口连接、数据收发、错误处理等基础功能
    /// </summary>
    public class SerialPortManager : IDisposable
    {
        private SerialPort? _serialPort;
        private bool _isConnected = false;
        private readonly object _lockObject = new object();
        private readonly List<byte> _receiveBuffer = new List<byte>();

        /// <summary>
        /// 串口连接状态改变事件
        /// </summary>
        public event EventHandler<bool>? ConnectionStatusChanged;

        /// <summary>
        /// 数据接收事件
        /// </summary>
        public event EventHandler<byte[]>? DataReceived;

        /// <summary>
        /// 错误发生事件
        /// </summary>
        public event EventHandler<string>? ErrorOccurred;

        /// <summary>
        /// 获取当前连接状态
        /// </summary>
        public bool IsConnected => _isConnected;

        /// <summary>
        /// 获取当前串口名称
        /// </summary>
        public string? CurrentPortName => _serialPort?.PortName;

        /// <summary>
        /// 获取可用的串口列表
        /// </summary>
        /// <returns>可用串口名称数组</returns>
        public static string[] GetAvailablePorts()
        {
            try
            {
                return SerialPort.GetPortNames();
            }
            catch (Exception ex)
            {
                throw new Exception($"获取串口列表失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 连接串口
        /// </summary>
        /// <param name="portName">串口名称</param>
        /// <param name="baudRate">波特率，默认9600</param>
        /// <param name="dataBits">数据位，默认8</param>
        /// <param name="stopBits">停止位，默认1</param>
        /// <param name="parity">校验位，默认无校验</param>
        /// <returns>连接是否成功</returns>
        public bool Connect(string portName, int baudRate = 9600, int dataBits = 8,
                           StopBits stopBits = StopBits.One, Parity parity = Parity.None)
        {
            lock (_lockObject)
            {
                try
                {
                    // 如果已连接，先断开
                    if (_isConnected)
                    {
                        Disconnect();
                    }

                    // 创建串口实例
                    _serialPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits)
                    {
                        ReadTimeout = 1000,
                        WriteTimeout = 1000,
                        Handshake = Handshake.None
                    };

                    // 注册数据接收事件
                    _serialPort.DataReceived += OnDataReceived;
                    _serialPort.ErrorReceived += OnErrorReceived;

                    // 打开串口
                    _serialPort.Open();
                    _isConnected = true;

                    // 触发连接状态改变事件
                    ConnectionStatusChanged?.Invoke(this, true);

                    return true;
                }
                catch (Exception ex)
                {
                    _isConnected = false;
                    ErrorOccurred?.Invoke(this, $"串口连接失败: {ex.Message}");
                    return false;
                }
            }
        }

        /// <summary>
        /// 断开串口连接
        /// </summary>
        public void Disconnect()
        {
            lock (_lockObject)
            {
                try
                {
                    if (_serialPort != null)
                    {
                        if (_serialPort.IsOpen)
                        {
                            _serialPort.Close();
                        }
                        _serialPort.DataReceived -= OnDataReceived;
                        _serialPort.ErrorReceived -= OnErrorReceived;
                        _serialPort.Dispose();
                        _serialPort = null;
                    }

                    _isConnected = false;
                    ConnectionStatusChanged?.Invoke(this, false);
                }
                catch (Exception ex)
                {
                    ErrorOccurred?.Invoke(this, $"串口断开失败: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="data">要发送的字节数组</param>
        /// <returns>发送是否成功</returns>
        public bool SendData(byte[] data)
        {
            lock (_lockObject)
            {
                try
                {
                    if (!_isConnected || _serialPort == null || !_serialPort.IsOpen)
                    {
                        ErrorOccurred?.Invoke(this, "串口未连接，无法发送数据");
                        return false;
                    }

                    _serialPort.Write(data, 0, data.Length);
                    return true;
                }
                catch (Exception ex)
                {
                    ErrorOccurred?.Invoke(this, $"数据发送失败: {ex.Message}");
                    return false;
                }
            }
        }

        /// <summary>
        /// 发送十六进制字符串数据
        /// </summary>
        /// <param name="hexString">十六进制字符串，如"EF EF 02 50 30"</param>
        /// <returns>发送是否成功</returns>
        public bool SendHexString(string hexString)
        {
            try
            {
                byte[] data = ConvertHexStringToBytes(hexString);
                return SendData(data);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"十六进制数据转换失败: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 将十六进制字符串转换为字节数组
        /// </summary>
        /// <param name="hexString">十六进制字符串</param>
        /// <returns>字节数组</returns>
        private static byte[] ConvertHexStringToBytes(string hexString)
        {
            // 移除空格和其他分隔符
            string cleanHex = hexString.Replace(" ", "").Replace("-", "").Replace(":", "");

            if (cleanHex.Length % 2 != 0)
            {
                throw new ArgumentException("十六进制字符串长度必须是偶数");
            }

            byte[] bytes = new byte[cleanHex.Length / 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                bytes[i] = Convert.ToByte(cleanHex.Substring(i * 2, 2), 16);
            }

            return bytes;
        }

        /// <summary>
        /// 将字节数组转换为十六进制字符串
        /// </summary>
        /// <param name="bytes">字节数组</param>
        /// <returns>十六进制字符串</returns>
        public static string ConvertBytesToHexString(byte[] bytes)
        {
            StringBuilder sb = new StringBuilder();
            foreach (byte b in bytes)
            {
                sb.Append($"{b:X2} ");
            }
            return sb.ToString().Trim();
        }

        /// <summary>
        /// 数据接收事件处理
        /// </summary>
        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                if (_serialPort != null && _serialPort.IsOpen)
                {
                    int bytesToRead = _serialPort.BytesToRead;
                    if (bytesToRead > 0)
                    {
                        byte[] buffer = new byte[bytesToRead];
                        int actualRead = _serialPort.Read(buffer, 0, bytesToRead);

                        lock (_lockObject)
                        {
                            // 将接收到的数据添加到缓冲区
                            for (int i = 0; i < actualRead; i++)
                            {
                                _receiveBuffer.Add(buffer[i]);
                            }

                            // 尝试解析完整的数据包
                            ProcessReceiveBuffer();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(this, $"数据接收处理失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 处理接收缓冲区，提取完整的数据包
        /// </summary>
        private void ProcessReceiveBuffer()
        {
            while (_receiveBuffer.Count >= 5) // 最小数据包长度
            {
                // 查找包头 0xED 0xFA
                int headerIndex = -1;
                for (int i = 0; i <= _receiveBuffer.Count - 2; i++)
                {
                    if (_receiveBuffer[i] == 0xED && _receiveBuffer[i + 1] == 0xFA)
                    {
                        headerIndex = i;
                        break;
                    }
                }

                if (headerIndex == -1)
                {
                    // 没有找到包头，清空缓冲区
                    _receiveBuffer.Clear();
                    break;
                }

                // 移除包头前的无效数据
                if (headerIndex > 0)
                {
                    _receiveBuffer.RemoveRange(0, headerIndex);
                }

                // 检查是否有足够的数据来读取长度字段
                if (_receiveBuffer.Count < 3)
                {
                    break; // 等待更多数据
                }

                // 获取数据包长度
                byte len = _receiveBuffer[2];
                int totalPacketLength = len + 3; // LEN + HEAD1 + HEAD2 + SUM

                // 检查是否接收到完整的数据包
                if (_receiveBuffer.Count < totalPacketLength)
                {
                    break; // 等待更多数据
                }

                // 提取完整的数据包
                byte[] packet = new byte[totalPacketLength];
                for (int i = 0; i < totalPacketLength; i++)
                {
                    packet[i] = _receiveBuffer[i];
                }

                // 从缓冲区移除已处理的数据包
                _receiveBuffer.RemoveRange(0, totalPacketLength);

                // 触发数据接收事件
                DataReceived?.Invoke(this, packet);
            }
        }

        /// <summary>
        /// 串口错误事件处理
        /// </summary>
        private void OnErrorReceived(object sender, SerialErrorReceivedEventArgs e)
        {
            ErrorOccurred?.Invoke(this, $"串口错误: {e.EventType}");
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            Disconnect();
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// 析构函数
        /// </summary>
        ~SerialPortManager()
        {
            Dispose();
        }
    }
}
