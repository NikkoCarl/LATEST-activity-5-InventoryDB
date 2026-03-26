using InventoryDB.Models;
using InventoryDB.Repositories;
using System;

namespace InventoryDB.Services
{
    public class OrderService
    {
        private readonly ICustomerRepository _customerRepo;
        private readonly IProductRepository _productRepo;
        private readonly IOrderRepository _orderRepo;

        public OrderService(ICustomerRepository customerRepo, IProductRepository productRepo, IOrderRepository orderRepo)
        {
            _customerRepo = customerRepo;
            _productRepo = productRepo;
            _orderRepo = orderRepo;
        }

        public void PlaceOrder(int customerId, int productId, int quantity)
        {
            var customer = _customerRepo.GetById(customerId);
            if (customer == null)
                throw new Exception("Customer does not exist");

            if (!customer.IsActive)
                throw new Exception("Customer is inactive");

            var product = _productRepo.GetById(productId);
            if (product.Stock <= 0)
                throw new Exception("Out of stock");

            if (product.Stock < quantity)
                throw new Exception("Insufficient stock");

            decimal totalAmount = product.Price * quantity;
            product.Stock -= quantity;
            _productRepo.Update(product);

            var order = new Order
            {
                CustomerId = customerId,
                TotalAmount = totalAmount
            };

            var orderItem = new OrderItem
            {
                ProductId = productId,
                Quantity = quantity,
                UnitPrice = product.Price
            };

     

            _orderRepo.Add(order);
        }
    }
}