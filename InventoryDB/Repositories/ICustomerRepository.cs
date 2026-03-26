using InventoryDB.Models;

namespace InventoryDB.Repositories
{
    public interface ICustomerRepository
    {
        Customer GetById(int id);
    }
}