// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Services.Validators.Auth
// 文件名称：TaktDataSyncScriptValidators.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：TaktDataSyncScript 新增、更新、导入 FluentValidation 验证器。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using FluentValidation;
using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Security;

namespace Takt.Services.Validators.Auth;

/// <summary>
/// 新增 TaktDataSyncScript 验证器。
/// </summary>
public sealed class TaktDataSyncScriptCreateValidator : AbstractValidator<TaktDataSyncScriptCreateDto>
{
    /// <summary>
    /// 初始化新增校验规则。
    /// </summary>
    public TaktDataSyncScriptCreateValidator()
    {
        RuleFor(x => x.ScriptName)
            .NotEmpty().WithMessage("ui.text.scriptname.required")
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.scriptname.invalid");
        RuleFor(x => x.ScriptType)
            .NotEmpty().WithMessage("ui.text.scripttype.required")
            .Must(value => value is TaktScriptTypes.File or TaktScriptTypes.Text).WithMessage("ui.text.scripttype.invalid");
        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("ui.text.sqlfilename.required")
            .MaximumLength(260).WithMessage("ui.text.sqlfilename.invalid")
            .When(x => x.ScriptType == TaktScriptTypes.File);
        RuleFor(x => x.SqlText)
            .NotEmpty().WithMessage("ui.text.sqltext.required");
        RuleFor(x => x.Cron)
            .MaximumLength(80).WithMessage("ui.text.cronlength.invalid");
        RuleFor(x => x.IsEnabled)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n01.invalid");
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid");
    }
}

/// <summary>
/// 更新 TaktDataSyncScript 验证器。
/// </summary>
public sealed class TaktDataSyncScriptUpdateValidator : AbstractValidator<TaktDataSyncScriptUpdateDto>
{
    /// <summary>
    /// 初始化更新校验规则。
    /// </summary>
    public TaktDataSyncScriptUpdateValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("ui.text.id.label");
        RuleFor(x => x.ScriptName)
            .NotEmpty().WithMessage("ui.text.scriptname.required")
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid")
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.scriptname.invalid");
        RuleFor(x => x.ScriptType)
            .NotEmpty().WithMessage("ui.text.scripttype.required")
            .Must(value => value is TaktScriptTypes.File or TaktScriptTypes.Text).WithMessage("ui.text.scripttype.invalid");
        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("ui.text.sqlfilename.required")
            .MaximumLength(260).WithMessage("ui.text.sqlfilename.invalid")
            .When(x => x.ScriptType == TaktScriptTypes.File);
        RuleFor(x => x.SqlText)
            .NotEmpty().WithMessage("ui.text.sqltext.required");
        RuleFor(x => x.Cron)
            .MaximumLength(80).WithMessage("ui.text.cronlength.invalid");
        RuleFor(x => x.IsEnabled)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n01.invalid");
        RuleFor(x => x.ExtField)
            .Must(value => !TaktXssGuard.HasDirtyData(value)).WithMessage("ui.text.extrafieldcontainsspecialcharacterspleas.invalid");
        RuleFor(x => x.Remark)
            .MaximumLength(500).WithMessage("ui.text.n5002.invalid");
    }
}

/// <summary>
/// 导入 TaktDataSyncScript 验证器。
/// </summary>
public sealed class TaktDataSyncScriptImportValidator : AbstractValidator<TaktDataSyncScriptImportDto>
{
    /// <summary>
    /// 初始化导入校验规则。
    /// </summary>
    public TaktDataSyncScriptImportValidator()
    {
        RuleFor(x => x.ScriptName)
            .NotEmpty().WithMessage("ui.text.scriptname.required")
            .MaximumLength(200).WithMessage("ui.text.n2002.invalid");
        RuleFor(x => x.ScriptType)
            .NotEmpty().WithMessage("ui.text.scripttype.required")
            .Must(value =>
            {
                try
                {
                    var normalized = TaktScriptTypes.Normalize(value);
                    return normalized is TaktScriptTypes.File or TaktScriptTypes.Text;
                }
                catch (InvalidOperationException)
                {
                    return false;
                }
            }).WithMessage("ui.text.scripttype.invalid");
        RuleFor(x => x.FileName)
            .NotEmpty().WithMessage("ui.text.sqlfilename.required")
            .When(x => TaktScriptTypes.IsFile(x.ScriptType));
        RuleFor(x => x.SqlText)
            .NotEmpty().WithMessage("ui.text.sqltext.required");
        RuleFor(x => x.Cron)
            .MaximumLength(80).WithMessage("ui.text.cronlength.invalid");
        RuleFor(x => x.IsEnabled)
            .InclusiveBetween(0, 1).WithMessage("ui.text.n01.invalid");
    }
}
