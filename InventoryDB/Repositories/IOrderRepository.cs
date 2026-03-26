using InventoryDB.Models;

namespace InventoryDB.Repositories
{
    public interface IOrderRepository
    {
        void Add(Order order);
    }
}