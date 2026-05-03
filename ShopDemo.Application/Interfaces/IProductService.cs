using ShopDemo.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopDemo.Application.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<ProductDto> AddProductAsync(AddProductDto product);
        Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto product);
        Task<bool> DeleteProductAsync(int id);
    }
}
