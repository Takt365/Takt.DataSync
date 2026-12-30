// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Sync.Views
// 文件名称：TaktScriptView.xaml.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：SQL 脚本页：挂载 ViewModel，操作列编辑与删除。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Models.Dtos.Auth;
using Takt.Sync.ViewModels;

namespace Takt.Sync.Views;

/// <summary>
/// SQL 脚本页。
/// </summary>
public sealed partial class TaktScriptView : UserControl
{
    /// <summary>
    /// 页面视图模型。
    /// </summary>
    public TaktScriptViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktScriptView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 绑定视图模型。
    /// </summary>
    /// <param name="viewModel">
    /// 脚本页视图模型。
    /// </param>
    public void Attach(TaktScriptViewModel viewModel)
    {
        ViewModel = viewModel;
        DataContext = viewModel;
    }

    /// <summary>
    /// 操作列编辑脚本。
    /// </summary>
    /// <param name="sender">
    /// 编辑按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnEditClick(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: TaktDataSyncScriptDto row })
            await ViewModel.EditAsync(row);
    }

    /// <summary>
    /// 操作列删除脚本。
    /// </summary>
    /// <param name="sender">
    /// 删除按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnDeleteClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel.SelectedCount > 1)
        {
            if (ViewModel.DeleteSelectedCommand.CanExecute(null))
                await ViewModel.DeleteSelectedCommand.ExecuteAsync(null);
            return;
        }

        if (sender is FrameworkElement { DataContext: TaktDataSyncScriptDto row })
            await ViewModel.DeleteAsync(row);
    }
}
