namespace WingetHelper.Models;

internal readonly struct ColumnSpec(string headerName, int dataLength, bool isLastColumn = false)
{
    public string Name { get; } = headerName;
    public int MaxLength { get; } = dataLength;
    public bool IsLastColumn { get; } = isLastColumn;
}
