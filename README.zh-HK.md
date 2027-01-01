# 數據同步

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Sync/Assets/takt-sync.png" alt="數據同步" width="96" />
</p>

<p align="center"><strong>算節拍 · 調平衡 · 穩產線</strong></p>

SQL 按原文存成腳本，由 SqlSugar 按 Hangfire 定時執行。

Windows 10.0.17763 或更高 · WinUI 3 · 自包含發佈

> [!NOTE]
> 工程 **Takt.DataSync** · 版本 **0.1.0.1** · 開發者 **Takt365**。
> 資料庫密碼必須是 DPAPI 密文，不要寫明文。
> SQL 按原文儲存並執行，程式不改寫腳本。

[要點](#要點) ·
[安裝](#安裝) ·
[首次執行](#首次執行) ·
[日常使用](#日常使用) ·
[業務規則](#業務規則) ·
[設定](#設定) ·
[工程結構](#工程結構) ·
[開發](#開發) ·
[幫助](#幫助) ·
[截圖](#截圖) ·
[許可](#許可)

---

## 要點

### SQL 保持原文
工程 `scripts` 目錄的 `.sql` 在編譯與發佈時複製到執行目錄。`SeedData=true` 時把缺失腳本按原文寫入 `Takt_Wpf_DataSync_Script`。也可以貼上或匯入 `.sql` / `.txt`。單獨一行的 `GO` 拆成多批。`SELECT` / `WITH` 取結果行數，其餘語句取受影響行數。

### 定時可以一直開著
只登記一條 Hangfire 任務：每天 7:00 按排序號依次執行目前全部啟用腳本。Worker 數為 1。定時開啟後，手工執行不可用。

### 介面只管邊上的事
視窗負責登入、腳本編輯、定時啟停、日誌和設定。執行走 SqlSugar。Hangfire 使用記憶體儲存，不在業務庫建表。

---

## 安裝

1. 執行 `Takt.DataSync-{version}-win-x86_64.exe` 或 `Takt.DataSync-{version}-win-arm64.exe`。也可以解壓 `artifacts\publish\{tfm}\win-x86`、`win-x64` 或 `win-arm64` 後執行 `Takt.Sync.exe`。
2. 確認安裝目錄有 `appsettings.json`（連線字串）。

安裝程式會先檢查作業系統、架構、.NET Desktop Runtime 8.0 或更高，以及 Visual C++ 執行庫。不符合時會寫出目前版本、所需版本和安裝或升級方法。

---

## 首次執行

1. 啟動並登入。視窗顯示目前網域使用者。
2. 進入主介面。左側：主頁、系統設定、腳本、定時任務、身分驗證、本地化、系統日誌、系統幫助。

---

## 日常使用

| 頁面 | 作用 |
|---|---|
| 主頁 | 進入腳本、定時任務和系統日誌。 |
| 系統設定 | 頁籤：系統參數、密碼管理。系統參數顯示目前資料庫。密碼管理用目前 Windows 使用者重新加密資料庫密碼。 |
| 腳本 | 新增、編輯、匯入、刪除，以及執行一條腳本。SQL 保持原文。 |
| 定時任務 | 啟停 Hangfire，手工執行全部啟用腳本，查看腳本日誌。 |
| 系統幫助 | 頁籤：文件、許可、關於、系統資訊。 |

定時開啟後，執行不可用。先停止定時。

---

## 業務規則

**腳本**

- `ScriptName`、`SqlText`、`IsEnabled`、`SortOrder`、`Remark` 存在 `Takt_Wpf_DataSync_Script`。
- 執行目錄 `scripts` 中缺失的腳本在種子階段按檔案原文插入。`00-all.sql` 寫入後預設停用，避免與 01 到 12 分腳本重複執行。
- 匯入按檔案原文寫入。

**執行**

- Hangfire 每天 7:00 按 `SortOrder` 依次執行目前全部啟用腳本。
- 定時任務頁的手工執行按 `SortOrder` 跑完全部啟用腳本。
- 腳本頁的手工執行跑目前選中腳本，停用腳本也可以跑。
- 同一時刻只允許一次執行。未結束前再次請求會被拒絕。

**日誌**

- 每次執行寫入 `Takt_Wpf_DataSync_ScriptLog`：腳本主鍵、名稱、SQL 快照、觸發方式（`schedule` 或 `manual`）、開始、結束、受影響行數、耗時、成敗、訊息。
- 訊息按 `GO` 分批寫出步驟說明、本批行數和腳本裡的 `PRINT`。
- 系統日誌包含登入日誌、操作日誌、腳本日誌和執行日誌頁籤。

**表**

- `Database:InitDb=true` 時建立 Auth 表，含 `Takt_Wpf_DataSync_Script` 與 `Takt_Wpf_DataSync_ScriptLog`。
- 使用者 SQL 按原文在目前連線的資料庫執行。程式不建立、不改這些業務表。

---

## 設定

| 檔案 | 用途 |
|---|---|
| `appsettings.json` | 連線字串、`Database:DbType`、`Database:InitDb`、`Database:SeedData` |

開發時把 `appsettings.example.json` 複製為 `appsettings.json` 並填寫連線。版本和版權來自倉庫根目錄的 `Directory.Build.props`。

---

## 工程結構

```
scripts/                 ← SQL 原文，編譯與發佈時複製到執行目錄 scripts\
src/
├── Takt.Models          ← 貧血實體（SqlSugar 特性）+ Dto/常數與種子/列舉/分頁與通用工具；倉儲與連接埠介面、RBAC、設定選項
├── Takt.Infrastructure  ← SqlSugar 內容與建表、通用倉儲 TaktRepository<T>（含事務）、設定、Serilog 記錄、DPAPI 加密與目前使用者
├── Takt.Services        ← 業務用例與介面：Auth/Biz 服務介面與實作、FluentValidation 驗證、Mapster 對應；注入 ITaktRepository<T> 協調倉儲，不持資料庫連線
└── Takt.Sync          ← 啟動專案（WinUI 3）：視窗/頁面/控制項、ViewModel(MVVM)、命令/繫結/導覽、本地化、Hangfire 排程；業務走 Services，連線測試/密碼重加密/設定讀寫直達 Infrastructure
    └── Docs
        ├── Images/{language}/              ← README 與幫助共用截圖
        └── Guides/{language}/index.html    ← 程式內幫助
```

依賴方向：`Takt.Sync → Takt.Services → Takt.Models`、`Takt.Sync → Takt.Infrastructure → Takt.Models`（UI 同時引用 Services 與 Infrastructure）。

---

## 開發

開發機：Windows 10.0.17763 或更高。  
目標安裝版本：Windows 10.0.17763 或更高。

| 腳本 | 用途 |
|---|---|
| `build.bat` | 檢查 SDK / MSVC 後編譯 |
| `startup.bat` | 開發執行 |
| `publish.bat` | 自包含發佈：.NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先發佈，再打 `-win-x86_64` 與 `-win-arm64` 安裝包。支援 .NET 8 或更高。 |
| `tools\Capture-Window.ps1` | 截取視窗為 PNG |
| `tools\Capture-DocsScreenshots.ps1` | 啟動程式，重新整理 `src\Takt.Sync\Docs\Images\{language}`，並同步到輸出目錄 `Docs\Images` |

```text
.\package.bat
→ artifacts\setup\Takt.DataSync-{version}-win-x86_64.exe
→ artifacts\setup\Takt.DataSync-{version}-win-arm64.exe
```

打包前先關閉本程式，避免 DLL 被佔用。  
圖示：`src\Takt.Sync\Assets\takt-sync.ico`（須與 `setup\Takt.DataSync.iss` 的 `SetupIconFile` 一致）。

---

## 幫助

打開左側系統幫助：

- **文件**：程式內幫助。載入 `Docs\Guides\{language}\index.html`。
- **許可**：專有許可與版權。
- **關於**：產品名、版本、開發者。含服務條款與許可狀態。
- **系統資訊**：目前資料庫。

---

## 截圖

程式內幫助按目前語言載入 `src/Takt.Sync/Docs/Guides/{language}/index.html`。截圖只放在 `src/Takt.Sync/Docs/Images/{language}/`，README 與幫助共用。其他語言目錄是同一組頁面、不同介面語言：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

程式能登入後重新整理截圖：

```powershell
.\tools\Capture-DocsScreenshots.ps1 -App DataSync
```

---

## 許可

| 項 | 內容 |
|---|---|
| 工程 | Takt.DataSync |
| 產品 | 數據同步 |
| 開發者 | Takt365 |
| 版本 | 0.1.0.1 |
| 許可 | 專有軟體。未經授權不得複製、修改、散佈或以其他方式使用。 |
| 版權 | Copyright (c) 2025-2026 節拍科技有限公司。保留所有權利。 |

讓產線跟上客戶的節拍。
