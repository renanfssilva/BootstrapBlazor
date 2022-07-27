// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the Apache License, Version 2.0. See License.txt in the project root for license information.
// Website: https://www.blazor.zone or https://argozhang.github.io/

namespace BootstrapBlazor.Components;

/// <summary>
/// Table 组件树状结构类
/// </summary>
/// <typeparam name="TItem"></typeparam>
public class TableTreeNode<TItem> : NodeBase<TItem>
{
    /// <summary>
    /// 获得/设置 子节点集合
    /// </summary>
    public IEnumerable<TableTreeNode<TItem>> Items { get; set; } = Enumerable.Empty<TableTreeNode<TItem>>();

    /// <summary>
    /// 构造函数
    /// </summary>
    public TableTreeNode(TItem item)
    {
        Value = item;
    }
}
