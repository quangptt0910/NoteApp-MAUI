using NoteAppMAUI.ViewModels;
using NoteAppMAUI.Data;

namespace NoteAppMAUI;
public partial class MainPage : ContentPage
{

    public MainPage(MainViewModel model)

    {
        InitializeComponent();
        BindingContext = model;
    }

}