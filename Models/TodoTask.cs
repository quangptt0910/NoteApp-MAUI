using SQLite;
using System.ComponentModel.DataAnnotations;

namespace NoteAppMAUI.Models;

[Table("Tasks")]
public class TodoTask
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    
    [Required]
    public string Title { get; set; }

    [Required, MaxLength(50)] public string Process { get; set; } = "planned";// "planned", "in process", "completed"
    
    [Indexed]
    public int CategoryId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    
    [Ignore]
    public Category? Category { get; set; }
    
    [Ignore]
    public string ProcessDisplayName => Process switch
    {
        "planned" => "Planned",
        "in process" => "In Process", 
        "completed" => "Completed",
        _ => Process
    };
    
    [Ignore]
    public Color ProcessColor => Process switch
    {
        "planned" => Colors.Blue,
        "in process" => Colors.Orange,
        "completed" => Colors.Green,
        _ => Colors.Gray
    };
    
    public string Note { get; set; } = string.Empty;

}