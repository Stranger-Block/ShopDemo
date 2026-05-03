using ShopDemo.Application.Interfaces;
using ShopDemo.Domain.Entities;
using ShopDemo.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopDemo.Infrastructure.Repositories
{
    public class ProductRepositorie : IProductRepositorie
    {
        private readonly AppDbContext _context;

        public ProductRepositorie(AppDbContext context)
        {
            _context = context;
        }

        public Task<Product> AddProductAsync(Product product)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteProductAsync(Product product)
        {
            throw new NotImplementedException();
        }

        public Task<List<Product>> GetAllProductsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Product?> GetProductByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Product?> UpdateProductAsync(Product product)
        {
            throw new NotImplementedException();
        }
    }
}
