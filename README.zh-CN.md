# 数据同步

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Sync/Assets/takt-sync.png" alt="数据同步" width="96" />
</p>

<p align="center"><strong>算节拍 · 调平衡 · 稳产线</strong></p>

SQL 按原文存成脚本，由 SqlSugar 按 Hangfire 定时执行。

Windows 10.0.17763 或更高 · WinUI 3 · 自包含发布

> [!NOTE]
> 工程 **Takt.DataSync** · 版本 **0.1.0.1** · 开发者 **Takt365**。
> 数据库密码必须是 DPAPI 密文，不要写明文。
> SQL 按原文保存并执行，程序不改写脚本。

[要点](#要点) ·
[安装](#安装) ·
[首次运行](#首次运行) ·
[日常使用](#日常使用) ·
[业务规则](#业务规则) ·
[配置](#配置) ·
[工程结构](#工程结构) ·
[开发](#开发) ·
[帮助](#帮助) ·
[截图](#截图) ·
[许可](#许可)

---

## 要点

### SQL 保持原文
工程 `scripts` 目录的 `.sql` 在编译与发布时复制到运行目录。`SeedData=true` 时把缺失脚本按原文写入 `Takt_Wpf_DataSync_Script`。也可以粘贴或导入 `.sql` / `.txt`。单独一行的 `GO` 拆成多批。`SELECT` / `WITH` 取结果行数，其余语句取受影响行数。

### 定时可以一直开着
只登记一条 Hangfire 任务：每天 7:00 按排序号依次执行当前全部启用脚本。Worker 数为 1。定时开启后，手工执行不可用。

### 界面只管边上的事
窗口负责登录、脚本编辑、定时启停、日志和设置。执行走 SqlSugar。Hangfire 使用内存存储，不在业务库建表。

---

## 安装

1. 运行 `Takt.DataSync-{version}-win-x86_64.exe` 或 `Takt.DataSync-{version}-win-arm64.exe`。也可以解压 `artifacts\publish\{tfm}\win-x86`、`win-x64` 或 `win-arm64` 后运行 `Takt.Sync.exe`。
2. 确认安装目录有 `appsettings.json`（连接串）。

安装程序会先检查操作系统、架构、.NET Desktop Runtime 8.0 或更高，以及 Visual C++ 运行库。不符合时会写出当前版本、所需版本和安装或升级方法。

---

## 首次运行

1. 启动并登录。窗口显示当前域用户。
2. 进入主界面。左侧：主页、系统设置、脚本、定时任务、身份认证、本地化、系统日志、系统帮助。

---

## 日常使用

| 页面 | 作用 |
|---|---|
| 主页 | 进入脚本、定时任务和系统日志。 |
| 系统设置 | 页签：系统参数、密码管理。系统参数显示当前数据库。密码管理用当前 Windows 用户重新加密数据库密码。 |
| 脚本 | 新增、编辑、导入、删除，以及执行一条脚本。SQL 保持原文。 |
| 定时任务 | 启停 Hangfire，手工执行全部启用脚本，查看脚本日志。 |
| 系统帮助 | 页签：文档、许可、关于、系统信息。 |

定时开启后，执行不可用。先停止定时。

---

## 业务规则

**脚本**

- `ScriptName`、`SqlText`、`IsEnabled`、`SortOrder`、`Remark` 存在 `Takt_Wpf_DataSync_Script`。
- 运行目录 `scripts` 中缺失的脚本在种子阶段按文件原文插入。`00-all.sql` 写入后默认停用，避免与 01 到 12 分脚本重复执行。
- 导入按文件原文写入。

**执行**

- Hangfire 每天 7:00 按 `SortOrder` 依次执行当前全部启用脚本。
- 定时任务页的手工执行按 `SortOrder` 跑完全部启用脚本。
- 脚本页的手工执行跑当前选中脚本，停用脚本也可以跑。
- 同一时刻只允许一次执行。未结束前再次请求会被拒绝。

**日志**

- 每次执行写入 `Takt_Wpf_DataSync_ScriptLog`：脚本主键、名称、SQL 快照、触发方式（`schedule` 或 `manual`）、开始、结束、受影响行数、耗时、成败、消息。
- 消息按 `GO` 分批写出步骤说明、本批行数和脚本里的 `PRINT`。
- 系统日志包含登录日志、操作日志、脚本日志和执行日志页签。

**表**

- `Database:InitDb=true` 时创建 Auth 表，含 `Takt_Wpf_DataSync_Script` 与 `Takt_Wpf_DataSync_ScriptLog`。
- 用户 SQL 按原文在当前连接的数据库执行。程序不创建、不改这些业务表。

---

## 配置

| 文件 | 用途 |
|---|---|
| `appsettings.json` | 连接串、`Database:DbType`、`Database:InitDb`、`Database:SeedData` |

开发时把 `appsettings.example.json` 复制为 `appsettings.json` 并填写连接。版本和版权来自仓库根目录的 `Directory.Build.props`。

---

## 工程结构

```
scripts/                 ← SQL 原文，编译与发布时复制到运行目录 scripts\
src/
├── Takt.Models          ← 贫血实体（SqlSugar 特性）+ Dto/常量与种子/枚举/分页与通用工具；仓储与端口接口、RBAC、配置选项
├── Takt.Infrastructure  ← SqlSugar 上下文与建表、通用仓储 TaktRepository<T>（含事务）、配置、Serilog 日志、DPAPI 加密与当前用户
├── Takt.Services        ← 业务用例与接口：Auth/Biz 服务接口与实现、FluentValidation 校验、Mapster 映射；注入 ITaktRepository<T> 协调仓储，不持数据库连接
└── Takt.Sync          ← 启动项目（WinUI 3）：窗口/页面/控件、ViewModel(MVVM)、命令/绑定/导航、本地化、Hangfire 调度；业务走 Services，连接测试/密码重加密/配置读写直达 Infrastructure
    └── Docs
        ├── Images/{language}/              ← README 与帮助共用截图
        └── Guides/{language}/index.html    ← 程序内帮助
```

依赖方向：`Takt.Sync → Takt.Services → Takt.Models`、`Takt.Sync → Takt.Infrastructure → Takt.Models`（UI 同时引用 Services 与 Infrastructure）。

---

## 开发

开发机：Windows 10.0.17763 或更高。  
目标安装版本：Windows 10.0.17763 或更高。

| 脚本 | 用途 |
|---|---|
| `build.bat` | 检查 SDK / MSVC 后编译 |
| `startup.bat` | 开发运行 |
| `publish.bat` | 自包含发布：.NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先发布，再打 `-win-x86_64` 与 `-win-arm64` 安装包。支持 .NET 8 或更高。 |
| `tools\Capture-Window.ps1` | 截取窗口为 PNG |
| `tools\Capture-DocsScreenshots.ps1` | 启动程序，刷新 `src\Takt.Sync\Docs\Images\{language}`，并同步到输出目录 `Docs\Images` |

```text
.\package.bat
→ artifacts\setup\Takt.DataSync-{version}-win-x86_64.exe
→ artifacts\setup\Takt.DataSync-{version}-win-arm64.exe
```

打包前先关闭本程序，避免 DLL 被占用。  
图标：`src\Takt.Sync\Assets\takt-sync.ico`（须与 `setup\Takt.DataSync.iss` 的 `SetupIconFile` 一致）。

---

## 帮助

打开左侧系统帮助：

- **文档**：程序内帮助。加载 `Docs\Guides\{language}\index.html`。
- **许可**：专有许可与版权。
- **关于**：产品名、版本、开发者。含服务条款与许可状态。
- **系统信息**：当前数据库。

---

## 截图

程序内帮助按当前语言加载 `src/Takt.Sync/Docs/Guides/{language}/index.html`。截图只放在 `src/Takt.Sync/Docs/Images/{language}/`，README 与帮助共用。其他语言目录是同一组页面、不同界面语言：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

程序能登录后刷新截图：

```powershell
.\tools\Capture-DocsScreenshots.ps1 -App DataSync
```

---

## 许可

| 项 | 内容 |
|---|---|
| 工程 | Takt.DataSync |
| 产品 | 数据同步 |
| 开发者 | Takt365 |
| 版本 | 0.1.0.1 |
| 许可 | 专有软件。未经授权不得复制、修改、分发或以其他方式使用。 |
| 版权 | Copyright (c) 2025-2026 节拍科技有限公司。保留所有权利。 |

让产线跟上客户的节拍。
