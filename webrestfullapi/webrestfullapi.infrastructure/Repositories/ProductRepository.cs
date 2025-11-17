using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using webrestfullapi.domain.Enitities;
using webrestfullapi.domain.Interfaces;

namespace webrestfullapi.infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {

        private readonly ApiDbContext _db;

        public ProductRepository(ApiDbContext db)
        {
            this._db = db;
        }

        public async Task<Product> AddProduct(Product product)
        {
            this._db.Products.Add(product);
            await this._db.SaveChangesAsync();
            return product;
        }

        public async Task<bool> DeleteProduct(int ProductId)
        {
            var product = await this._db.Products.FirstOrDefaultAsync(x => x.ProductId == ProductId);
            if (product != null)
            {
                this._db.Products.Remove(product);
                return await this._db.SaveChangesAsync() > 0;
            }
            return false;
        }

        public async Task<IEnumerable<Product>> GetAllProducts()
        {
            return await this._db.Products.ToListAsync();
        }

        public async Task<Product?> GetProductById(int ProductId)
        {
            var product = await this._db.Products.FirstOrDefaultAsync(x => x.ProductId == ProductId);
            return product;
        }

        public async Task<Product> UpdateProduct(int ProductId, Product product)
        {
            var prod = await this._db.Products.FirstOrDefaultAsync(x => x.ProductId == ProductId);
            if (prod != null)
            {
                prod.Description = product.Description;
                prod.UnitPrice = product.UnitPrice;
                prod.Discount = product.Discount;
                prod.Tax = product.Tax;
                await this._db.SaveChangesAsync();
            }

            return product;

        }
    }
}
