namespace NoteAppMAUI.Models;

public class ProcessState
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public Color Color { get; set; }

    public static List<ProcessState> GetDefaultStates()
    {
        return new List<ProcessState>
        {
            new() { Value = "planned", Label = "Planned", Color = Colors.Blue },
            new() { Value = "in process", Label = "In Process", Color = Colors.Orange },
            new() { Value = "completed", Label = "Completed", Color = Colors.Green }
        };
    }
}