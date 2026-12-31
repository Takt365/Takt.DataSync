// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktDataSyncRunLogValidators.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktDataSyncRunLog 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Auth;
using Takt.Models.Security;

namespace Takt.Services.Validators.Auth;

/// <summary>
/// 新增执行日志验证器。
/// </summary>
public sealed class TaktDataSyncRunLogCreateValidator : AbstractValidator<TaktDataSyncRunLogCreateDto>
{
    /// <summary>
    /// 配置校验规则。
    /// </summary>
    public TaktDataSyncRunLogCreateValidator()
    {
        RuleFor(x => x.LogLevel)
            .NotEmpty().WithMessage("ui.text.loglevelcannotbeempty.required")
            .MaximumLength(10).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.LogSource)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.UserCode)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid");
        RuleFor(x => x.SessionId)
            .MaximumLength(40).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.LogIp)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.MachineName)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.AppVersion)
            .MaximumLength(50).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
    }
}

/// <summary>
/// 更新执行日志验证器。
/// </summary>
public sealed class TaktDataSyncRunLogUpdateValidator : AbstractValidator<TaktDataSyncRunLogUpdateDto>
{
    /// <summary>
    /// 配置校验规则。
    /// </summary>
    public TaktDataSyncRunLogUpdateValidator()
    {
        RuleFor(x => x.LogLevel)
            .NotEmpty().WithMessage("ui.text.loglevelcannotbeempty.required")
            .MaximumLength(10).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.LogSource)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.UserCode)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid");
        RuleFor(x => x.SessionId)
            .MaximumLength(40).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.LogIp)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.MachineName)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.AppVersion)
            .MaximumLength(50).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
    }
}

/// <summary>
/// 导入执行日志验证器。
/// </summary>
public sealed class TaktDataSyncRunLogImportValidator : AbstractValidator<TaktDataSyncRunLogImportDto>
{
    /// <summary>
    /// 配置校验规则。
    /// </summary>
    public TaktDataSyncRunLogImportValidator()
    {
        RuleFor(x => x.LogLevel)
            .NotEmpty().WithMessage("ui.text.loglevelcannotbeempty.required")
            .MaximumLength(10).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.LogSource)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.UserCode)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid");
        RuleFor(x => x.SessionId)
            .MaximumLength(40).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.LogIp)
            .MaximumLength(200).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.MachineName)
            .MaximumLength(100).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.AppVersion)
            .MaximumLength(50).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.logfieldlength.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.logfield.invalid");
    }
}
