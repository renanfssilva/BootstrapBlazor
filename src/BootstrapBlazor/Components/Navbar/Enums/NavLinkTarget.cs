using Microsoft.AspNetCore.Components.Routing;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BootstrapBlazor.Components;

/// <summary>
/// 定义 <see cref="NavLink"/> 组件，指示链接文档在何处打开。
/// </summary>
[JsonConverter(typeof(NavLinkTargetConverter))]
public struct NavLinkTarget
{
    private string? Target { get; set; }

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="target"></param>
    public NavLinkTarget(string? target) => Target = target;

    /// <summary>
    /// 转换为字符串
    /// </summary>
    /// <returns></returns>
    public override string? ToString() => Target;

    /// <summary>
    /// 不指定，默认同 Self
    /// </summary>
    public static NavLinkTarget None => new(null);

    /// <summary>
    /// 在相同的框架中打开被链接文档
    /// </summary>
    public static NavLinkTarget Self => new("_self");

    /// <summary>
    /// 在新窗口中打开被链接文档。
    /// </summary>
    public static NavLinkTarget Blank => new("_blank");

    /// <summary>
    /// 在父框架集中打开被链接文档。
    /// </summary>
    public static NavLinkTarget Parent => new("_parent");

    /// <summary>
    /// 在整个窗口中打开被链接文档。
    /// </summary>
    public static NavLinkTarget Top => new("_top");

    /// <summary>
    /// 在指定的框架中打开被链接文档。
    /// </summary>
    /// <param name="name">框架名称</param>
    /// <returns></returns>
    public static NavLinkTarget Frame(string name) => new(name);
}

/// <summary>
/// 
/// </summary>
public class NavLinkTargetConverter : JsonConverter<NavLinkTarget>
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="reader"></param>
    /// <param name="typeToConvert"></param>
    /// <param name="options"></param>
    /// <returns></returns>
    public override NavLinkTarget Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options) => new(reader.GetString());

    /// <summary>
    /// 
    /// </summary>
    /// <param name="writer"></param>
    /// <param name="target"></param>
    /// <param name="options"></param>
    public override void Write(
        Utf8JsonWriter writer,
        NavLinkTarget target,
        JsonSerializerOptions options) => writer.WriteStringValue(target.ToString());
}
