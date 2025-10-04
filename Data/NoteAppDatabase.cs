using SQLite;
using NoteAppMAUI.Models;

namespace NoteAppMAUI.Data;

public class NoteAppDatabase
{
    private SQLiteAsyncConnection? _database;

    public async Task<SQLiteAsyncConnection> GetDatabaseAsync()
    {
        if (_database is not null)
            return _database;

        var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AIAgentsToDo.db3");
        _database = new SQLiteAsyncConnection(dbPath);

        await _database.CreateTableAsync<Category>();
        await _database.CreateTableAsync<TodoTask>();

        // Seed default data if empty
        var categoryCount = await _database.Table<Category>().CountAsync();
        return _database;
    }
    
    private async Task InitAsync()
    {
        if (_database != null)
            return;
        _database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
        await _database.CreateTableAsync<TodoTask>();
        await _database.CreateTableAsync<Category>();
        // Optionally seed data here if needed
    }

    public async Task<List<TodoTask>> GetItemsAsync()
    {
        await InitAsync();
        return await _database!.Table<TodoTask>().ToListAsync();
    }

    public async Task<int> SaveItemAsync(TodoTask item)
    {
        await InitAsync();
        if (item.Id != 0)
            return await _database!.UpdateAsync(item);
        else
            return await _database!.InsertAsync(item);
    }

    public async Task<int> DeleteItemAsync(TodoTask item)
    {
        await InitAsync();
        return await _database!.DeleteAsync(item);
    }

    public async Task<List<TodoTask>> RefreshDataAsync()
    {
        await InitAsync();
        return await _database!.QueryAsync<TodoTask>("SELECT * FROM TodoTask");
    }

    public async Task<TodoTask> GetItemAsync(int id)
    {
        await InitAsync();
        return await _database!.Table<TodoTask>().Where(i => i.Id == id).FirstOrDefaultAsync();
    }
}