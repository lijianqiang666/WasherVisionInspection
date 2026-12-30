using System;
using System.Windows.Forms;
using HaspDemo.Application;
using HaspDemo.Core.Interfaces;
using HaspDemo.Devices;
using HaspDemo.Persistence;
using HaspDemo.Vision;
using Microsoft.Extensions.DependencyInjection;
using MvCameraControl;

namespace HaspDemo.UI
{
    internal static class Program
    {
        /// <summary>
        /// 组合根：所有具体实现的注册都集中在这里，
        /// 上层只依赖 Core 接口，换相机/PLC/算法/存储只需改这一处。
        /// </summary>
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();
            SDKSystem.Initialize(); // 海康 SDK 全局初始化

            try
            {
                var settings = AppSettings.Load();

                var services = new ServiceCollection();
                services.AddSingleton(settings);
                services.AddSingleton<ILogService, FileLogService>();
                services.AddSingleton<ICameraService, HikCamera>();
                services.AddSingleton<IPLCService, S7Plc>();

                // 同一个 Halcon 检测器实例同时承担算法与存图两个接口
                services.AddSingleton(sp => new HalconWasherInspector(settings.ImageSaveFolder));
                services.AddSingleton<IDetectAlgorithm>(
                    sp => sp.GetRequiredService<HalconWasherInspector>());
                services.AddSingleton<IInspectionImageSaver>(
                    sp => sp.GetRequiredService<HalconWasherInspector>());

                services.AddSingleton<IDetectRecordRepository>(
                    _ => new InspectRecordRepository(settings.SqlConnectionString));
                services.AddSingleton<DetectionService>();
                services.AddSingleton<MainForm>();

                using var provider = services.BuildServiceProvider();
                global::System.Windows.Forms.Application.Run(provider.GetRequiredService<MainForm>());
            }
            finally
            {
                SDKSystem.Finalize(); // 程序退出前释放海康 SDK
            }
        }
    }
}
