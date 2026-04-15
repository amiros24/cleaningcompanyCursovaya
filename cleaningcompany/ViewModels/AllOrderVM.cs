using cleaningcompany.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System.Linq;

namespace cleaningcompany.ViewModels
{
    public class AllOrderVM
    {
        private List<Order> _orders;
        int userId = MainWindowViewModel.Instance.Iduser;

        public AllOrderVM()
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            Orders = MainWindowViewModel.connection.Orders
                .Include(x => x.OrderProducts)
                .ThenInclude(op => op.Product)
                .Include(x => x.Service)
                .OrderByDescending(x => x.OrderDate)
                .ToList();
        }

        public List<Order> Orders { get => _orders; set => _orders = value; }

        public void Back()
        {
            MainWindowViewModel.Instance.Page = new Show(userId);
        }

        public async void DeleteOrder(Order order)
        {
            if (order == null) return;

            var box = MessageBoxManager
                .GetMessageBoxStandard(
                    "Подтверждение удаления",
                    $"Вы уверены, что хотите удалить заказ №{order.Id}?",
                    ButtonEnum.YesNo,
                    Icon.Warning);

            var result = await box.ShowAsync();

            if (result == ButtonResult.Yes)
            {
                try
                {
                    MainWindowViewModel.connection.OrderProducts.RemoveRange(order.OrderProducts);
                    MainWindowViewModel.connection.Orders.Remove(order);
                    MainWindowViewModel.connection.SaveChanges();
                    MainWindowViewModel.Instance.Page = new AllOrder();
                    LoadOrders();
                }
                catch (System.Exception ex)
                {
                    var errorBox = MessageBoxManager
                        .GetMessageBoxStandard(
                            "Ошибка",
                            $"Не удалось удалить заказ: {ex.Message}",
                            ButtonEnum.Ok,
                            Icon.Error);
                    await errorBox.ShowAsync();
                }
            }
        }
    }
}