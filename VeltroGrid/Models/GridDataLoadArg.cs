using System;
using System.Collections.Generic;
using System.Text;

namespace VeltroGrid.Models;

public class GridDataLoadArg<T>
{
    public GridQuery Query { get; set; } = default!;

    public List<T> Data { get; set; } = new();

    public long DataCount { get; set; }
}
