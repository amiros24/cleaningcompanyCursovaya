using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using cleaningcompany.ViewModels;

namespace cleaningcompany
{
    public partial class CreateOrder : UserControl
    {
        public CreateOrder()
        {
            InitializeComponent();
        }

        public CreateOrder(int userId)
        {
            InitializeComponent();
            DataContext = new CreateOrderVM(userId);
        }
    }
}