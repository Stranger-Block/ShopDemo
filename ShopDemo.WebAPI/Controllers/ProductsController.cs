using Microsoft.AspNetCore.Mvc;
using ShopDemo.Application.DTOs;
using ShopDemo.Application.Interfaces;
using ShopDemo.Domain.Entities;

namespace ShopDemo.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
    }
}
