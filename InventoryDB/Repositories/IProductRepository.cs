using InventoryDB.Models;

namespace InventoryDB.Repositories
{
    public interface IProductRepository
    {
        Product GetById(int id);
        void Update(Product product);
    }
}