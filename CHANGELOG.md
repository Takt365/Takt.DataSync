## [0.1.0.1] - 2027-01-01

### Bug Fixes
- 恢复 GitHub Actions 的 permissions 键，使快照与 changelog 工作流可运行 — 2026-12-31



### Features
- 递增版本号至 0.1.0.1，回填 Directory.Build.props 与文档 — 2027-01-01

本次提交覆盖当前工程全部应入库改动。

- Directory.Build.props 的 Version、AssemblyVersion、FileVersion、InformationalVersion 递增为 0.1.0.1。
- README 四语、安装脚本 MyAppVersion、手册四语版本号与 app.manifest 同步回填 0.1.0.1。
- 远程同步规则要求每次有提交后递增版本、回填相关文件、推送 v* 标签更新 GitHub Release。

- 拆分登录与脚本日志，更新清洗同步脚本，表格显示原始值，操作列按按钮40宽 — 2026-12-31

- 完成 DataSync 应用工程（WinUI 壳、同步服务、多语言、打包与 Actions） — 2026-12-30



### Other
- Initial commit — 2026-12-29


