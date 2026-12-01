using System;
using System.Collections.Generic;
using System.Text;

namespace VeltroGrid.Models;

public class GridQuery
{
    public string? GlobalSearchTerm { get; set; }

    public int PageSize { get; set; }

    public int CurrentPage { get; set; }

}
