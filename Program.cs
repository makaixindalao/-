using System.Runtime.InteropServices;

namespace 迈瑞连续光源
{
    internal static class Program
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool AllocConsole();

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // 检查是否有测试参数
            if (args.Length > 0 && args[0] == "--test")
            {
                // 分配控制台窗口
                AllocConsole();

                // 运行协议测试
                ProtocolTest.RunAllTests();
                Console.WriteLine("\n按任意键退出...");
                Console.ReadKey();
                return;
            }

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}