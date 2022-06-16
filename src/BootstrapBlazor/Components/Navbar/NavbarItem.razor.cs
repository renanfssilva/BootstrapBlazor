// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the Apache License, Version 2.0. See License.txt in the project root for license information.
// Website: https://www.blazor.zone or https://argozhang.github.io/

using Microsoft.AspNetCore.Components;

namespace BootstrapBlazor.Components;

/// <summary>
/// <see cref="NavbarLink"/> 或 <see cref="NavbarDropdown"/> 的外层容器组件
/// </summary>
public sealed partial class NavbarItem
{
    /// <summary>
    /// 获得 样式类集合 
    /// </summary>
    /// <returns></returns>
    private string? ClassString => CssBuilder.Default()
        .AddClass("navbar-v-item", !ParentState.IsHorizontal)
        .AddClass("nav-item", ParentState.IsHorizontal)
        .AddClass("dropdown", ParentState.IsHorizontal && HasDropdown)
        .AddClass("active", Active)
        .AddClass("disabled", _itemState.Disabled)
        .AddClassFromAttributes(AdditionalAttributes)
        .Build();

    private NavbarState _state = new();

    private NavbarItemState _itemState { get; set; } = new();

    /// <summary>
    /// 获得/设置 父级 <see cref="Navbar"/> 组件的状态
    /// </summary>
    [CascadingParameter]
    public NavbarState ParentState
    {
        get => _state;
        set
        {
            if (_state != value)
            {
                _state = value;
                _itemState = _itemState with
                {
                    Visible = value.Visible,
                    IsRTL = value.IsRTL,
                    Mode = value.Mode,
                    Theme = value.Theme,
                    Id = value.Id,
                };
            }
        }
    }

    /// <summary>
    /// 获得/设置 是否显示在尾部 水平时显示在右边，垂直时显示在下边
    /// </summary>
    [CascadingParameter]
    public bool IsTail
    {
        get => _itemState.IsTail;
        set
        {
            if (_itemState.IsTail != value)
            {
                _itemState = _itemState with { IsTail = value };
            }
        }
    }

    /// <summary>
    /// 获取/设置 激活状态标志，指示 <see cref="NavbarItem"/> 是处于活动状态还是处于焦点状态
    /// </summary>
    [Parameter]
    public bool Active { get; set; }

    /// <summary>
    /// 获得/设置 禁用状态标志，使 <see cref="NavbarItem"/> 处于禁用状态
    /// </summary>
    [Parameter]
    public bool Disabled
    {
        get => _itemState.Disabled;
        set => _itemState = _itemState with { Disabled = value };
    }

    /// <summary>
    /// 获得/设置 子组件内容
    /// </summary>
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    /// <summary>
    /// 获得 当前 <see cref="NavbarItem"/> 组件是否包含 <see cref="NavbarDropdown"/> 组件
    /// </summary>
    internal bool HasDropdown { get; private set; }

    /// <summary>
    /// OnAfterRenderAsync
    /// </summary>
    /// <param name="firstRender"></param>
    /// <returns></returns>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);
        if (firstRender)
        {
            if (HasDropdown)
            {
                await InvokeAsync(StateHasChanged);
            }
        }
    }

    /// <summary>
    /// 传递子组件 <see cref="NavbarDropdown"/> 的引用给当前 <see cref="NavbarItem"/> 组件
    /// </summary>
    internal void NotifyDropdownInitialized() => HasDropdown = true;
}
