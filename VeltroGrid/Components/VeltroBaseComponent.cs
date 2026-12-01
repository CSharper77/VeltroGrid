using Microsoft.AspNetCore.Components;
using Reflectify;
using Reflectify.Models;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using VeltroGrid.Models;

namespace VeltroGrid.Components;

public class VeltroBaseComponent : ComponentBase
{

    private const string ComponentNameKey = "Component-Name";
    [Parameter]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Parameter]
    public string? CssClass { get; set; }

    [Parameter]
    public Dictionary<string, object?> Attributes { get; set; } = new();

    [Parameter]
    public string? ComponentName { get; set; }

    [CascadingParameter]
    public GridToolBarOptions GridToolBarOptions { get; set; } = new()!;

    [Inject]
    public IReflectify Reflectify { get; set; } = default!;

    [CascadingParameter]
    public Dictionary<ExtendedPropertyInfo, bool> ColumnsVisibilityDictionary { get; set; } = new();

    [CascadingParameter]
    public GridDataLoadArg DataLoadArg { get; set; } = new();

    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        
        var componentName = !string.IsNullOrWhiteSpace(ComponentName) ? ComponentName : GetType().Name;

        if (!Attributes.ContainsKey(ComponentNameKey))
        {
            Attributes.Add(ComponentNameKey, componentName);
            return;
        }
    
        Attributes[ComponentNameKey] = componentName;

    }
}
