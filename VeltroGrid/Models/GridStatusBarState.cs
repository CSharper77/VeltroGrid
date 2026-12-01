namespace VeltroGrid.Models;

public class GridStatusBarState
{
    public bool IsBusy { get; set; }

    public string Message { get; set; } = "Ready";

    public GridStatusSeverity Severity { get; set; } = GridStatusSeverity.Default;

    public int DisplayedRows { get; set; }

    public long TotalRows { get; set; }

    public int VisibleColumns { get; set; }

    public int TotalColumns { get; set; }

    public DateTime? LastUpdated { get; set; }
}

public enum GridStatusSeverity
{
    Default,
    Info,
    Success,
    Warning,
    Error
}
