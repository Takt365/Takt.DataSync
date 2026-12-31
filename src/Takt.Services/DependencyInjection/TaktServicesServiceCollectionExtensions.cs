// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Services.DependencyInjection
// 文件名称：TaktServicesServiceCollectionExtensions.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：Services 层 Microsoft.Extensions.DependencyInjection 注册。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.DependencyInjection;
using Takt.Services.Implementations.Auth;
using Takt.Services.Implementations.Biz;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Mapster;
using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Entities.Auth;
using Takt.Models.Ports;
using Takt.Services.Validators;

namespace Takt.Services.DependencyInjection;

/// <summary>
/// 业务服务注册扩展。
/// </summary>
public static class TaktServicesServiceCollectionExtensions
{
    /// <summary>
    /// 注册本机信息、操作日志、种子、权限、多语言、脚本与脚本日志。
    /// </summary>
    /// <param name="services">
    /// 服务集合。
    /// </param>
    /// <returns>
    /// 同一 <paramref name="services"/>，便于链式调用。
    /// </returns>
    public static IServiceCollection AddTaktServices(this IServiceCollection services)
    {
        TypeAdapterConfig<TaktDataSyncOperLog, TaktDataSyncOperLogDto>.NewConfig()
            .Map(dest => dest.OperStatusText, src => TaktResultDict.DisplayName(src.OperStatus == 1));
        TypeAdapterConfig<TaktDataSyncOperLog, TaktDataSyncOperLogExportDto>.NewConfig()
            .Map(dest => dest.OperStatusText, src => TaktResultDict.DisplayName(src.OperStatus == 1));
        TypeAdapterConfig<TaktDataSyncScriptLog, TaktDataSyncScriptLogDto>.NewConfig()
            .Map(dest => dest.OperStatusText, src => TaktResultDict.DisplayName(src.OperStatus == 1));
        services.AddSingleton<ITaktDataSyncRunLogService, TaktDataSyncRunLogService>();
        services.AddSingleton<ITaktDataSyncLoginLogService, TaktDataSyncLoginLogService>();
        services.AddSingleton<ITaktLogMaintenanceService, TaktLogMaintenanceService>();
        services.AddSingleton<ITaktHostInfoService, TaktHostInfoService>();
        services.AddSingleton<ITaktDataSyncOperLogService, TaktDataSyncOperLogService>();
        services.AddSingleton<ITaktSeedService, TaktSeedService>();
        services.AddSingleton<ITaktBizEntityValidator, TaktBizEntityValidator>();
        services.AddSingleton<ITaktRbacService, TaktRbacService>();
        services.AddSingleton<TaktDataSyncMenuService>();
        services.AddSingleton<ITaktDataSyncMenuService>(sp => sp.GetRequiredService<TaktDataSyncMenuService>());
        services.AddSingleton<ITaktDataSyncCultureService, TaktDataSyncCultureService>();
        services.AddSingleton<ITaktDataSyncTranslationService, TaktDataSyncTranslationService>();
        services.AddSingleton<ITaktDataSyncScriptService, TaktDataSyncScriptService>();
        services.AddSingleton<ITaktDataSyncScriptLogService, TaktDataSyncScriptLogService>();
        services.AddSingleton<ITaktScriptRunService, TaktScriptRunService>();
        services.AddSingleton<ITaktDataSyncRoleMenuService, TaktDataSyncRoleMenuService>();
        services.AddSingleton<ITaktDataSyncRoleService, TaktDataSyncRoleService>();
        services.AddSingleton<ITaktDataSyncUserRoleService, TaktDataSyncUserRoleService>();
        services.AddSingleton<ITaktDataSyncUserService, TaktDataSyncUserService>();
        return services;
    }
}
