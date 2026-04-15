using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using cleaningcompany.ViewModels;

namespace cleaningcompany;

public partial class Auth : UserControl
{
    public Auth()
    {
        InitializeComponent();
        DataContext = new AuthVM();
    }
}