using System.ComponentModel.DataAnnotations;
using SQLite;
using NoteAppMAUI.Models;

namespace NoteAppMAUI.Models;

[Table("Categories")]
public class Category
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    
    [Required, MaxLength(100)]
    public string Title { get; set; } = String.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    
    [Ignore]
    public int TaskCount { get; set; } 
    
    // Navigation property - not stored in database
    [Ignore]
    public List<TodoTask> Tasks { get; set; } = new();
}