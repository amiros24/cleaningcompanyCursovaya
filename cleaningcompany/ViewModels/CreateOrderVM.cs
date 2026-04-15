using cleaningcompany.Models;
using Microsoft.EntityFrameworkCore;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace cleaningcompany.ViewModels
{
    public class CreateOrderVM : ViewModelBase
    {
        private int userId;
        private List<Service> _services;
        private List<Product> _products;
        private Service _selectedService;
        private ObservableCollection<CartItem> _cartItems;
        private string _address;
        private decimal _totalPrice;

        public List<Service> Services { get => _services; set => _services = value; }
        public List<Product> Products { get => _products; set => _products = value; }
        
        public Service SelectedService
        {
            get => _selectedService;
            set 
            { 
                this.RaiseAndSetIfChanged(ref _selectedService, value);
                UpdateTotalPrice();
            }
        }

        public ObservableCollection<CartItem> CartItems
        {
            get => _cartItems;
            set => this.RaiseAndSetIfChanged(ref _cartItems, value);
        }

        public string Address
        {
            get => _address;
            set => this.RaiseAndSetIfChanged(ref _address, value);
        }

        public decimal TotalPrice
        {
            get => _totalPrice;
            set => this.RaiseAndSetIfChanged(ref _totalPrice, value);
        }

        public CreateOrderVM(int id)
        {
            userId = id;
            LoadData();
            CartItems = new ObservableCollection<CartItem>();
        }

        private void LoadData()
        {
            Services = MainWindowViewModel.connection.Services.ToList();
            Products = MainWindowViewModel.connection.Products.ToList();
        }

        public void AddToCart(Product product)
        {
            if (product == null) return;

            var existingItem = CartItems.FirstOrDefault(x => x.Product.Id == product.Id);
            if (existingItem != null)
            {
                existingItem.Quantity += 1;
            }
            else
            {
                CartItems.Add(new CartItem { Product = product, Quantity = 1 });
            }
            UpdateTotalPrice();
        }

        public void RemoveFromCart(CartItem item)
        {
            CartItems.Remove(item);
            UpdateTotalPrice();
        }

        public void DecreaseQuantity(CartItem item)
        {
            if (item.Quantity > 1)
            {
                item.Quantity -= 1;
                UpdateTotalPrice();
            }
            else
            {
                RemoveFromCart(item);
            }
        }

        public void IncreaseQuantity(CartItem item)
        {
            item.Quantity += 1;
            UpdateTotalPrice();
        }

        private void UpdateTotalPrice()
        {
            TotalPrice = CartItems.Sum(x => x.ProductTotal) + (SelectedService?.Price ?? 0);
        }

        public async void ConfirmOrder()
        {
            if (SelectedService == null)
            {
                await ShowError("Пожалуйста, выберите услугу");
                return;
            }

            if (string.IsNullOrWhiteSpace(Address))
            {
                await ShowError("Пожалуйста, введите адрес");
                return;
            }

            var result = await MessageBoxManager
                .GetMessageBoxStandard("Подтверждение заказа",
                    $"Вы уверены, что хотите создать заказ?\nУслуга: {SelectedService.Name}\nСумма: {TotalPrice:C}",
                    ButtonEnum.YesNo,
                    Icon.Question)
                .ShowAsync();

            if (result == ButtonResult.Yes)
            {
                try
                {
                    var order = new Order
                    {
                        ClientId = userId,
                        ServiceId = SelectedService.Id,
                        OrderDate = DateOnly.FromDateTime(DateTime.Now),
                        Address = Address,
                        TotalPrice = TotalPrice,
                        Status = "В обработке"
                    };

                    MainWindowViewModel.connection.Orders.Add(order);
                    MainWindowViewModel.connection.SaveChanges();

                    foreach (var item in CartItems)
                    {
                        var orderProduct = new OrderProduct
                        {
                            OrderId = order.Id,
                            ProductId = item.Product.Id,
                            Quantity = item.Quantity
                        };
                        MainWindowViewModel.connection.OrderProducts.Add(orderProduct);
                    }

                    MainWindowViewModel.connection.SaveChanges();

                    await MessageBoxManager
                        .GetMessageBoxStandard("Успех",
                            $"Заказ №{order.Id} успешно создан!",
                            ButtonEnum.Ok,
                            Icon.Success)
                        .ShowAsync();

                    MainWindowViewModel.Instance.Page = new Show(userId);
                }
                catch (Exception ex)
                {
                    await ShowError($"Ошибка при создании заказа: {ex.Message}");
                }
            }
        }

        public void Back()
        {
            MainWindowViewModel.Instance.Page = new Show(userId);
        }

        private async Task ShowError(string message)
        {
            await MessageBoxManager
                .GetMessageBoxStandard("Ошибка", message, ButtonEnum.Ok, Icon.Error)
                .ShowAsync();
        }
    }

    public class CartItem : ViewModelBase
    {
        private Product _product;
        private int _quantity;
        private decimal _productTotal;

        public Product Product
        {
            get => _product;
            set => this.RaiseAndSetIfChanged(ref _product, value);
        }

        public int Quantity
        {
            get => _quantity;
            set 
            { 
                this.RaiseAndSetIfChanged(ref _quantity, value);
                ProductTotal = (Product?.Price ?? 0) * value;
            }
        }

        public decimal ProductTotal
        {
            get => _productTotal;
            set => this.RaiseAndSetIfChanged(ref _productTotal, value);
        }

        public CartItem()
        {
            Quantity = 1;
            ProductTotal = 0;
        }
    }
}