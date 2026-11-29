using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Text;

namespace VeltroGrid;

public class VeltroBaseComponent : ComponentBase
{

    private const string ComponentNameKey = "ComponentName";
    [Parameter]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Parameter]
    public string? CssClass { get; set; }


    [Parameter]
    public Dictionary<string, object?> Attributes { get; set; } = new();

    [Parameter]
    public string? ComponentName { get; set; }

    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        
        if(!Attributes.ContainsKey(ComponentNameKey))
        {
            if(string.IsNullOrWhiteSpace(ComponentName))
                return;

            Attributes.Add(ComponentNameKey, ComponentName);
            return;
        }
    
        Attributes[ComponentNameKey] = ComponentName;

    }
}
