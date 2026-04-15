using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using cleaningcompany.Models;
using cleaningcompany.ViewModels;

namespace cleaningcompany;

public partial class Show : UserControl
{
    public Show(int id)
    {
        InitializeComponent();
        DataContext = new ShowVM(id);
    }
}