// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Models.Constants
// 文件名称：TaktPermCodes.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：DataSync 权限编码与菜单编码。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Constants;

/// <summary>
/// DataSync 权限编码。
/// </summary>
/// <remarks>
/// 权限标识全部小写，最少四段。
/// 目录：dir:datasync:{业务}:list。
/// 菜单：menu:datasync:{业务}:list。
/// 按钮：btn:datasync:{业务}:{动作}。
/// 菜单编码：目录 DIR_，菜单 MENU_，按钮 BTN_。
/// </remarks>
public static class TaktPermCodes
{
    /// <summary>
    /// 种子超级用户用户名。
    /// </summary>
    public const string UserAdmin = "admin";

    /// <summary>
    /// 种子普通用户名 100313。
    /// </summary>
    public const string UserEndUser100313 = "100313";

    /// <summary>
    /// 种子普通用户名 100315。
    /// </summary>
    public const string UserEndUser100315 = "100315";

    /// <summary>
    /// 种子终端用户。
    /// </summary>
    /// <remarks>
    /// 角色编码为 enduser，显示名称为终端用户。
    /// </remarks>
    public static readonly string[] EndUsers = [UserEndUser100313, UserEndUser100315];

    /// <summary>
    /// 种子来宾用户名。
    /// </summary>
    /// <remarks>
    /// 角色编码为 guest，显示名称为来宾用户。
    /// </remarks>
    public const string UserGuest = "guest";

    /// <summary>
    /// 顶级菜单父 Id。
    /// </summary>
    /// <remarks>
    /// 顶级菜单如主页、系统设置的 ParentId 统一为 1。
    /// </remarks>
    public const long RootParentId = 1;

    /// <summary>
    /// 业务领域。
    /// </summary>
    public const string Domain = "datasync";

    /// <summary>
    /// 身份认证按钮权限前缀。
    /// </summary>
    /// <remarks>
    /// 值为 btn:datasync:perm:。
    /// </remarks>
    public const string BtnPermPrefix = "btn:datasync:perm:";

    /// <summary>
    /// 身份认证菜单编码。
    /// </summary>
    public const string MenuCodeIdentity = "DIR_DATASYNC_IDENTITY";

    /// <summary>
    /// 系统帮助菜单编码。
    /// </summary>
    public const string MenuCodeHelp = "DIR_DATASYNC_HELP";

    /// <summary>
    /// 主页菜单编码。
    /// </summary>
    public const string MenuCodeHome = "MENU_DATASYNC_HOME";

    /// <summary>
    /// 主页。
    /// </summary>
    /// <remarks>
    /// 值为 menu:datasync:home:list。
    /// </remarks>
    public const string MenuHome = "menu:datasync:home:list";

    /// <summary>
    /// 系统设置。
    /// </summary>
    /// <remarks>
    /// 值为 dir:datasync:settings:list。
    /// 页面内系统参数、密码管理使用对应菜单权限。
    /// </remarks>
    public const string MenuSettings = "dir:datasync:settings:list";

    /// <summary>
    /// 系统参数。
    /// </summary>
    /// <remarks>
    /// 值为 menu:datasync:params:list。
    /// </remarks>
    public const string MenuParams = "menu:datasync:params:list";

    /// <summary>
    /// 密码管理。
    /// </summary>
    /// <remarks>
    /// 值为 menu:datasync:passwords:list。
    /// </remarks>
    public const string MenuPasswords = "menu:datasync:passwords:list";

    /// <summary>
    /// 测试数据库连接。
    /// </summary>
    /// <remarks>
    /// 值为 btn:datasync:system:test。挂在系统参数菜单下。
    /// </remarks>
    public const string ActionSystemTest = "btn:datasync:system:test";

    /// <summary>
    /// 系统信息。
    /// </summary>
    /// <remarks>
    /// 值为 menu:datasync:system:list。
    /// 帮助选择器栏末尾的系统信息。
    /// </remarks>
    public const string MenuSystem = "menu:datasync:system:list";

    /// <summary>
    /// 系统日志。
    /// </summary>
    public const string MenuLog = "dir:datasync:log:list";

    /// <summary>
    /// 登录日志菜单。
    /// </summary>
    /// <remarks>
    /// 权限码：menu:datasync:loglogin:list。
    /// </remarks>
    public const string MenuLogLogin = "menu:datasync:loglogin:list";

    /// <summary>
    /// 操作日志。
    /// </summary>
    public const string MenuLogOper = "menu:datasync:logoper:list";

    /// <summary>
    /// 脚本日志。
    /// </summary>
    public const string MenuLogScript = "menu:datasync:logscript:list";

    /// <summary>
    /// 执行日志。
    /// </summary>
    public const string MenuLogRun = "menu:datasync:logrun:list";

    /// <summary>
    /// 脚本。
    /// </summary>
    public const string MenuScript = "menu:datasync:script:list";

    /// <summary>
    /// 定时任务。
    /// </summary>
    public const string MenuSchedule = "menu:datasync:schedule:list";

    /// <summary>
    /// 身份认证。
    /// </summary>
    public const string MenuPerm = "dir:datasync:perm:list";

    /// <summary>
    /// 系统用户。
    /// </summary>
    public const string MenuUser = "menu:datasync:user:list";

    /// <summary>
    /// 系统菜单。
    /// </summary>
    public const string MenuCatalog = "menu:datasync:menu:list";

    /// <summary>
    /// 系统角色。
    /// </summary>
    public const string MenuRole = "menu:datasync:role:list";

    /// <summary>
    /// 用户角色。
    /// </summary>
    public const string MenuUserRole = "menu:datasync:userrole:list";

    /// <summary>
    /// 角色菜单。
    /// </summary>
    public const string MenuRoleMenu = "menu:datasync:rolemenu:list";

    /// <summary>
    /// 本地化菜单编码。
    /// </summary>
    public const string MenuCodeLocale = "DIR_DATASYNC_LOCALE";

    /// <summary>
    /// 本地化。
    /// </summary>
    /// <remarks>
    /// 值为 dir:datasync:locale:list。
    /// 页面内本地化语言、本地化翻译使用对应菜单权限。
    /// </remarks>
    public const string MenuLocale = "dir:datasync:locale:list";

    /// <summary>
    /// 本地化语言。
    /// </summary>
    public const string MenuCulture = "menu:datasync:culture:list";

    /// <summary>
    /// 本地化翻译。
    /// </summary>
    public const string MenuTranslation = "menu:datasync:translation:list";

    /// <summary>
    /// 系统帮助。
    /// </summary>
    public const string MenuHelp = "dir:datasync:help:list";

    /// <summary>
    /// 文档。
    /// </summary>
    public const string MenuHelpDoc = "menu:datasync:helpdoc:list";

    /// <summary>
    /// 查看许可。
    /// </summary>
    public const string MenuHelpLicense = "menu:datasync:helplicense:list";

    /// <summary>
    /// 关于数据同步。
    /// </summary>
    public const string MenuHelpAbout = "menu:datasync:helpabout:list";

    /// <summary>
    /// 更新数据库密码。
    /// </summary>
    /// <remarks>
    /// 值为 btn:datasync:passwords:database。挂在密码管理菜单下。
    /// </remarks>
    public const string ActionPasswordsDatabase = "btn:datasync:passwords:database";

    /// <summary>
    /// 启动或停止定时。
    /// </summary>
    public const string ActionScheduleToggle = "btn:datasync:schedule:toggle";

    /// <summary>
    /// 手工执行。
    /// </summary>
    public const string ActionScheduleRun = "btn:datasync:schedule:run";

    /// <summary>
    /// 新增脚本。
    /// </summary>
    public const string ActionScriptCreate = "btn:datasync:script:create";

    /// <summary>
    /// 更新脚本。
    /// </summary>
    public const string ActionScriptUpdate = "btn:datasync:script:update";

    /// <summary>
    /// 删除脚本。
    /// </summary>
    public const string ActionScriptDelete = "btn:datasync:script:delete";

    /// <summary>
    /// 导入脚本。
    /// </summary>
    public const string ActionScriptImport = "btn:datasync:script:import";

    /// <summary>
    /// 查询脚本日志。
    /// </summary>
    public const string ActionScheduleQuery = "btn:datasync:schedule:query";

    /// <summary>
    /// 系统用户查询。
    /// </summary>
    public const string ActionUserQuery = "btn:datasync:user:query";

    /// <summary>
    /// 系统用户重置。
    /// </summary>
    public const string ActionUserReset = "btn:datasync:user:reset";

    /// <summary>
    /// 系统用户刷新。
    /// </summary>
    public const string ActionUserReload = "btn:datasync:user:reload";

    /// <summary>
    /// 系统用户新增。
    /// </summary>
    public const string ActionUserCreate = "btn:datasync:user:create";

    /// <summary>
    /// 系统用户更新。
    /// </summary>
    public const string ActionUserUpdate = "btn:datasync:user:update";

    /// <summary>
    /// 系统用户删除。
    /// </summary>
    public const string ActionUserDelete = "btn:datasync:user:delete";

    /// <summary>
    /// 系统用户导入。
    /// </summary>
    public const string ActionUserImport = "btn:datasync:user:import";

    /// <summary>
    /// 系统用户导出。
    /// </summary>
    public const string ActionUserExport = "btn:datasync:user:export";

    /// <summary>
    /// 系统菜单查询。
    /// </summary>
    public const string ActionMenuQuery = "btn:datasync:menu:query";

    /// <summary>
    /// 系统菜单重置。
    /// </summary>
    public const string ActionMenuReset = "btn:datasync:menu:reset";

    /// <summary>
    /// 系统菜单刷新。
    /// </summary>
    public const string ActionMenuReload = "btn:datasync:menu:reload";

    /// <summary>
    /// 系统菜单新增。
    /// </summary>
    public const string ActionMenuCreate = "btn:datasync:menu:create";

    /// <summary>
    /// 系统菜单更新。
    /// </summary>
    public const string ActionMenuUpdate = "btn:datasync:menu:update";

    /// <summary>
    /// 系统菜单删除。
    /// </summary>
    public const string ActionMenuDelete = "btn:datasync:menu:delete";

    /// <summary>
    /// 系统菜单导入。
    /// </summary>
    public const string ActionMenuImport = "btn:datasync:menu:import";

    /// <summary>
    /// 系统菜单导出。
    /// </summary>
    public const string ActionMenuExport = "btn:datasync:menu:export";

    /// <summary>
    /// 系统角色查询。
    /// </summary>
    public const string ActionRoleQuery = "btn:datasync:role:query";

    /// <summary>
    /// 系统角色重置。
    /// </summary>
    public const string ActionRoleReset = "btn:datasync:role:reset";

    /// <summary>
    /// 系统角色刷新。
    /// </summary>
    public const string ActionRoleReload = "btn:datasync:role:reload";

    /// <summary>
    /// 系统角色新增。
    /// </summary>
    public const string ActionRoleCreate = "btn:datasync:role:create";

    /// <summary>
    /// 系统角色更新。
    /// </summary>
    public const string ActionRoleUpdate = "btn:datasync:role:update";

    /// <summary>
    /// 系统角色删除。
    /// </summary>
    public const string ActionRoleDelete = "btn:datasync:role:delete";

    /// <summary>
    /// 系统角色导入。
    /// </summary>
    public const string ActionRoleImport = "btn:datasync:role:import";

    /// <summary>
    /// 系统角色导出。
    /// </summary>
    public const string ActionRoleExport = "btn:datasync:role:export";

    /// <summary>
    /// 用户角色查询。
    /// </summary>
    public const string ActionUserRoleQuery = "btn:datasync:userrole:query";

    /// <summary>
    /// 用户角色重置。
    /// </summary>
    public const string ActionUserRoleReset = "btn:datasync:userrole:reset";

    /// <summary>
    /// 用户角色刷新。
    /// </summary>
    public const string ActionUserRoleReload = "btn:datasync:userrole:reload";

    /// <summary>
    /// 用户角色新增。
    /// </summary>
    public const string ActionUserRoleCreate = "btn:datasync:userrole:create";

    /// <summary>
    /// 用户角色更新。
    /// </summary>
    public const string ActionUserRoleUpdate = "btn:datasync:userrole:update";

    /// <summary>
    /// 用户角色删除。
    /// </summary>
    public const string ActionUserRoleDelete = "btn:datasync:userrole:delete";

    /// <summary>
    /// 用户角色导入。
    /// </summary>
    public const string ActionUserRoleImport = "btn:datasync:userrole:import";

    /// <summary>
    /// 用户角色导出。
    /// </summary>
    public const string ActionUserRoleExport = "btn:datasync:userrole:export";

    /// <summary>
    /// 用户角色分配。
    /// </summary>
    public const string ActionUserRoleAssign = "btn:datasync:userrole:assign";

    /// <summary>
    /// 角色菜单查询。
    /// </summary>
    public const string ActionRoleMenuQuery = "btn:datasync:rolemenu:query";

    /// <summary>
    /// 角色菜单重置。
    /// </summary>
    public const string ActionRoleMenuReset = "btn:datasync:rolemenu:reset";

    /// <summary>
    /// 角色菜单刷新。
    /// </summary>
    public const string ActionRoleMenuReload = "btn:datasync:rolemenu:reload";

    /// <summary>
    /// 角色菜单新增。
    /// </summary>
    public const string ActionRoleMenuCreate = "btn:datasync:rolemenu:create";

    /// <summary>
    /// 角色菜单更新。
    /// </summary>
    public const string ActionRoleMenuUpdate = "btn:datasync:rolemenu:update";

    /// <summary>
    /// 角色菜单删除。
    /// </summary>
    public const string ActionRoleMenuDelete = "btn:datasync:rolemenu:delete";

    /// <summary>
    /// 角色菜单导入。
    /// </summary>
    public const string ActionRoleMenuImport = "btn:datasync:rolemenu:import";

    /// <summary>
    /// 角色菜单导出。
    /// </summary>
    public const string ActionRoleMenuExport = "btn:datasync:rolemenu:export";

    /// <summary>
    /// 角色菜单授权。
    /// </summary>
    public const string ActionRoleMenuGrant = "btn:datasync:rolemenu:grant";

    /// <summary>
    /// 本地化语言查询。
    /// </summary>
    public const string ActionCultureQuery = "btn:datasync:culture:query";

    /// <summary>
    /// 本地化语言刷新。
    /// </summary>
    public const string ActionCultureReload = "btn:datasync:culture:reload";

    /// <summary>
    /// 本地化语言新增。
    /// </summary>
    public const string ActionCultureCreate = "btn:datasync:culture:create";

    /// <summary>
    /// 本地化语言更新。
    /// </summary>
    public const string ActionCultureUpdate = "btn:datasync:culture:update";

    /// <summary>
    /// 本地化语言删除。
    /// </summary>
    public const string ActionCultureDelete = "btn:datasync:culture:delete";

    /// <summary>
    /// 本地化语言导入。
    /// </summary>
    public const string ActionCultureImport = "btn:datasync:culture:import";

    /// <summary>
    /// 本地化语言导出。
    /// </summary>
    public const string ActionCultureExport = "btn:datasync:culture:export";

    /// <summary>
    /// 本地化翻译查询。
    /// </summary>
    public const string ActionTranslationQuery = "btn:datasync:translation:query";

    /// <summary>
    /// 本地化翻译刷新。
    /// </summary>
    public const string ActionTranslationReload = "btn:datasync:translation:reload";

    /// <summary>
    /// 本地化翻译新增。
    /// </summary>
    public const string ActionTranslationCreate = "btn:datasync:translation:create";

    /// <summary>
    /// 本地化翻译更新。
    /// </summary>
    public const string ActionTranslationUpdate = "btn:datasync:translation:update";

    /// <summary>
    /// 本地化翻译删除。
    /// </summary>
    public const string ActionTranslationDelete = "btn:datasync:translation:delete";

    /// <summary>
    /// 本地化翻译导入。
    /// </summary>
    public const string ActionTranslationImport = "btn:datasync:translation:import";

    /// <summary>
    /// 本地化翻译导出。
    /// </summary>
    public const string ActionTranslationExport = "btn:datasync:translation:export";

    /// <summary>
    /// 查询登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:datasync:loglogin:query。
    /// </remarks>
    public const string ActionLogLoginQuery = "btn:datasync:loglogin:query";

    /// <summary>
    /// 重置登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:datasync:loglogin:reset。
    /// </remarks>
    public const string ActionLogLoginReset = "btn:datasync:loglogin:reset";

    /// <summary>
    /// 刷新登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:datasync:loglogin:reload。
    /// </remarks>
    public const string ActionLogLoginReload = "btn:datasync:loglogin:reload";

    /// <summary>
    /// 导出登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:datasync:loglogin:export。
    /// </remarks>
    public const string ActionLogLoginExport = "btn:datasync:loglogin:export";

    /// <summary>
    /// 删除登录日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:datasync:loglogin:delete。
    /// </remarks>
    public const string ActionLogLoginDelete = "btn:datasync:loglogin:delete";

    /// <summary>
    /// 操作日志查询。
    /// </summary>
    public const string ActionLogOperQuery = "btn:datasync:logoper:query";

    /// <summary>
    /// 操作日志重置。
    /// </summary>
    public const string ActionLogOperReset = "btn:datasync:logoper:reset";

    /// <summary>
    /// 操作日志刷新。
    /// </summary>
    public const string ActionLogOperReload = "btn:datasync:logoper:reload";

    /// <summary>
    /// 操作日志导出。
    /// </summary>
    public const string ActionLogOperExport = "btn:datasync:logoper:export";

    /// <summary>
    /// 删除操作日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:datasync:logoper:delete。
    /// </remarks>
    public const string ActionLogOperDelete = "btn:datasync:logoper:delete";

    /// <summary>
    /// 脚本日志查询。
    /// </summary>
    public const string ActionLogScriptQuery = "btn:datasync:logscript:query";

    /// <summary>
    /// 脚本日志重置。
    /// </summary>
    public const string ActionLogScriptReset = "btn:datasync:logscript:reset";

    /// <summary>
    /// 脚本日志刷新。
    /// </summary>
    public const string ActionLogScriptReload = "btn:datasync:logscript:reload";

    /// <summary>
    /// 脚本日志导出。
    /// </summary>
    public const string ActionLogScriptExport = "btn:datasync:logscript:export";

    /// <summary>
    /// 删除脚本日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:datasync:logscript:delete。
    /// </remarks>
    public const string ActionLogScriptDelete = "btn:datasync:logscript:delete";

    /// <summary>
    /// 执行日志查询。
    /// </summary>
    public const string ActionLogRunQuery = "btn:datasync:logrun:query";

    /// <summary>
    /// 执行日志重置。
    /// </summary>
    public const string ActionLogRunReset = "btn:datasync:logrun:reset";

    /// <summary>
    /// 执行日志刷新。
    /// </summary>
    public const string ActionLogRunReload = "btn:datasync:logrun:reload";

    /// <summary>
    /// 执行日志导出。
    /// </summary>
    public const string ActionLogRunExport = "btn:datasync:logrun:export";

    /// <summary>
    /// 删除执行日志。
    /// </summary>
    /// <remarks>
    /// 权限码：btn:datasync:logrun:delete。
    /// </remarks>
    public const string ActionLogRunDelete = "btn:datasync:logrun:delete";

    /// <summary>
    /// 重置脚本日志查询。
    /// </summary>
    public const string ActionScheduleReset = "btn:datasync:schedule:reset";

    /// <summary>
    /// 刷新脚本日志。
    /// </summary>
    public const string ActionScheduleReload = "btn:datasync:schedule:reload";

    /// <summary>
    /// 本地化语言重置。
    /// </summary>
    public const string ActionCultureReset = "btn:datasync:culture:reset";

    /// <summary>
    /// 本地化翻译重置。
    /// </summary>
    public const string ActionTranslationReset = "btn:datasync:translation:reset";

    /// <summary>
    /// 系统信息刷新。
    /// </summary>
    public const string ActionSystemReload = "btn:datasync:system:reload";

    /// <summary>
    /// 菜单 Tag 对应权限编码。
    /// </summary>
    /// <param name="tag">
    /// 导航 Tag。
    /// </param>
    /// <returns>
    /// 权限编码；无对应菜单时为 null。
    /// </returns>
    public static string? MenuCodeForTag(string tag) => tag switch
    {
        "Home" => MenuHome,
        "Settings" => MenuSettings,
        "System" => MenuSystem,
        "Log" => MenuLog,
        "LoginLog" => MenuLogLogin,
        "OperLog" => MenuLogOper,
        "ScriptLog" => MenuLogScript,
        "RunLog" => MenuLogRun,
        "Script" => MenuScript,
        "Schedule" => MenuSchedule,
        "Perm" => MenuPerm,
        "User" => MenuUser,
        "Menu" => MenuCatalog,
        "Role" => MenuRole,
        "UserRole" => MenuUserRole,
        "RoleMenu" => MenuRoleMenu,
        "Culture" => MenuLocale,
        "Translation" => MenuTranslation,
        "Help" => MenuHelp,
        "HelpView" => MenuHelpDoc,
        "HelpLicense" => MenuHelpLicense,
        "HelpAbout" => MenuHelpAbout,
        "HelpSystem" => MenuSystem,
        "Params" => MenuParams,
        "Passwords" => MenuPasswords,
        _ => null
    };
}
