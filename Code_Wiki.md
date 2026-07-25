# Auto_Test 自动化测试系统 - Code Wiki

## 目录
1. [项目概述](#项目概述)
2. [技术架构](#技术架构)
3. [目录结构](#目录结构)
4. [核心模块](#核心模块)
5. [关键类与函数](#关键类与函数)
6. [运行方式](#运行方式)
7. [开发指南](#开发指南)

---

## 项目概述

### 项目简介
Auto_Test 是一个功能强大的自动化测试系统，主要用于工业产品的自动化测试流程。该系统支持多种测试模式，包括人工作业模式和自动通讯模式，具备完整的UI自动化、视觉检测、串口通讯、TCP通讯等功能。

### 主要功能
- ✅ **自动化测试流程编排** - 支持自定义测试步骤和流程控制
- ✅ **UI自动化测试** - 基于UIAutomation和自定义控件识别
- ✅ **视觉检测** - 集成Halcon图像处理库
- ✅ **多通道通讯** - 支持串口和TCP通讯
- ✅ **测试记录管理** - SQLite数据库存储测试结果
- ✅ **两种测试模式** - 人工作业模式和自动通讯模式

### 依赖项
- **.NET Framework 4.7.2** - 运行时框架
- **Costura.Fody** - 资源嵌入工具
- **MediatR** - CQRS模式实现
- **Microsoft.Extensions.DependencyInjection** - 依赖注入
- **Newtonsoft.Json** - JSON序列化
- **Serilog** - 日志框架
- **System.Data.SQLite** - SQLite数据库
- **HalconDotNet** - 图像处理库
- **DirectShowLib** - DirectShow支持
- **NAudio** - 音频处理

---

## 技术架构

### 整体架构图
```
┌─────────────────────────────────────────────────────────┐
│                        UI层                             │
│  ┌──────────┐  ┌──────────┐  ┌──────────────────────┐ │
│  │ 主窗口   │  │ 子窗口   │  │   各种配置/工具窗口   │ │
│  │ Form1    │  │NextForm  │  │  (节点编辑、日志等)  │ │
│  └────┬─────┘  └──────────┘  └──────────────────────┘ │
└───────┼────────────────────────────────────────────────┘
        │
        ▼
┌─────────────────────────────────────────────────────────┐
│                     业务逻辑层                           │
│  ┌───────────────────────────────────────────────────┐ │
│  │            TestOrchestrator(测试编排器)            │ │
│  │  - 管理测试流程                                    │ │
│  │  - 调度StepHandlers                                │ │
│  │  - 处理测试模式策略                                │ │
│  └───────────────────────┬───────────────────────────┘ │
│                          │                               │
│  ┌───────────────────────▼───────────────────────────┐ │
│  │              TestExecutor(测试执行器)              │ │
│  │  - 执行单个测试步骤                                │ │
│  │  - 调用DynamicFunctionInvoker                     │ │
│  └───────────────────────┬───────────────────────────┘ │
│                          │                               │
│  ┌───────────────────────▼───────────────────────────┐ │
│  │        StepHandlers(步骤处理器)                    │ │
│  │  - NormalStepHandler(普通步骤)                     │ │
│  │  - StepOverHandler(结束步骤)                       │ │
│  │  - JumpToStepHandler(跳转步骤)                     │ │
│  │  - JudgeTestResultHandler(结果判断)               │ │
│  │  - PressAndJudgeResultHandler(按压并判断)          │ │
│  └───────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────┘
        │
        ▼
┌─────────────────────────────────────────────────────────┐
│                       服务层                             │
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐  │
│  │Automation│ │Communica-│ │Config    │ │TestRecord│  │
│  │  Service │ │ tionService│ │Manager  │ │ Manager │  │
│  └──────────┘ └──────────┘ └──────────┘ └──────────┘  │
└─────────────────────────────────────────────────────────┘
        │
        ▼
┌─────────────────────────────────────────────────────────┐
│                       基础设施层                         │
│  ┌──────────┐ ┌──────────┐ ┌──────────┐ ┌──────────┐  │
│  │  Logger  │ │ Service  │ │ MediatR  │ │  Halcon  │  │
│  │ Wrapper  │ │ Factory  │ │  CQRS    │ │  Vision  │  │
│  └──────────┘ └──────────┘ └──────────┘ └──────────┘  │
└─────────────────────────────────────────────────────────┘
```

### 设计模式
1. **CQRS模式** - 使用MediatR实现命令查询职责分离
2. **策略模式** - 测试模式策略(Manual/Auto)
3. **工厂模式** - ServiceFactory管理服务实例
4. **依赖注入** - Microsoft.Extensions.DependencyInjection
5. **事件驱动** - 测试进度和完成事件通知

---

## 目录结构

### 完整目录树
```
Auto_Test/
├── Auto_Test/                          # 主项目
│   ├── Configuration/                  # 配置管理
│   │   ├── ApplicationSettings.cs      # 应用程序设置
│   │   └── ConfigurationManager.cs     # 配置管理器
│   ├── Exceptions/                     # 自定义异常
│   │   └── TestExceptions.cs
│   ├── Handlers/                       # 事件处理器
│   │   ├── Test/                       # 测试相关处理器
│   │   │   ├── StartTestHandler.cs
│   │   │   ├── StopTestHandler.cs
│   │   │   └── TestCompletedNotificationHandler.cs
│   │   ├── UI/                         # UI相关处理器
│   │   │   └── SnapUIHandler.cs
│   │   ├── CommunicationHelper.cs
│   │   └── WindowHelper.cs
│   ├── Models/                         # 数据模型
│   │   └── TestRecord.cs
│   ├── Notifications/                  # 通知
│   │   └── Test/
│   │       └── TestCompletedNotification.cs
│   ├── Properties/                     # 项目属性
│   ├── Requests/                       # 请求对象
│   │   ├── Test/
│   │   │   ├── StartTestRequest.cs
│   │   │   └── StopTestRequest.cs
│   │   └── UI/
│   │       └── SnapUIRequest.cs
│   ├── Services/                       # 核心服务
│   │   ├── StepHandlers/               # 步骤处理器
│   │   │   ├── IStepHandler.cs
│   │   │   ├── NormalStepHandler.cs
│   │   │   ├── StepOverHandler.cs
│   │   │   ├── JumpToStepHandler.cs
│   │   │   ├── JudgeTestResultHandler.cs
│   │   │   └── PressAndJudgeResultHandler.cs
│   │   ├── TestModes/                  # 测试模式策略
│   │   │   ├── ITestModeStrategy.cs
│   │   │   ├── BaseTestModeStrategy.cs
│   │   │   ├── ManualModeStrategy.cs
│   │   │   └── AutoModeStrategy.cs
│   │   ├── AutomationService.cs        # UI自动化服务
│   │   ├── DynamicFunctionInvoker.cs   # 动态函数调用
│   │   ├── IAutomationService.cs
│   │   ├── ICommunicationService.cs
│   │   ├── ILogger.cs
│   │   ├── ITestExecutor.cs
│   │   ├── ITestOrchestrator.cs
│   │   ├── SerialPortCommunicationService.cs  # 串口通讯服务
│   │   ├── ServiceCollectionExtensions.cs     # DI扩展
│   │   ├── ServiceFactory.cs           # 服务工厂
│   │   ├── TcpCommunicationService.cs  # TCP通讯服务
│   │   ├── TestExecutor.cs             # 测试执行器
│   │   ├── TestOrchestrator.cs         # 测试编排器
│   │   └── TestRecordManager.cs        # 测试记录管理器
│   ├── costura-win-x64/                # x64原生库
│   ├── costura-win-x86/                # x86原生库
│   ├── 窗口類/                          # Windows Forms窗口
│   │   ├── Form1.cs                    # 主窗口
│   │   ├── Form1.Designer.cs
│   │   ├── Form1.Camera.cs
│   │   ├── Form1.ChildWindow.cs
│   │   ├── Form1.Communication.cs
│   │   ├── Form1.GridView.cs
│   │   ├── Form1.Menu.cs
│   │   ├── Form1.Script.cs
│   │   ├── Form1.TestFlow.cs
│   │   ├── NextForm.cs                 # 次要窗口
│   │   ├── TestRecordForm.cs           # 测试记录窗口
│   │   ├── USB列表.cs
│   │   ├── jt截图类.cs
│   │   ├── qp氣泡信息.cs
│   │   ├── 復判次數選擇.cs
│   │   ├── 懸浮動作內容窗口.cs
│   │   ├── 按下按鈕類別.cs
│   │   ├── 攝像頭列表窗口.cs
│   │   ├── 新增節點對話框.cs
│   │   ├── 日誌清單.cs
│   │   ├── 更改拋值路徑.cs
│   │   ├── 服務器選擇.cs
│   │   ├── 測試項清單.cs
│   │   ├── 版本.cs
│   │   ├── 當前腳本顯示選擇.cs
│   │   ├── 節點編輯對話框.cs
│   │   ├── 節點編輯窗口.cs
│   │   ├── 繼電器類型.cs
│   │   ├── 通訊日誌.cs
│   │   └── 黑印窗口.cs
│   ├── 輔助類/                          # 辅助工具类
│   │   ├── AudioDevice.cs
│   │   └── 節點保存類.cs
│   ├── App.config                      # 应用配置
│   ├── Auto_Test.csproj                # 项目文件
│   ├── Program.cs                      # 程序入口
│   ├── FodyWeavers.xml                 # Fody配置
│   ├── Configuration/                  # 配置管理
│   │   ├── ApplicationSettings.cs
│   │   ├── ConfigurationManager.cs
│   │   └── 配置類.cs
│   ├── Exceptions/                     # 自定义异常
│   │   └── TestExceptions.cs
│   ├── 基礎設施/                       # 基础设施
│   │   ├── DeviceManager.cs
│   │   ├── Winapi.cs
│   │   ├── 日誌類.cs
│   │   ├── 監控文件夾文件.cs
│   │   └── 語言模塊.cs
│   ├── 輔助工具/                       # 辅助工具
│   │   ├── CommunicationHelper.cs
│   │   ├── WindowHelper.cs
│   │   ├── key_value文件讀取.cs
│   │   ├── ListBox排序.cs
│   │   ├── 擴展類.cs
│   │   ├── 放大鏡.cs
│   │   ├── 菜單類.cs
│   │   ├── 路徑類.cs
│   │   └── 錄製鼠標鍵盤.cs
│   ├── 輔助類/                         # 辅助类
│   │   ├── AudioDevice.cs
│   │   └── 節點保存類.cs
│   ├── 通訊/                           # 通讯
│   │   ├── ICommunicationService.cs
│   │   ├── SerialPortCommunicationService.cs
│   │   ├── TcpCommunicationService.cs
│   │   ├── 溝通協議.cs
│   │   └── 光箱協議.cs
│   ├── 自動化/                         # 自动化
│   │   ├── IAutomationService.cs
│   │   ├── AutomationService.cs
│   │   ├── UIZD自動化.cs
│   │   └── 錄製鼠標鍵盤.cs
│   ├── 視覺/                           # 视觉
│   │   └── 不依賴mat匹配.cs
│   ├── Theme/                          # 主题
│   │   ├── ThemeConfig.cs
│   │   └── ControlExtensions.cs
├── ReadJason/                          # JSON读取工具项目
├── TestAllServer/                      # 测试服务器项目
├── winformedge/                        # Edge浏览器集成项目
├── Auto_Test.sln                       # 解决方案文件
├── README_Architecture_Optimization.md # 架构优化文档
├── halcon.dll                          # Halcon库
└── halcondotnet.dll                    # Halcon .NET包装
```

---

## 核心模块

### 1. 测试编排层 (Test Orchestration)

#### TestOrchestrator (测试编排器)
**文件**: `Services/TestOrchestrator.cs`

**职责**:
- 协调整个测试流程的执行
- 管理测试步骤的调度
- 处理测试模式策略
- 发送测试进度和完成事件

**核心方法**:
```csharp
// 运行测试套件
async Task<TestSuiteResult> RunTestSuiteAsync(
    ImmutableList<SaveFile> testSteps,
    TestOrchestrationOptions options,
    CancellationToken cancellationToken = default)

// 执行测试循环
async Task ExecuteTestLoopAsync(...)

// 运行复位流程
async Task<string> RunResetLoopAsync(...)
```

**使用示例**:
```csharp
var options = new TestOrchestrationOptions
{
    IsManualMode = false,
    SerialNumber = "SN123456",
    UpdateUI = (index, name) => { /* 更新UI */ },
    UpdateResultLabel = (msg) => { /* 更新结果 */ }
};

var result = await _testOrchestrator.RunTestSuiteAsync(testSteps, options, cts.Token);
```

#### TestExecutor (测试执行器)
**文件**: `Services/TestExecutor.cs`

**职责**:
- 执行单个测试步骤
- 调用DynamicFunctionInvoker执行具体操作
- 返回测试步骤结果

**接口定义**:
```csharp
public interface ITestExecutor
{
    Task<TestStepResult> ExecuteStepAsync(SaveFile step, CancellationToken cancellationToken = default);
    Task<TestStepResult> ExecuteStepAsync(JobType jobType, SaveFile step, CancellationToken cancellationToken = default);
}
```

### 2. 步骤处理层 (Step Handlers)

**文件**: `Services/StepHandlers/`

| 处理器 | 职责 | 处理类型 |
|--------|------|----------|
| NormalStepHandler | 处理普通测试步骤 | 默认 |
| StepOverHandler | 处理"结束"步骤 | StepOver |
| JumpToStepHandler | 处理跳转步骤 | JumpToStep |
| JudgeTestResultHandler | 判断测试结果 | JudgeTestResult |
| PressAndJudgeResultHandler | 按压并判断结果 | PressAndJudgeResult |

**IStepHandler 接口**:
```csharp
public interface IStepHandler
{
    Task<StepHandlerResult> HandleAsync(
        SaveFile step,
        int stepIndex,
        ImmutableList<SaveFile> testSteps,
        TestOrchestrationOptions options,
        ITestModeStrategy modeStrategy,
        CancellationToken cancellationToken);
    
    bool ShouldHandle(JobType jobType);
}
```

### 3. 测试模式策略 (Test Mode Strategies)

**文件**: `Services/TestModes/`

#### ITestModeStrategy 接口
```csharp
public interface ITestModeStrategy
{
    bool ShouldRepeat { get; }
    // 策略特定方法
}
```

#### ManualModeStrategy (人工作业模式)
- 手动触发测试
- 支持失败后继续
- 适合调试和开发

#### AutoModeStrategy (自动通讯模式)
- 自动执行完整流程
- 与外部系统通讯
- 适合生产线

### 4. 通讯服务层 (Communication Services)

#### ICommunicationService 接口
**文件**: `Services/ICommunicationService.cs`

```csharp
public interface ICommunicationService : IDisposable
{
    event EventHandler<string> MessageReceived;
    event EventHandler<bool> ConnectionStateChanged;
    
    Task<bool> ConnectAsync(string address, int port);
    Task DisconnectAsync();
    Task SendAsync(string message);
    bool IsConnected { get; }
}
```

#### SerialPortCommunicationService (串口通讯)
**文件**: `Services/SerialPortCommunicationService.cs`

支持多串口通讯，用于设备控制、数据采集等。

#### TcpCommunicationService (TCP通讯)
**文件**: `Services/TcpCommunicationService.cs`

支持TCP客户端连接，用于与服务器或其他设备通讯。

### 5. 自动化服务 (Automation Service)

#### AutomationService
**文件**: `Services/AutomationService.cs`

提供UI自动化功能：
- 像素颜色获取
- 窗口矩形获取
- 坐标转换
- 窗口激活
- 鼠标定位

**核心方法**:
```csharp
// 获取屏幕像素颜色
Task<Color> GetPixelColorAsync(int x, int y, CancellationToken cancellationToken = default);

// 获取窗口像素颜色(相对坐标)
Task<Color> GetPixelColorAsync(IntPtr windowHandle, int relativeX, int relativeY, CancellationToken cancellationToken = default);

// 获取窗口矩形
Task<Rectangle> GetWindowRectAsync(IntPtr windowHandle, CancellationToken cancellationToken = default);

// 窗口激活
Task BringToFrontAsync(IntPtr windowHandle, CancellationToken cancellationToken = default);
```

### 6. 配置管理 (Configuration)

#### ConfigurationManager
**文件**: `Configuration/ConfigurationManager.cs`

管理应用程序配置的加载和保存：
- JSON格式配置
- 自动创建默认配置
- 配置文件位于 `Config/` 目录

**使用示例**:
```csharp
var configManager = ServiceFactory.GetConfigurationManager();
var settings = configManager.Load<MySettings>("settings.json");
configManager.Save(settings, "settings.json");
```

### 7. 测试记录管理 (Test Record Management)

#### TestRecordManager
**文件**: `Services/TestRecordManager.cs`

使用SQLite数据库存储测试记录：
- 记录测试开始/结束
- 存储测试步骤结果
- 查询历史记录

### 8. 服务工厂 (Service Factory)

#### ServiceFactory
**文件**: `Services/ServiceFactory.cs`

管理所有服务的单例实例：
- 初始化服务
- 提供服务访问
- 支持服务替换(用于重连)

**服务访问方法**:
```csharp
ServiceFactory.Initialize();
ServiceFactory.InitializeTestServices(functionInvoker);

var logger = ServiceFactory.GetLogger();
var mediator = ServiceFactory.GetMediator();
var testOrchestrator = ServiceFactory.GetTestOrchestrator();
var serialPortService = ServiceFactory.GetSerialPortService();
```

**服务替换方法**:
```csharp
// 重新创建串口服务(用于重连)
var newService = ServiceFactory.RecreateSerialPortService();

// 替换TCP服务
ServiceFactory.ReplaceTcpService(newService);
```

---

## 关键类与函数

### Program.cs - 程序入口
**文件**: `Auto_Test/Program.cs`

```csharp
[STAThread]
static void Main()
{
    // 1. 加载全局配置
    Program.GlobeSetting = ConfigManager.LoadConfig();
    
    // 2. 初始化服务工厂
    ServiceFactory.Initialize();
    
    // 3. 获取Mediator
    var mediator = ServiceFactory.GetMediator();
    
    // 4. 运行主窗口
    Application.Run(new Form1(mediator));
}
```

**关键点**:
- 使用Mutex确保单实例运行
- 全局异常处理
- 启动日志记录

### Form1.cs - 主窗口
**文件**: `窗口類/Form1.cs`

主窗口是应用程序的核心UI，包含：
- 测试步骤编辑(GridView)
- 摄像头预览(HalconWindow)
- 控制面板(菜单、按钮)
- 通讯设置
- 日志显示

**关键方法**:
```csharp
// 构造函数 - 初始化所有服务
public Form1(IMediator mediator)

// 开始测试
private async void 開始測試_Click(object sender, EventArgs e)

// 处理TCP消息队列
private async Task 處理Tcp消息队列Async(CancellationToken cancellationToken)
```

### DynamicFunctionInvoker - 动态函数调用
**文件**: `Services/DynamicFunctionInvoker.cs` (或根目录下)

使用反射动态调用测试函数：
- 自动发现标记了JobHandlerAttribute的方法
- 根据JobType调用对应方法
- 支持参数传递

### SaveFile - 测试步骤数据结构
表示单个测试步骤的完整信息：
- 步骤标题
- 步骤类型(JobType)
- 控件信息
- 步骤参数
- 复位标识

### JobType - 步骤类型枚举
定义了所有支持的测试步骤类型：
```csharp
public enum JobType
{
    ClickButton,           // 点击按钮
    InputText,             // 输入文本
    OpenCameraforScanning, // 打开摄像头扫码
    GetWeight,             // 获取重量
    VisualInspection,      // 视觉检测
    Delay,                 // 延时
    StepOver,              // 结束步骤
    JumpToStep,            // 跳转步骤
    JudgeTestResult,       // 判断结果
    PressAndJudgeResult,   // 按压并判断
    // ... 更多类型
}
```

### Winapi.cs - Windows API封装
封装常用的Windows API函数：
- 窗口查找/操作
- 热键注册
- 鼠标键盘模拟
- 进程操作

---

## 运行方式

### 环境要求
- Windows 7或更高版本
- .NET Framework 4.7.2或更高版本
- 管理员权限(推荐)
- 摄像头设备(如需要)
- 串口设备(如需要)

### 编译与运行

#### 1. 使用Visual Studio
```bash
# 打开解决方案
Auto_Test.sln

# 选择配置(Debug/Release)和平台(x86/x64/AnyCPU)

# 编译并运行
# 设置 Auto_Test 为启动项目
```

#### 2. 使用命令行(MSBuild)
```bash
# 还原NuGet包
nuget restore Auto_Test.sln

# 编译Debug版本(x86)
msbuild Auto_Test.sln /p:Configuration=Debug /p:Platform=x86

# 编译Release版本(x64)
msbuild Auto_Test.sln /p:Configuration=Release /p:Platform=x64

# 运行
cd Auto_Test/bin/x64/Release
Auto_Test.exe
```

### 配置说明

#### App.config
```xml
<configuration>
  <appSettings>
    <!-- 应用设置 -->
  </appSettings>
  <connectionStrings>
    <!-- 数据库连接(如需要) -->
  </connectionStrings>
</configuration>
```

#### 配置文件目录
程序运行时会在可执行文件目录下创建：
- `Config/` - 配置文件目录
- `Logs/` - 日志文件目录
- 其他数据目录(根据配置)

### 使用流程

#### 人工作业模式
1. 启动程序
2. 加载或编辑测试步骤
3. 点击"开始测试"或按F2
4. 程序按步骤执行
5. 查看测试结果

#### 自动通讯模式
1. 启动程序
2. 配置服务器连接(IP/端口)
3. 程序自动连接服务器
4. 等待服务器指令
5. 执行测试并返回结果

---

## 开发指南

### 添加新的测试步骤类型

#### 1. 扩展JobType枚举
```csharp
public enum JobType
{
    // ... 现有类型
    MyNewStepType  // 添加新类型
}
```

#### 2. 添加显示名称
在 `Extentions.GetJobTypeDisplayList()` 中添加对应显示名称。

#### 3. 实现处理函数
在 `ffl方法類` 中添加处理函数并标记：
```csharp
[JobHandler(JobType.MyNewStepType)]
public TestStepResult 我的新步骤(SaveFile step)
{
    // 实现逻辑
    return TestStepResult.Success();
}
```

#### 4. (可选)创建StepHandler
如果需要特殊处理逻辑，创建新的StepHandler：
```csharp
public class MyNewStepHandler : IStepHandler
{
    public async Task<StepHandlerResult> HandleAsync(...)
    {
        // 实现处理逻辑
    }
    
    public bool ShouldHandle(JobType jobType)
        => jobType == JobType.MyNewStepType;
}
```

### 添加新的通讯服务

#### 1. 实现ICommunicationService
```csharp
public class MyNewCommunicationService : ICommunicationService
{
    public event EventHandler<string> MessageReceived;
    public event EventHandler<bool> ConnectionStateChanged;
    
    public bool IsConnected { get; private set; }
    
    public async Task<bool> ConnectAsync(string address, int port)
    {
        // 实现连接逻辑
    }
    
    // ... 其他方法
}
```

#### 2. 注册到ServiceFactory
在 `ServiceFactory.Initialize()` 中添加：
```csharp
_myNewService = new MyNewCommunicationService(_logger);
```

### 使用MediatR发送请求

#### 1. 定义Request
```csharp
public class MyRequest : IRequest<MyResponse>
{
    public string Data { get; set; }
}
```

#### 2. 定义Handler
```csharp
public class MyRequestHandler : IRequestHandler<MyRequest, MyResponse>
{
    public async Task<MyResponse> Handle(MyRequest request, CancellationToken cancellationToken)
    {
        // 处理逻辑
        return new MyResponse();
    }
}
```

#### 3. 发送请求
```csharp
var response = await _mediator.Send(new MyRequest { Data = "hello" }, cancellationToken);
```

### 日志使用

```csharp
// 获取Logger
var logger = ServiceFactory.GetLogger();

// 记录日志
logger.Info("信息日志");
logger.Warning("警告日志");
logger.Error("错误日志", exception);
logger.Debug("调试日志");
```

### 异常处理

项目定义了自定义异常类型在 `Exceptions/TestExceptions.cs`：
```csharp
try
{
    // 操作
}
catch (TestStepFailedException ex)
{
    // 处理测试步骤失败
}
catch (CommunicationException ex)
{
    // 处理通讯异常
}
```

---

## 常见问题

### Q: 程序提示需要管理员权限？
A: 程序需要管理员权限进行UI自动化和设备操作，请右键"以管理员身份运行"。

### Q: 如何切换x86和x64版本？
A: 在Visual Studio中选择对应的平台配置，或使用MSBuild指定Platform参数。

### Q: Halcon相关错误？
A: 确保已正确安装Halcon运行时，或使用项目内置的costura嵌入库。

### Q: 串口无法连接？
A: 检查串口号是否正确，设备是否已连接，波特率等参数是否匹配。

---

## 架构优化建议

根据 [README_Architecture_Optimization.md](file:///e:/20251014/uia_auto_test-master/uia_auto_test/README_Architecture_Optimization.md) 的建议：

### 已完成的优化
- ✅ TestRecordManager改进
- ✅ TestStepResult修复
- ✅ TestOrchestrator架构改进
- ✅ ServiceFactory增强
- ✅ 依赖注入扩展

### 建议的进一步优化
1. **统一命名规范** - 使用英文命名
2. **文件重组** - 将根目录文件分类到子目录
3. **添加单元测试** - 为核心逻辑添加测试
4. **迁移到.NET 8+** - 获取更好的性能和功能
5. **使用Source Generators** - 减少反射开销

---

## 参考文档

- [Halcon文档](https://www.mvtec.com/products/halcon)
- [MediatR文档](https://github.com/jbogard/MediatR)
- [Microsoft.Extensions.DependencyInjection](https://docs.microsoft.com/en-us/dotnet/core/extensions/dependency-injection)
- [Windows Forms文档](https://docs.microsoft.com/en-us/dotnet/desktop/winforms/)

---

*文档版本: 1.0*  
*最后更新: 2024*
