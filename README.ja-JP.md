# データ同期

[English](README.md) · [简体中文](README.zh-CN.md) · [繁體中文](README.zh-HK.md) · [日本語](README.ja-JP.md)

<p align="center">
  <img src="src/Takt.Sync/Assets/takt-sync.png" alt="データ同期" width="96" />
</p>

<p align="center"><strong>タクト · バランス · 安定稼働</strong></p>

SQL は原文のままスクリプトとして保存し、Hangfire の予定で SqlSugar が実行します。

Windows 10.0.17763 以降 · WinUI 3 · 自己完結発行

> [!NOTE]
> プロジェクト **Takt.DataSync** · バージョン **0.1.0.1** · 開発者 **Takt365**。
> データベースのパスワードは DPAPI 暗号文にしてください。平文は置かないでください。
> SQL は原文のまま保存して実行します。アプリはスクリプトを書き換えません。

[要点](#要点) ·
[インストール](#インストール) ·
[初回起動](#初回起動) ·
[日常の使い方](#日常の使い方) ·
[業務規則](#業務規則) ·
[設定](#設定) ·
[プロジェクト構成](#プロジェクト構成) ·
[開発](#開発) ·
[ヘルプ](#ヘルプ) ·
[画面](#画面) ·
[ライセンス](#ライセンス)

---

## 要点

### SQL は原文のまま
プロジェクトの `scripts` にある `.sql` はビルドと公開時に実行ディレクトリへコピーします。`SeedData=true` のとき、不足しているスクリプトを原文のまま `Takt_Wpf_DataSync_Script` へ書き込みます。貼り付けや `.sql` / `.txt` の取り込みもできます。`GO` だけの行でバッチを分けます。`SELECT` / `WITH` は結果行数、それ以外は影響行数を取ります。

### 予定を入れたまま置ける
Hangfire ジョブは 1 件だけ登録します。毎日 7:00 に、現在有効なスクリプトを SortOrder 順で実行します。Worker 数は 1 です。予定が動いている間は手動実行できません。

### 画面は周辺だけを扱う
ウィンドウはサインイン、スクリプト編集、予定の開始と停止、ログ、設定を担当します。実行は SqlSugar です。Hangfire はメモリ保存を使い、業務データベースにテーブルを作りません。

---

## インストール

1. `Takt.DataSync-{version}-win-x86_64.exe` または `Takt.DataSync-{version}-win-arm64.exe` を実行します。`artifacts\publish\{tfm}\win-x86`、`win-x64`、`win-arm64` を展開して `Takt.Sync.exe` を実行することもできます。
2. インストール先に `appsettings.json`（接続文字列）があることを確認します。

セットアップは先に OS、アーキテクチャ、.NET Desktop Runtime 8.0 以降、Visual C++ 再頒布可能パッケージを確認します。合わない場合は、現在のバージョン、必要なバージョン、インストールまたは更新の方法を表示します。

---

## 初回起動

1. 起動してサインインします。ウィンドウに現在のドメインユーザーが表示されます。
2. メインウィンドウが開きます。左ペイン：ホーム、設定、スクリプト、スケジュール、認証、ローカライズ、ログ、ヘルプ。

---

## 日常の使い方

| ページ | 内容 |
|---|---|
| ホーム | スクリプト、スケジュール、ログへの入口。 |
| 設定 | タブ：構成、パスワード。構成は現在のデータベースを表示します。パスワードは現在の Windows ユーザーでデータベースパスワードを再暗号化します。 |
| スクリプト | 作成、編集、取り込み、削除、1 件の実行。SQL は原文のままです。 |
| スケジュール | Hangfire の開始と停止、有効なスクリプトの一括手動実行、スクリプトログの確認。 |
| ヘルプ | タブ：ドキュメント、ライセンス、情報、システム情報。 |

予定が動いている間は実行できません。先に予定を止めてください。

---

## 業務規則

**スクリプト**

- `ScriptName`、`SqlText`、`IsEnabled`、`SortOrder`、`Remark` は `Takt_Wpf_DataSync_Script` に保存します。
- 実行ディレクトリ `scripts` の不足スクリプトは、シード時にファイル原文のまま挿入します。`00-all.sql` は 01 から 12 の分割スクリプトと二重実行しないよう、書き込み後は既定で停止します。
- 取り込みはファイルの原文をそのまま書き込みます。

**実行**

- Hangfire は毎日 7:00 に、現在有効なスクリプトを SortOrder 順で実行します。
- スケジュール画面の手動実行は、有効なスクリプトを `SortOrder` 順にすべて実行します。
- スクリプト画面の手動実行は選択中のスクリプトを実行します。無効なスクリプトも実行できます。
- 同時に実行できるのは 1 件です。終わるまで次の要求は拒否します。

**ログ**

- 実行のたびに `Takt_Wpf_DataSync_ScriptLog` へ書き込みます。スクリプト ID、名前、SQL の控え、起動方法（`schedule` または `manual`）、開始、終了、影響行数、所要時間、成否、メッセージ。
- メッセージは `GO` ごとに、手順、行数、スクリプトの `PRINT` を出します。
- システムログにはログインログ、操作ログ、スクリプトログ、実行ログのタブがあります。

**テーブル**

- `Database:InitDb=true` のとき Auth テーブルを作ります。`Takt_Wpf_DataSync_Script` と `Takt_Wpf_DataSync_ScriptLog` を含みます。
- ユーザー SQL は接続中のデータベースで原文のまま実行します。アプリはそれらの業務テーブルを作成も変更もしません。

---

## 設定

| ファイル | 用途 |
|---|---|
| `appsettings.json` | 接続文字列、`Database:DbType`、`Database:InitDb`、`Database:SeedData` |

開発では `appsettings.example.json` を `appsettings.json` にコピーして接続を記入します。バージョンと著作権はリポジトリ直下の `Directory.Build.props` から取ります。

---

## プロジェクト構成

```
scripts/                 ← SQL 原文。ビルドと公開時に実行ディレクトリの scripts\ へコピー
src/
├── Takt.Models          ← 貧血エンティティ（SqlSugar 属性）+ Dto/定数とシード/列挙/ページングと共通ユーティリティ；リポジトリとポートインターフェース、RBAC、設定オプション
├── Takt.Infrastructure  ← SqlSugar コンテキストとテーブル作成、汎用リポジトリ TaktRepository<T>（トランザクション含む）、設定、Serilog ログ、DPAPI 暗号化と現在ユーザー
├── Takt.Services        ← 業務ユースケースとインターフェース：Auth/Biz サービスインターフェースと実装、FluentValidation、Mapster；ITaktRepository<T> を注入してリポジトリを調整（DB 接続は持たない）
└── Takt.Sync          ← 起動プロジェクト（WinUI 3）：ウィンドウ/ページ/コントロール、ViewModel(MVVM)、コマンド/バインディング/ナビゲーション、ローカライズ、Hangfire スケジュール；業務は Services 経由、接続テスト/パスワード再暗号化/設定読書きは Infrastructure を直接使用
    └── Docs
        ├── Images/{language}/              ← README とヘルプで共有する画面
        └── Guides/{language}/index.html    ← アプリ内ヘルプ
```

依存方向：`Takt.Sync → Takt.Services → Takt.Models`、`Takt.Sync → Takt.Infrastructure → Takt.Models`（UI は Services と Infrastructure の両方を参照）。

---

## 開発

開発機：Windows 10.0.17763 以降。  
対象インストール：Windows 10.0.17763 以降。

| スクリプト | 用途 |
|---|---|
| `build.bat` | SDK / MSVC を確認してビルド |
| `startup.bat` | 開発実行 |
| `publish.bat` | 自己完結発行：.NET 8/9/10 × win-x86 / win-x64 / win-arm64 → `artifacts\publish\{tfm}\{rid}` |
| `package.bat` | 先に発行し、`-win-x86_64` と `-win-arm64` のインストーラーを作ります。.NET 8 以降に対応。 |
| `tools\Capture-Window.ps1` | ウィンドウを PNG に保存 |
| `tools\Capture-DocsScreenshots.ps1` | アプリを起動し、`src\Takt.Sync\Docs\Images\{language}` の画面を更新して、出力の `Docs\Images` へ同期 |

```text
.\package.bat
→ artifacts\setup\Takt.DataSync-{version}-win-x86_64.exe
→ artifacts\setup\Takt.DataSync-{version}-win-arm64.exe
```

パッケージの前にこのアプリを閉じて、DLL がロックされないようにしてください。  
アイコン：`src\Takt.Sync\Assets\takt-sync.ico`（`setup\Takt.DataSync.iss` の `SetupIconFile` と一致させる）。

---

## ヘルプ

左ペインのヘルプを開きます。

- **ドキュメント**：アプリ内ヘルプ。`Docs\Guides\{language}\index.html` を読み込みます。
- **ライセンス**：専用ライセンスと著作権。
- **情報**：製品名、バージョン、開発者。利用規約とライセンス状態を含みます。
- **システム情報**：現在のデータベース。

---

## 画面

アプリ内ヘルプは現在の言語で `src/Takt.Sync/Docs/Guides/{language}/index.html` を読み込みます。画面は `src/Takt.Sync/Docs/Images/{language}/` にだけ置き、README とヘルプで共有します。他の言語フォルダーは同じページで UI 言語だけが違います：`zh-CN`、`en-US`、`ja-JP`、`zh-HK`。

サインインできる状態になったら画面を更新します。

```powershell
.\tools\Capture-DocsScreenshots.ps1 -App DataSync
```

---

## ライセンス

| 項目 | 内容 |
|---|---|
| プロジェクト | Takt.DataSync |
| 製品 | データ同期 |
| 開発者 | Takt365 |
| バージョン | 0.1.0.1 |
| ライセンス | 専用ソフトウェア。許可なく複製、改変、配布、その他の利用はできません。 |
| 著作権 | Copyright (c) 2025-2026 Takt Technology Co., Ltd. All rights reserved. |

ラインを顧客のタクトに合わせる。
