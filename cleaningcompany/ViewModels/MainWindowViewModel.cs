using Avalonia.Controls;
using cleaningcompany.Models;
using ReactiveUI;

namespace cleaningcompany.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        public static PostgresContext connection = new PostgresContext();

        public static MainWindowViewModel Instance;

        public int iduser;
        public MainWindowViewModel()
        {
            Instance = this;
        }

        public UserControl _page = new Auth();

        public UserControl Page
        {
            get { return _page; }
            set { this.RaiseAndSetIfChanged(ref _page, value); }
        }

        public int Iduser { get => iduser; set => iduser = value; }
    }
}

