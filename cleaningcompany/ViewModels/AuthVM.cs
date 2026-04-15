using cleaningcompany.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cleaningcompany.ViewModels
{
    public class AuthVM : ViewModelBase
    {
        string _login = "";
        string _password = "";

        public string Login { get => _login; set => _login = value; }
        public string Password { get => _password; set => _password = value; }

        public void AuthUser()
        {
            User user = MainWindowViewModel.connection.Users.FirstOrDefault(x => x.Username == _login && x.Password == _password);
            if (user != null)
            {
                MainWindowViewModel.Instance.Iduser = user.Id;
                MainWindowViewModel.Instance.Page = new Show(user.Id);
            }
        }

        public void RegUser()
        {
            MainWindowViewModel.Instance.Page = new Reg();
        }
    }
}
