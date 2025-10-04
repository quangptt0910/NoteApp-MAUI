using NoteAppMAUI.Models;

namespace NoteAppMAUI.Data;

public class CategoryRepository
{
    private readonly NoteAppDatabase _database;
    public CategoryRepository(NoteAppDatabase database)
    {
        _database = database;
    }
    
    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        var db = await _database.GetDatabaseAsync();
        var categories = await db.Table<Category>().ToListAsync();

        // Calculate task counts
        foreach (var category in categories)
        {
            category.TaskCount = await db.Table<TodoTask>().CountAsync(t => t.CategoryId == category.Id);
        }

        return categories;
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        var db = await _database.GetDatabaseAsync();
        return await db.Table<Category>().FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<int> CreateCategoryAsync(Category category)
    {
        var db = await _database.GetDatabaseAsync();
        category.CreatedAt = DateTime.Now;
        category.UpdatedAt = DateTime.Now;
        return await db.InsertAsync(category);
    }

    public async Task<int> UpdateCategoryAsync(Category category)
    {
        var db = await _database.GetDatabaseAsync();
        category.UpdatedAt = DateTime.Now;
        return await db.UpdateAsync(category);
    }

    public async Task<int> DeleteCategoryAsync(int id)
    {
        var db = await _database.GetDatabaseAsync();
        
        // Delete all tasks in this category first
        await db.Table<TodoTask>().DeleteAsync(t => t.CategoryId == id);
        
        // Then delete the category
        return await db.DeleteAsync<Category>(id);
    }
}