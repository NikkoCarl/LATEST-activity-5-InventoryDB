using Xunit;
using Moq;
using InventoryDB.Models;
using InventoryDB.Repositories;
using InventoryDB.Services;
using System;

namespace InventoryDB.Tests
{
    public class OrderServiceTests
    {
        [Fact]
        public void PlaceOrder_ShouldThrow_WhenCustomerInactive()
        {
            var customerRepo = new Mock<ICustomerRepository>();
            var productRepo = new Mock<IProductRepository>();
            var orderRepo = new Mock<IOrderRepository>();

            customerRepo.Setup(x => x.GetById(1))
                .Returns(new Customer { Id = 1, IsActive = false });

            var service = new OrderService(customerRepo.Object, productRepo.Object, orderRepo.Object);

            Assert.Throws<Exception>(() => service.PlaceOrder(1, 1, 1));
        }

        [Fact]
        public void PlaceOrder_ShouldReduceStock()
        {
            var customerRepo = new Mock<ICustomerRepository>();
            var productRepo = new Mock<IProductRepository>();
            var orderRepo = new Mock<IOrderRepository>();

            customerRepo.Setup(x => x.GetById(1))
                .Returns(new Customer { Id = 1, IsActive = true });

            var product = new Product { Id = 1, Price = 100, Stock = 10 };
            productRepo.Setup(x => x.GetById(1)).Returns(product);

            var service = new OrderService(customerRepo.Object, productRepo.Object, orderRepo.Object);

            service.PlaceOrder(1, 1, 2);

            Assert.Equal(8, product.Stock);
        }

        [Fact]
        public void PlaceOrder_ShouldThrow_WhenStockZero()
        {
            var customerRepo = new Mock<ICustomerRepository>();
            var productRepo = new Mock<IProductRepository>();
            var orderRepo = new Mock<IOrderRepository>();

            customerRepo.Setup(x => x.GetById(1))
                .Returns(new Customer { Id = 1, IsActive = true });

            productRepo.Setup(x => x.GetById(1))
                .Returns(new Product { Id = 1, Stock = 0 });

            var service = new OrderService(customerRepo.Object, productRepo.Object, orderRepo.Object);

            Assert.Throws<Exception>(() => service.PlaceOrder(1, 1, 1));
        }

        [Fact]
        public void PlaceOrder_ShouldCalculateTotalAmount()
        {
            var customerRepo = new Mock<ICustomerRepository>();
            var productRepo = new Mock<IProductRepository>();
            var orderRepo = new Mock<IOrderRepository>();

            customerRepo.Setup(x => x.GetById(1))
                .Returns(new Customer { Id = 1, IsActive = true });

            productRepo.Setup(x => x.GetById(1))
                .Returns(new Product { Id = 1, Price = 50, Stock = 10 });

            Order savedOrder = null;
            orderRepo.Setup(x => x.Add(It.IsAny<Order>()))
                .Callback<Order>(o => savedOrder = o);

            var service = new OrderService(customerRepo.Object, productRepo.Object, orderRepo.Object);

            service.PlaceOrder(1, 1, 2);

            Assert.Equal(100, savedOrder.TotalAmount);
        }
    }
}