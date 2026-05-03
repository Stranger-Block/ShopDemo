using ShopDemo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopDemo.Application.Interfaces
{
    public interface IProductRepositorie
    {
        Task<List<Product>> GetAllProductsAsync();
        Task<Product?> GetProductByIdAsync(int id);
        Task<Product> AddProductAsync(Product product);
        Task<Product?> UpdateProductAsync(Product product);
        Task<bool> DeleteProductAsync(Product product);
    }
}
