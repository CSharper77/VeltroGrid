using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Text;

namespace VeltroGrid.Models;

public class GridToolBarOptions
{
    public string? Title { get; set; }
    public bool ShowGlobaleSearch { get; set; }

    public string? SearchTerm { get; set; }

    public string? GlobalSearchPlaceholder { get; set; }

    public bool ShowQuickFilters { get; set; }

    public Density RowDensity { get; set; } = Density.Normal;

    public enum Density
    {
        Normal, 
        Dense,
        Relaxed
    }
}
