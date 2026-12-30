// ========================================
// 项目名称：节拍·Takt.DataSync
// 命名空间：Takt.Sync.Views
// 文件名称：TaktScheduleView.xaml.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：定时任务页代码隐藏。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.ComponentModel;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Sync.ViewModels;

namespace Takt.Sync.Views;

/// <summary>
/// 定时任务页。
/// </summary>
public sealed partial class TaktScheduleView : UserControl
{
    /// <summary>
    /// 页面视图模型。
    /// </summary>
    public TaktScheduleViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktScheduleView()
    {
        InitializeComponent();
    }

    /// <summary>
    /// 绑定视图模型。
    /// </summary>
    /// <param name="viewModel">
    /// 定时任务页视图模型。
    /// </param>
    public void Attach(TaktScheduleViewModel viewModel)
    {
        if (ViewModel is not null)
            ViewModel.PropertyChanged -= OnViewModelPropertyChanged;
        ViewModel = viewModel;
        DataContext = viewModel;
        ViewModel.PropertyChanged += OnViewModelPropertyChanged;
        SyncScheduleButton();
    }

    /// <summary>
    /// 定时开关变化后同步按钮图标与样式。
    /// </summary>
    /// <param name="sender">
    /// 视图模型。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    /// <remarks>
    /// 定时用 Clock 与绿色样式，停止用 Stop 与红色样式。
    /// </remarks>
    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(TaktScheduleViewModel.IsScheduleOn) or nameof(TaktScheduleViewModel.ScheduleButtonText))
            SyncScheduleButton();
    }

    /// <summary>
    /// 按定时开关刷新定时按钮图标与颜色。
    /// </summary>
    /// <remarks>
    /// 未开启使用 ScheduleButtonStyle，已开启使用 ScheduleStopButtonStyle。
    /// </remarks>
    private void SyncScheduleButton()
    {
        var scheduleOn = ViewModel.IsScheduleOn;
        icoSchedule.Symbol = scheduleOn ? Symbol.Stop : Symbol.Clock;
        var styleKey = scheduleOn ? "ScheduleStopButtonStyle" : "ScheduleButtonStyle";
        btnSchedule.Style = (Style)Application.Current.Resources[styleKey];
    }

    /// <summary>
    /// 切换定时任务开关。
    /// </summary>
    /// <param name="sender">
    /// 定时按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnScheduleClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel is null || !ViewModel.CanToggleSchedule)
            return;

        if (ViewModel.IsScheduleOn)
        {
            ViewModel.StopSchedule();
            return;
        }

        ViewModel.StartSchedule();
    }

    /// <summary>
    /// 手工执行全部启用脚本。
    /// </summary>
    /// <param name="sender">
    /// 执行按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnManualClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel is null || !ViewModel.CanRunManual)
            return;
        await ViewModel.RunManualAsync();
    }
}
