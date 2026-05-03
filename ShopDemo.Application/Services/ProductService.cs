using ShopDemo.Application.DTOs;
using ShopDemo.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopDemo.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepositorie _productRepositorie;

        public ProductService(IProductRepositorie productRepositorie)
        {
            _productRepositorie = productRepositorie;
        }

        public Task<ProductDto> AddProductAsync(AddProductDto product)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteProductAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<List<ProductDto>> GetAllProductsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<ProductDto?> GetProductByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto product)
        {
            throw new NotImplementedException();
        }
    }
}
