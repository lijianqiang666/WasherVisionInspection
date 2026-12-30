using System;
using System.IO;
using System.Text.Json;

namespace HaspDemo.UI
{
    /// <summary>
    /// 现场配置：PLC 地址、数据库连接字符串、检测图片保存目录。
    /// 运行时读取 exe 同目录下的 appsettings.json（由 appsettings.example.json 复制改名），
    /// 文件缺失或字段未填时使用下面的默认值，程序照常启动。
    /// </summary>
    public class AppSettings
    {
        public string PlcIp { get; set; } = "192.168.231.129";
        public ushort PlcRack { get; set; } = 0;
        public ushort PlcSlot { get; set; } = 1;

        public string SqlConnectionString { get; set; } =
            "Data Source=localhost;Initial Catalog=HalconProject;" +
            "Integrated Security=True;TrustServerCertificate=True;";

        public string ImageSaveFolder { get; set; } = @"E:\Images";

        public static AppSettings Load()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(path))
                return new AppSettings();

            try
            {
                string json = File.ReadAllText(path);
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<AppSettings>(json, options) ?? new AppSettings();
            }
            catch
            {
                // 配置文件写坏时不挡启动，退回默认值，现场再对照 example 修正
                return new AppSettings();
            }
        }
    }
}
