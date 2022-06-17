using System.ComponentModel;

namespace BootstrapBlazor.Components;

/// <summary>
/// 导航栏显示方向
/// </summary>
public enum NavbarMode
{
    /// <summary>
    /// 水平导航模式
    /// </summary>
    [Description("h-topbar")]
    Horizontal,

    /// <summary>
    /// 垂直弹出导航模式
    /// </summary>
    [Description("v-popout")]
    VerticalPopout,

    /// <summary>
    /// 垂直浮动导航模式
    /// </summary>
    [Description("v-small")]
    VerticalSmall,

    /// <summary>
    /// 垂直混合导航模式
    /// </summary>
    [Description("v-inline")]
    VerticalMixin,
}
