using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Project5Night.WebApi.Context;
using Project5Night.WebApi.Dtos;
using Project5Night.WebApi.Entities;

namespace Project5Night.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApiContext _context;
        public ProductsController(ApiContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult CreateProduct(CreateProductDto createProductDto)
        {
            var p = new Product()
            {
                CategoryId = createProductDto.CategoryId,
                ProductName = createProductDto.ProductName,
                ProductPrice = createProductDto.ProductPrice,
                ProductStock = createProductDto.ProductStock
            };
            _context.Products.Add(p);
            _context.SaveChanges();
            return Ok("Ekleme başarılı");
        }

        [HttpGet]
        public IActionResult ProductList()
        {
            var values = _context.Products.Include(x => x.Category)
                        .Select(x => new ResultProductDto
                        {
                            ProductId = x.ProductId,
                            ProductName = x.ProductName,
                            ProductStock = x.ProductStock,
                            ProductPrice = x.ProductPrice,
                            CategoryName = x.Category.CategoryName
                        })
                        .ToList();
            return Ok(values);
        }
    }
}
