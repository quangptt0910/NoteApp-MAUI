using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Android.Provider;
using NoteAppMAUI.Models;

namespace NoteAppMAUI.Data;

public class NoteAppDatabase
{
    private SQLiteAsyncConnection _database;
    
    public async Task<SQLiteAsyncConnection> GetDatabaseAsync()
    {
        if (_database is not null)
            return _database;

        var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AIAgentsToDo.db3");
        _database = new SQLiteAsyncConnection(dbPath);

        await _database.CreateTableAsync<Category>();
        await _database.CreateTableAsync<ToDoTask>();

        // Seed default data if empty
        var categoryCount = await _database.Table<Category>().CountAsync();
        if (categoryCount == 0)
        {
            await SeedDefaultDataAsync();
        }

        return _database;
    }
    
    public NoteAppDatabase()
    {
        Database = new SQLiteAsyncConnection(Constants.DatabasePath, Constants.Flags);
        Database.CreateTableAsync<Models.TodoTask>().Wait();
        Database.CreateTableAsync<Models.Category>().Wait();
    }
    
    public Task<List<TodoTask>> GetItemsAsync()
    {
        return Database.Table<TodoTask>().ToListAsync();
    }

    public Task<int> SaveItemAsync(TodoTask item)
    {
        if (item.Id != 0)
            return Database.UpdateAsync(item);
        else
            return Database.InsertAsync(item);
    }

    public Task<int> DeleteItemAsync(TodoTask item)
    {
        return Database.DeleteAsync(item);
    }
    
    public Task<List<TodoTask>> RefreshDataAsync()
    {
        return Database.QueryAsync<TodoTask>("SELECT * FROM TodoTask");
    }

    public Task<TodoTask> GetItemAsync(int id)
    {
        return Database.Table<TodoTask>().Where(i => i.Id == id).FirstOrDefaultAsync();
    }
    
}