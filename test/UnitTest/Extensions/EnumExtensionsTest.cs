// Copyright (c) Argo Zhang (argo@163.com). All rights reserved.
// Licensed under the Apache License, Version 2.0. See License.txt in the project root for license information.
// Website: https://www.blazor.zone or https://argozhang.github.io/

using BootstrapBlazor.Shared;

namespace UnitTest.Extensions;

public class EnumExtensionsTest : BootstrapBlazorTestBase
{
    [Fact]
    public void ToDisplayName_Ok()
    {
        var dn = EnumEducation.Middel.ToDisplayName();
        Assert.Equal("中学", dn);
    }

    [Fact]
    public void ToDescriptionString()
    {
        Type? type = null;
        var actual = type.ToDescriptionString(nameof(SortOrder.Desc));
        Assert.Equal("", actual);

        type = typeof(EnumEducation);
        actual = type.ToDescriptionString(null);
        Assert.Equal("", actual);
    }
}
