using Microsoft.AspNetCore.Components;
using Reflectify.Models;
using System;
using System.Collections.Generic;
using System.Text;
using VeltroGrid.Core.Attributes;

namespace VeltroGrid.Components.GridCells;

public class CellBase<TItem> : VeltroBaseComponent
{
    [Parameter, EditorRequired]
    public ExtendedPropertyInfo Property { get; set; }

    [Parameter, EditorRequired]
    public TItem? Context { get; set; }

    protected string GetTextWithFormat(object? obj, ExtendedPropertyInfo extendedPropertyInfo)
    {
        var text = extendedPropertyInfo.PropertyInfo.GetValue(obj)?.ToString() ?? string.Empty;
        var attr = extendedPropertyInfo.GetAttribute<VeltroTextColumnAttribute>();

        if (attr is null || string.IsNullOrWhiteSpace(attr.Format))
            return text;

        return string.Format(attr.Format, text);

    }
}
