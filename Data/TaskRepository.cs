using NoteAppMAUI.Data;
using NoteAppMAUI.Models;

namespace NoteAppMAUI.Data;

public class TaskService
{
    private readonly NoteAppDatabase _database;
    private readonly CategoryRepository _category;

    public TaskService(NoteAppDatabase database, CategoryRepository category)
    {
        _database = database;
        _category = category;
    }

    public async Task<List<TodoTask>> GetAllTasksAsync()
    {
        var db = await _database.GetDatabaseAsync();
        var tasks = await db.Table<TodoTask>().ToListAsync();

        // Load category information
        foreach (var task in tasks)
        {
            task.Category = await _category.GetCategoryByIdAsync(task.CategoryId);
        }

        return tasks;
    }

    public async Task<List<TodoTask>> GetTasksByCategoryAsync(int categoryId)
    {
        var db = await _database.GetDatabaseAsync();
        var tasks = await db.Table<TodoTask>().Where(t => t.CategoryId == categoryId).ToListAsync();

        // Load category information
        foreach (var task in tasks)
        {
            task.Category = await _category.GetCategoryByIdAsync(task.CategoryId);
        }

        return tasks;
    }

    public async Task<int> CreateTaskAsync(TodoTask task)
    {
        var db = await _database.GetDatabaseAsync();
        task.CreatedAt = DateTime.Now;
        task.UpdatedAt = DateTime.Now;
        return await db.InsertAsync(task);
    }

    public async Task<int> UpdateTaskAsync(TodoTask task)
    {
        var db = await _database.GetDatabaseAsync();
        task.UpdatedAt = DateTime.Now;
        return await db.UpdateAsync(task);
    }

    public async Task<int> DeleteTaskAsync(int id)
    {
        var db = await _database.GetDatabaseAsync();
        return await db.DeleteAsync<TodoTask>(id);
    }
}