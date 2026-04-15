using cleaningcompany.Models;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tmds.DBus.Protocol;

namespace cleaningcompany.ViewModels
{
    public class RegVM : ViewModelBase
    {
        private User _newuser;

        public User Newuser
        { 
            get => _newuser; 
            set => this.RaiseAndSetIfChanged(ref _newuser, value); 
        }

        public RegVM()
        {
            _newuser = new User();
        }

        public async Task RegUser()
        {
            ButtonResult result = await MessageBoxManager.GetMessageBoxStandard("Вы уверенны?", "Подтвертить регистрацию", ButtonEnum.YesNo).ShowAsync();
            if (result == ButtonResult.Yes)
            {
                if (Newuser.Id == 0)
             {
                MainWindowViewModel.connection.Users.Add(Newuser);
             }
             MainWindowViewModel.connection.SaveChanges();
             MainWindowViewModel.Instance.Page = new Auth();
                ButtonResult result1 = await MessageBoxManager.GetMessageBoxStandard("Успешная регистрация", "Приятной работы", ButtonEnum.Ok).ShowAsync();
            }
            else { }
        }
    }
}
