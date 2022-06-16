namespace BootstrapBlazor.Components;

/// <summary>
/// 保存 <see cref="NavbarItem"/> 组件当前状态的信息
/// </summary>
public record NavbarItemState : NavbarBase
{
    /// <summary>
    /// 获得/设置 所属 <see cref="NavbarItem"/> 是否处于禁用状态。
    /// </summary>
    internal bool Disabled { get; init; }

    /// <summary>
    /// 获得/设置 所属 <see cref="NavbarGroup"/> 显示位置。
    /// </summary>
    internal bool IsTail { get; init; }
}
