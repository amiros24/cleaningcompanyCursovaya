using cleaningcompany.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cleaningcompany.ViewModels
{
    public class OrderUserVM
    {
        private List<Order> _orders;
        int userId = MainWindowViewModel.Instance.Iduser;

        public OrderUserVM()
        {
            Orders = MainWindowViewModel.connection.Orders.Include(x => x.OrderProducts).ThenInclude(op => op.Product).Include(x => x.Service).Where(x => x.ClientId == userId).OrderByDescending(x => x.OrderDate).ToList();
        }

        public List<Order> Orders { get => _orders; set => _orders = value; }

        public void Back()
        {
            MainWindowViewModel.Instance.Page = new Show(userId);
        }
    }
}
