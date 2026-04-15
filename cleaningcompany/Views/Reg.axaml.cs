using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using cleaningcompany.ViewModels;

namespace cleaningcompany;

public partial class Reg : UserControl
{
    public Reg()
    {
        InitializeComponent();
        DataContext = new RegVM();
    }
}