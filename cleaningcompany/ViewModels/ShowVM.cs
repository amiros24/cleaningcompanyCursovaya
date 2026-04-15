using cleaningcompany.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cleaningcompany.ViewModels
{
    public class ShowVM : ViewModelBase
    {
        private bool isVisibleAdmin;
        private List<Product> _product;
        private int userId;

        public List<Product> Product { get => _product; set => _product = value; }
        public bool IsVisibleAdmin { get => isVisibleAdmin; set => this.RaiseAndSetIfChanged(ref isVisibleAdmin, value); }

        public ShowVM(int id)
        {
            userId = id;
            Product = MainWindowViewModel.connection.Products.ToList();
            User user = MainWindowViewModel.connection.Users.FirstOrDefault(x => x.Id == id);
            if (user.RoleId == 2)
            {
                IsVisibleAdmin = true;
            }
        }

        public void AllOrder()
        {
            MainWindowViewModel.Instance.Page = new AllOrder();
        }

        public void OrderUser()
        {
            MainWindowViewModel.Instance.Page = new OrdersUser();
        }

        public void CreateOrder()
        {
            MainWindowViewModel.Instance.Page = new CreateOrder(userId);
        }
    }
}