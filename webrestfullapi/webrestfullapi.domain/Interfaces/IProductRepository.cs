using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using webrestfullapi.domain.Enitities;

namespace webrestfullapi.domain.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllProducts();
        Task<Product?> GetProductById(int ProductId);
        Task<Product> AddProduct(Product product);
        Task<Product> UpdateProduct(int ProductId, Product product);
        Task<bool> DeleteProduct(int ProductId);
    }
}
