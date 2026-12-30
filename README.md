# Data Sync

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Sync/Assets/takt-sync.png" alt="Data Sync" width="96" />
</p>

<p align="center"><strong>Calculate takt · Balance the line · Stabilize production</strong></p>

Store SQL as written. Run it on a Hangfire schedule through SqlSugar.

Windows 10.0.17763 or later · WinUI 3 · Self-contained

> [!NOTE]
> Project **Takt.DataSync** · Version **0.1.0.0** · Developer **Takt365**.
> The database password must be DPAPI ciphertext. Do not store plaintext.
> SQL is saved and executed as written. The app does not rewrite the script.

[Highlights](#highlights) ·
[Install](#install) ·
[First run](#first-run) ·
[Daily use](#daily-use) ·
[Business rules](#business-rules) ·
[Configuration](#configuration) ·
[Project layout](#project-layout) ·
[Development](#development) ·
[Help](#help) ·
[Screenshots](#screenshots) ·
[License](#license)

---

## Highlights

### SQL stays as written
`.sql` files in the project `scripts` folder are copied to the run directory at build and publish. With `SeedData=true`, missing scripts are inserted into `Takt_Wpf_DataSync_Script` as original text. You can also paste or import `.sql` / `.txt`. A line that is only `GO` splits batches. `SELECT` / `WITH` uses the result row count; other statements use affected rows.

### A schedule you can leave running
Hangfire keeps one job: every day at 07:00, run all currently enabled scripts in `SortOrder` order. Worker count is 1. While the schedule is on, manual run locks.

### WPF stays on the edges
The window handles sign-in, script editing, schedule start/stop, logs, and settings. Execution goes through SqlSugar. Hangfire uses in-memory storage and does not create tables in the business database.

---

## Install

1. Run `Takt.DataSync-{version}-win-x86_64.exe` or `Takt.DataSync-{version}-win-arm64.exe`. You can also extract `artifacts\publish\{tfm}\win-x86`, `win-x64`, or `win-arm64` and run `Takt.Sync.exe`.
2. Confirm the install folder contains `appsettings.json` (connection string).

Setup first checks the installed OS, architecture, .NET Desktop Runtime 8.0 or later, and the Visual C++ redistributable. If they do not match, it reports the current version, the required version, and how to install or upgrade.

---

## First run

1. Start the app and sign in. The window shows the current domain user.
2. Open the main window. Left pane: Home, Settings, Scripts, Scheduling, Identity, Localization, Logs, and Help.

---

## Daily use

| Page | What it does |
|---|---|
| Home | Shortcuts to Scripts, Scheduling, and Logs. |
| Settings | Tabs: Configs and Passwords. Configs shows the current database. Passwords re-encrypts the database password for the current Windows user. |
| Scripts | Create, edit, import, delete, and run one script. SQL is kept as written. |
| Scheduling | Start or stop Hangfire, run all enabled scripts once, and read the execution log. |
| Help | Tabs: Docs, License, About, and System Info. |

While the schedule is on, Execute is unavailable. Stop the schedule first.

---

## Business rules

**Scripts**

- `ScriptName`, `SqlText`, `IsEnabled`, `SortOrder`, and `Remark` are stored on `Takt_Wpf_DataSync_Script`.
- Missing scripts from the run-directory `scripts` folder are inserted at seed time as original file text. `00-all.sql` is stored disabled so it does not run twice with scripts 01 through 12.
- Import copies the file text as-is.

**Execution**

- Hangfire runs all currently enabled scripts in `SortOrder` order every day at 07:00.
- Manual run on Scheduling executes every enabled script in `SortOrder` order.
- Manual run on Scripts executes the selected script, including a disabled one.
- One run at a time. A second request is refused until the current run finishes.

**Logs**

- Each run writes `Takt_Wpf_DataSync_RunLog`: script id, name, SQL snapshot, trigger (`schedule` or `manual`), start, finish, affected rows, elapsed time, success, and message.
- The message lists each `GO` batch: step text, row count, and any `PRINT` output.
- Logs also keep operation log and runtime log tabs.

**Tables**

- When `Database:InitDb=true`, create the Auth tables, including `Takt_Wpf_DataSync_Script` and `Takt_Wpf_DataSync_RunLog`.
- User SQL runs against the connected database as written. The app does not create or alter those business tables.

---

## Configuration

| File | Purpose |
|---|---|
| `appsettings.json` | Connection strings, `Database:DbType`, `Database:InitDb`, `Database:SeedData` |

For development, copy `appsettings.example.json` to `appsettings.json` and fill in the connection. Version and copyright come from `Directory.Build.props` in the repo root.

---

## Project layout

```
scripts/                 ← SQL files copied to output and publish as scripts\
src/
├── Takt.Models          ← anemic entities (SqlSugar attributes) + DTOs/constants & seeds/enums/paging & utilities; repository & port interfaces, RBAC, config options
├── Takt.Infrastructure  ← SqlSugar context & schema, generic repository TaktRepository<T> (with transactions), config, Serilog logging, DPAPI crypto & current user
├── Takt.Services        ← use cases & interfaces: Auth/Biz service interfaces & implementations, FluentValidation, Mapster; coordinates ITaktRepository<T> without owning a DB connection
└── Takt.Sync          ← startup project (WinUI 3): windows/pages/controls, ViewModels (MVVM), commands/binding/navigation, localization, Hangfire scheduling; business via Services, connection test/password re-encrypt/config read-write reach Infrastructure directly
    └── Docs
        ├── Images/{language}/              ← screenshots shared by README and the guide
        └── Guides/{language}/index.html    ← in-app guide
```

Dependency direction: `Takt.Sync → Takt.Services → Takt.Models` and `Takt.Sync → Takt.Infrastructure → Takt.Models` (UI references both Services and Infrastructure).

---

## Development

Development machine: Windows 10.0.17763 or later.  
Target install version: Windows 10.0.17763 or later.

| Script | Purpose |
|---|---|
| `build.bat` | Check SDK / MSVC, then build |
| `startup.bat` | Run for development |
| `publish.bat` | Self-contained publish: .NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | Publish first, then build `-win-x86_64` and `-win-arm64` installers. Supports .NET 8 or later. |
| `tools\Capture-Window.ps1` | Capture a window to PNG |
| `tools\Capture-DocsScreenshots.ps1` | Start the app, refresh screenshots under `src\Takt.Sync\Docs\Images\{language}`, and sync them to output `Docs\Images` |

```text
.\package.bat
→ artifacts\setup\Takt.DataSync-{version}-win-x86_64.exe
→ artifacts\setup\Takt.DataSync-{version}-win-arm64.exe
```

Close this app before packaging so DLLs are not locked.  
Icon: `src\Takt.Sync\Assets\takt-sync.ico` (must match `SetupIconFile` in `setup\Takt.DataSync.iss`).

---

## Help

Open Help on the left pane:

- **Docs**: in-app guide. Loads `Docs\Guides\{language}\index.html`.
- **License**: proprietary license and copyright.
- **About**: product name, version, and developer. Includes Terms of Service and License status.
- **System Info**: current database.

---

## Screenshots

The in-app guide loads `src/Takt.Sync/Docs/Guides/{language}/index.html` for the current language. Screenshots live only in `src/Takt.Sync/Docs/Images/{language}/` and are shared by the guide and this README. Other language folders show the same pages with a different UI language: `zh-CN`, `en-US`, `ja-JP`, `zh-HK`.

Refresh screenshots after the app can sign in:

```powershell
.\tools\Capture-DocsScreenshots.ps1 -App DataSync
```

---

## License

| Item | Content |
|---|---|
| Project | Takt.DataSync |
| Product | Data Sync |
| Developer | Takt365 |
| Version | 0.1.0.0 |
| License | Proprietary software. Copying, modification, distribution, or other use without authorization is not allowed. |
| Copyright | Copyright (c) 2025-2026 Takt Technology Co., Ltd. All rights reserved. |

Keep the line on the customer's takt.
