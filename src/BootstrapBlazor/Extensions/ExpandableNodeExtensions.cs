// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the Apache License, Version 2.0. See License.txt in the project root for license information.
// Website: https://www.blazor.zone or https://argozhang.github.io/

namespace BootstrapBlazor.Components;

/// <summary>
/// TableTreeNode 扩展方法
/// </summary>
internal static class ExpandableNodeExtensions
{
    /// <summary>
    /// 展开树状结构
    /// </summary>
    /// <typeparam name="TItem"></typeparam>
    /// <param name="items"></param>
    /// <returns></returns>
    public static List<TItem> GetAllRows<TItem>(this IEnumerable<IExpandableNode<TItem>> items) => items.GetAllRows(new List<TItem>());

    /// <summary>
    /// 展开树状结构
    /// </summary>
    /// <typeparam name="TItem"></typeparam>
    /// <param name="items"></param>
    /// <param name="results"></param>
    /// <returns></returns>
    private static List<TItem> GetAllRows<TItem>(this IEnumerable<IExpandableNode<TItem>> items, List<TItem> results)
    {
        foreach (var item in items)
        {
            if (item.Value != null)
            {
                results.Add(item.Value);
                if (item.Items != null)
                {
                    if (item.IsExpand && item.Items.Any())
                    {
                        GetAllRows(item.Items, results);
                    }
                }
            }
        }
        return results;
    }
}
