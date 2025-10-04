using NoteAppMAUI.Data;
using NoteAppMAUI.Models;
using System.Collections.ObjectModel;
using System.Windows.Input;
namespace NoteAppMAUI.ViewModels;
using Microsoft.Maui.Controls;


public class MainViewModel : BaseViewModel
{
    private ObservableCollection<TodoTask> _TodoTasks;
    public ObservableCollection<TodoTask> TodoTasks
    {
        get => _TodoTasks;
        set { _TodoTasks = value; OnPropertyChanged(); }
    }
    
    public ICommand AddCommand { get; }
    public ICommand DeleteCommand { get; }
    
    private readonly NoteAppDatabase _noteAppDatabase;

    public MainViewModel(NoteAppDatabase noteAppDatabase)
    {
        _noteAppDatabase = noteAppDatabase;
        AddCommand = new Command(async () => await AddItem());
        DeleteCommand = new Command<TodoTask>(async (item) => await DeleteItem(item));
        LoadItems();
    }
    
    private async void LoadItems()
    {
        var items = await _noteAppDatabase.GetItemsAsync();
        TodoTasks = new ObservableCollection<TodoTask>(items);
    }

    private async Task AddItem()
    {
        var newItem = new TodoTask { /* set properties as needed */ };
        await _noteAppDatabase.SaveItemAsync(newItem);
        LoadItems();
    }

    private async Task DeleteItem(TodoTask item)
    {
        if (item == null) return;
        // Implement DeleteAsync in NoteAppDatabase if not present
        await _noteAppDatabase.DeleteItemAsync(item);
        LoadItems();
    }
}