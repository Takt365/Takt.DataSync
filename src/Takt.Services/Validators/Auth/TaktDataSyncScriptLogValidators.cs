// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktDataSyncScriptLogValidators.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktDataSyncScriptLog 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Dtos.Auth;

namespace Takt.Services.Validators.Auth;

/// <summary>
/// 新增 TaktDataSyncScriptLog 验证器。
/// </summary>
public sealed class TaktDataSyncScriptLogCreateValidator : AbstractValidator<TaktDataSyncScriptLogCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktDataSyncScriptLogCreateValidator()
    {
        RuleFor(x => x.ScriptName)
            .NotEmpty().WithMessage("ui.text.scriptname.required")
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid");
        RuleFor(x => x.SqlText)
            .NotEmpty().WithMessage("ui.text.sqltext.required");
        RuleFor(x => x.TriggerKind)
            .NotEmpty().WithMessage("ui.text.triggerkind.required")
            .MaximumLength(20).WithMessage("ui.text.triggerkindlength.invalid");
        RuleFor(x => x.OperStatus)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n01.invalid");
    }
}

/// <summary>
/// 更新 TaktDataSyncScriptLog 验证器。
/// </summary>
public sealed class TaktDataSyncScriptLogUpdateValidator : AbstractValidator<TaktDataSyncScriptLogUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktDataSyncScriptLogUpdateValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("ui.text.id.label");
        RuleFor(x => x.ScriptName)
            .NotEmpty().WithMessage("ui.text.scriptname.required")
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid");
        RuleFor(x => x.OperStatus)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n01.invalid");
    }
}

/// <summary>
/// 导入 TaktDataSyncScriptLog 验证器。
/// </summary>
public sealed class TaktDataSyncScriptLogImportValidator : AbstractValidator<TaktDataSyncScriptLogImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktDataSyncScriptLogImportValidator()
    {
        RuleFor(x => x.ScriptName)
            .NotEmpty().WithMessage("ui.text.scriptname.required")
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid");
        RuleFor(x => x.OperStatus)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n01.invalid");
    }
}
