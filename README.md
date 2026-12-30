# 基于机器视觉的垫圈外观在线检测系统（WasherVisionInspection）

基于 **WinForms + 海康工业相机 + 西门子 S7-1500 + MVTec HALCON** 的垫圈外观在线检测上位机，
采用多层解耦架构，各层只通过 Core 接口通信，可独立替换相机 / PLC / 算法 / 存储实现。

![主界面](docs/images/main-ui.png)

## 功能特性

- PLC 触发闭环：S7-1500 置位触发 → 相机取最新帧 → HALCON 检测 → 结果与错误码回写 PLC → 检测记录入库 → 原图落盘
- HALCON 检测三项：形状模板匹配定位、Blob 内外径尺寸测量、动态阈值划痕检测
- 设备状态机：相机 / PLC 连接状态管理，PLC 断线自动重连，连接操作幂等
- 异常不阻塞流转：取图或算法异常时按错误码 99 判 NG 回写，继续等待下一个工件
- 深色工业风界面：设备状态灯、实时预览、OK/NG 结果区、检测明细表、运行日志同屏显示
- 现场参数外置：PLC 地址、数据库连接字符串、存图目录都在配置文件里，改现场不用改代码

## 项目结构

```
HaspDemo.Core         契约层：接口（ICameraService / IPLCService / IDetectAlgorithm /
                      IInspectionImageSaver / IDetectRecordRepository / ILogService）、
                      实体、设备状态枚举、PLC 地址常量
HaspDemo.Devices      设备层：HikCamera（海康 MVS SDK）、S7Plc（S7netplus，含自动重连）
HaspDemo.Vision       算法层：HalconWasherInspector（模板匹配 + 尺寸 + 划痕，兼存图）、
                      HalconImageHelper（Mono8 与 HObject 互转）
HaspDemo.Application  业务层：DetectionService（触发轮询 → 取图 → 检测 → 回写 → 入库 → 通知 UI）
HaspDemo.Persistence  存储层：InspectRecordRepository（SQL Server + Dapper）、FileLogService
HaspDemo.UI           界面层：MainForm、Program（组合根）、AppSettings（配置加载）
```

依赖方向全部指向 Core，具体实现只在 `HaspDemo.UI/Program.cs` 一处注册组装。
替换任一硬件厂商或算法库，只需新写实现类 + 改一行注册代码，业务层不动。

## 环境要求

> 本仓库不含任何 SDK 二进制文件与 HALCON 形状模型，编译运行前请自行准备：

1. **Windows + Visual Studio**（.NET 8，WinForms 只能在 Windows 上运行）
2. **海康 MVS 客户端**（含开发组件）：https://www.hikrobotics.com/cn/machinevision/service/download
   若 `MvCameraControl.Net` 引用报红，右键引用 → 浏览，指向 MVS 安装目录下的
   `Development\DotNet\win64\net40\MvCameraControl.Net.dll`
3. **MVTec HALCON**（需自行获取授权）
   若 `halcondotnet` 引用报红，右键引用 → 浏览，指向
   `<HALCON 安装目录>\bin\dotnet35\halcondotnet.dll`
   另外把 HDevelop 生成的形状模型 `washer_model.shm` 放到程序输出目录的 `Models\` 下
4. **SQL Server**（2016 及以上），建库建表见下节
5. **西门子 S7-1500**（真机或 PLCSIM 仿真），DB 块地址约定见下节

## 配置

把 `HaspDemo.UI/appsettings.example.json` 复制为同目录下的 `appsettings.json`，按现场修改：

```json
{
  "PlcIp": "192.168.231.129",
  "PlcRack": 0,
  "PlcSlot": 1,
  "SqlConnectionString": "Data Source=localhost;Initial Catalog=HalconProject;Integrated Security=True;TrustServerCertificate=True;",
  "ImageSaveFolder": "E:\\Images"
}
```

`appsettings.json` 已加入 `.gitignore`，本机连接字符串不会被提交。
配置文件缺失时程序使用内置默认值启动（PLC 地址同上、数据库指向 localhost）。

## 数据库建表

```sql
CREATE DATABASE HalconProject;
GO
USE HalconProject;
GO
CREATE TABLE InspectionRecords (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    CheckTime    DATETIME2     NOT NULL,
    ProductId    INT           NOT NULL,
    Result       NVARCHAR(10)  NOT NULL,  -- OK / NG
    Measurements NVARCHAR(500) NULL,
    DefectInfo   NVARCHAR(500) NULL,
    ImagePath    NVARCHAR(260) NULL
);
GO
```

## PLC 通信约定（S7-1500）

| 信号 | 地址 | 方向 | 说明 |
|---|---|---|---|
| 触发信号 | DB2.DBX0.0 | PLC → PC | 上升沿触发一次检测，处理完由 PC 复位 |
| 产品 ID | DB2.DBW2 | PLC → PC | 触发时读取，随记录入库 |
| 检测结果 | DB2.DBX4.0 | PC → PLC | 1 = OK，0 = NG |
| 错误码 | DB2.DBW6 | PC → PLC | 0 = 正常，1 = 模板匹配，2 = 尺寸测量，3 = 划痕检测，9 = 其他 NG，99 = 设备/算法异常 |

地址常量集中在 `HaspDemo.Core/Constants/PlcAddress.cs`，现场映射不同改这一处即可，
界面左下角也会同步显示当前地址约定。

## 运行步骤

1. 安装上述环境，按「配置」一节准备 `appsettings.json`，把 `washer_model.shm` 放到输出目录 `Models\`
2. 用 VS 打开 `HaspDemo.sln`，还原 NuGet 包，编译运行
3. 依次点击「连接相机」「连接 PLC」，状态灯变绿后点击「▶ 启动」
4. PLC 置位 `DB2.DBX0.0` 触发，观察日志：检测到触发 → 检测完成 → 已回写结果 → 记录已存入数据库

## 已知事项

- 形状模型 `washer_model.shm` 与尺寸阈值（外径 660–680 px、内径 380–400 px 等）与具体相机、
  镜头和工件绑定，换现场需在 HDevelop 中重新生成模型并标定阈值，参数在
  `HalconWasherInspector` 的属性区集中调整
