namespace VeltroGrid.Models;

public class GridDataLoadArg
{
    public GridQuery Query { get; set; } = new();

    public long DataCount { get; set; }

    public int LoadedRowCount { get; set; }

    public bool HasMoreData { get; set; } = true;
}

public class GridDataLoadArg<T> : GridDataLoadArg
{
    public List<T> Data { get; set; } = new();
}
