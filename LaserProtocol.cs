using System;
using System.Collections.Generic;
using System.Linq;

namespace 迈瑞连续光源
{
    /// <summary>
    /// 激光控制协议通信类
    /// 作者: mkx
    /// 日期: 2025-09-23
    /// 功能: 实现激光控制协议的数据包构建、解析、校验等功能
    /// </summary>
    public static class LaserProtocol
    {
        // 协议常量定义
        public const byte SEND_HEAD1 = 0xEF;
        public const byte SEND_HEAD2 = 0xEF;
        public const byte RECV_HEAD1 = 0xED;
        public const byte RECV_HEAD2 = 0xFA;

        // 地址位定义
        public const byte ADDR_DEVICE_STATUS = 0x50;      // 查询设备状态
        public const byte ADDR_TARGET_POWER_QUERY = 0x03; // 查询目标功率
        public const byte ADDR_TARGET_POWER_SET = 0x04;   // 设置目标功率
        public const byte ADDR_FREQUENCY_QUERY = 0x3B;    // 查询触发频率
        public const byte ADDR_FREQUENCY_SET = 0x3C;      // 设置触发频率
        public const byte ADDR_DURATION_QUERY = 0x39;     // 查询目标脉宽
        public const byte ADDR_DURATION_SET = 0x3A;       // 设置目标脉宽
        public const byte ADDR_SOFT_ACTIVE_QUERY = 0x25;  // 软激活查询
        public const byte ADDR_SOFT_ACTIVE_SET = 0x26;    // 软激活设置

        /// <summary>
        /// 设备状态数据结构
        /// </summary>
        public class DeviceStatus
        {
            public int CurrentRead1 { get; set; }      // 电流读数1 (mA)
            public int CurrentRead2 { get; set; }      // 电流读数2 (mA)
            public int CurrentRead3 { get; set; }      // 电流读数3 (mA)
            public double LdTemperature1 { get; set; } // LD温度1 (℃)
            public double LdTemperature2 { get; set; } // LD温度2 (℃)
            public double LdTemperature3 { get; set; } // LD温度3 (℃)
        }

        /// <summary>
        /// 构建发送命令数据包
        /// </summary>
        /// <param name="addr">地址位</param>
        /// <param name="data">数据位（可为空）</param>
        /// <returns>完整的数据包字节数组</returns>
        public static byte[] BuildSendPacket(byte addr, byte[]? data = null)
        {
            List<byte> packet = new List<byte>();
            
            // 添加包头
            packet.Add(SEND_HEAD1);
            packet.Add(SEND_HEAD2);
            
            // 计算数据长度（DATA位数+2）
            byte len = (byte)((data?.Length ?? 0) + 2);
            packet.Add(len);
            
            // 添加地址位
            packet.Add(addr);
            
            // 添加数据位
            if (data != null && data.Length > 0)
            {
                packet.AddRange(data);
            }
            
            // 计算校验和
            byte sum = CalculateChecksum(packet.ToArray());
            packet.Add(sum);
            
            return packet.ToArray();
        }

        /// <summary>
        /// 解析接收到的数据包
        /// </summary>
        /// <param name="receivedData">接收到的字节数组</param>
        /// <returns>解析结果，包含是否成功、地址位、数据等信息</returns>
        public static (bool Success, byte Address, byte[] Data, string ErrorMessage) ParseReceivedPacket(byte[] receivedData)
        {
            try
            {
                if (receivedData == null || receivedData.Length < 5)
                {
                    return (false, 0, Array.Empty<byte>(), "数据包长度不足");
                }

                // 验证包头
                if (receivedData[0] != RECV_HEAD1 || receivedData[1] != RECV_HEAD2)
                {
                    return (false, 0, Array.Empty<byte>(), "包头验证失败");
                }

                // 获取数据长度
                byte len = receivedData[2];
                if (receivedData.Length != len + 3)
                {
                    return (false, 0, Array.Empty<byte>(), "数据包长度不匹配");
                }

                // 获取地址位
                byte addr = receivedData[3];

                // 提取数据位
                int dataLength = len - 2;
                byte[] data = new byte[dataLength];
                if (dataLength > 0)
                {
                    Array.Copy(receivedData, 4, data, 0, dataLength);
                }

                // 验证校验和
                byte expectedSum = receivedData[receivedData.Length - 1];
                byte[] packetWithoutSum = new byte[receivedData.Length - 1];
                Array.Copy(receivedData, 0, packetWithoutSum, 0, packetWithoutSum.Length);
                byte calculatedSum = CalculateChecksum(packetWithoutSum);

                if (expectedSum != calculatedSum)
                {
                    return (false, addr, data, $"校验和验证失败，期望:{expectedSum:X2}，计算:{calculatedSum:X2}");
                }

                return (true, addr, data, string.Empty);
            }
            catch (Exception ex)
            {
                return (false, 0, Array.Empty<byte>(), $"解析异常: {ex.Message}");
            }
        }

        /// <summary>
        /// 计算校验和
        /// </summary>
        /// <param name="data">要计算校验和的数据</param>
        /// <returns>校验和</returns>
        private static byte CalculateChecksum(byte[] data)
        {
            int sum = 0;
            foreach (byte b in data)
            {
                sum += b;
            }
            return (byte)(sum & 0xFF);
        }

        /// <summary>
        /// 构建查询设备状态命令
        /// </summary>
        /// <returns>命令字节数组</returns>
        public static byte[] BuildDeviceStatusQuery()
        {
            return BuildSendPacket(ADDR_DEVICE_STATUS);
        }

        /// <summary>
        /// 解析设备状态响应
        /// </summary>
        /// <param name="data">响应数据</param>
        /// <returns>设备状态对象</returns>
        public static DeviceStatus? ParseDeviceStatus(byte[] data)
        {
            if (data == null || data.Length < 40)
            {
                return null;
            }

            try
            {
                var status = new DeviceStatus
                {
                    CurrentRead1 = data[0] * 256 + data[1],
                    CurrentRead2 = data[4] * 256 + data[5],
                    CurrentRead3 = data[6] * 256 + data[7],
                    LdTemperature1 = (data[16] * 256 + data[17]) / 100.0,
                    LdTemperature2 = (data[20] * 256 + data[21]) / 100.0,
                    LdTemperature3 = (data[22] * 256 + data[23]) / 100.0
                };

                return status;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// 构建查询目标功率命令
        /// </summary>
        /// <returns>命令字节数组</returns>
        public static byte[] BuildTargetPowerQuery()
        {
            return BuildSendPacket(ADDR_TARGET_POWER_QUERY);
        }

        /// <summary>
        /// 构建设置目标功率命令
        /// </summary>
        /// <param name="powerMw">目标功率（毫瓦）</param>
        /// <returns>命令字节数组</returns>
        public static byte[] BuildTargetPowerSet(int powerMw)
        {
            byte[] data = new byte[2];
            data[0] = (byte)(powerMw / 256);
            data[1] = (byte)(powerMw % 256);
            return BuildSendPacket(ADDR_TARGET_POWER_SET, data);
        }

        /// <summary>
        /// 解析目标功率响应
        /// </summary>
        /// <param name="data">响应数据</param>
        /// <returns>目标功率（毫瓦）</returns>
        public static int ParseTargetPower(byte[] data)
        {
            if (data == null || data.Length < 2)
            {
                return 0;
            }
            return data[0] * 256 + data[1];
        }

        /// <summary>
        /// 构建查询触发频率命令
        /// </summary>
        /// <returns>命令字节数组</returns>
        public static byte[] BuildFrequencyQuery()
        {
            return BuildSendPacket(ADDR_FREQUENCY_QUERY);
        }

        /// <summary>
        /// 构建设置触发频率命令
        /// </summary>
        /// <param name="frequencyHz">触发频率（Hz，范围1-1000）</param>
        /// <returns>命令字节数组</returns>
        public static byte[] BuildFrequencySet(int frequencyHz)
        {
            // 限制频率范围
            frequencyHz = Math.Max(1, Math.Min(1000, frequencyHz));
            
            byte[] data = new byte[2];
            data[0] = (byte)(frequencyHz / 256);
            data[1] = (byte)(frequencyHz % 256);
            return BuildSendPacket(ADDR_FREQUENCY_SET, data);
        }

        /// <summary>
        /// 解析触发频率响应
        /// </summary>
        /// <param name="data">响应数据</param>
        /// <returns>触发频率（Hz）</returns>
        public static int ParseFrequency(byte[] data)
        {
            if (data == null || data.Length < 2)
            {
                return 0;
            }
            return data[0] * 256 + data[1];
        }

        /// <summary>
        /// 构建查询目标脉宽命令
        /// </summary>
        /// <returns>命令字节数组</returns>
        public static byte[] BuildDurationQuery()
        {
            return BuildSendPacket(ADDR_DURATION_QUERY);
        }

        /// <summary>
        /// 构建设置目标脉宽命令
        /// </summary>
        /// <param name="durationUs">目标脉宽（微秒）</param>
        /// <returns>命令字节数组</returns>
        public static byte[] BuildDurationSet(int durationUs)
        {
            // 脉宽值需要除以20
            int value = durationUs / 20;
            
            byte[] data = new byte[2];
            data[0] = (byte)(value / 256);
            data[1] = (byte)(value % 256);
            return BuildSendPacket(ADDR_DURATION_SET, data);
        }

        /// <summary>
        /// 解析目标脉宽响应
        /// </summary>
        /// <param name="data">响应数据</param>
        /// <returns>目标脉宽（微秒）</returns>
        public static int ParseDuration(byte[] data)
        {
            if (data == null || data.Length < 2)
            {
                return 0;
            }
            return (data[0] * 256 + data[1]) * 20;
        }

        /// <summary>
        /// 构建软激活查询命令
        /// </summary>
        /// <returns>命令字节数组</returns>
        public static byte[] BuildSoftActiveQuery()
        {
            return BuildSendPacket(ADDR_SOFT_ACTIVE_QUERY);
        }

        /// <summary>
        /// 构建软激活设置命令
        /// </summary>
        /// <param name="active">激活状态（true=激活，false=关断）</param>
        /// <returns>命令字节数组</returns>
        public static byte[] BuildSoftActiveSet(bool active)
        {
            byte[] data = new byte[1];
            data[0] = (byte)(active ? 1 : 0);
            return BuildSendPacket(ADDR_SOFT_ACTIVE_SET, data);
        }

        /// <summary>
        /// 解析软激活状态响应
        /// </summary>
        /// <param name="data">响应数据</param>
        /// <returns>激活状态（true=激活，false=关断）</returns>
        public static bool ParseSoftActive(byte[] data)
        {
            if (data == null || data.Length < 1)
            {
                return false;
            }
            return data[0] == 1;
        }
    }
}
