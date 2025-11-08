using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductsTestTask.Data;
using ProductsTestTask.Dtos;

namespace ProductsTestTask.Controllers.Api
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }


        /// <summary>
        /// Получить список продуктов по фильтру
        /// </summary>
        /// <param name="name">Имя</param>
        /// <param name="minPrice">Минимальная цена</param>
        /// <param name="maxPrice">Максимальная цена</param>
        /// <returns>Список продуктов с краткой информацией</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProductes(
                [FromQuery] string? name = null,
                [FromQuery] decimal? minPrice = null,
                [FromQuery] decimal? maxPrice = null
            ) 
        {
            var validarionError = ValidateFilterParameters(minPrice, maxPrice);
            if (validarionError != null)
                return validarionError;

            var products = await GetFilteredProducts(name, minPrice, maxPrice);

            return Ok(products);
        }

        /// <summary>
        /// Получить подробную информацию о продукте по id
        /// </summary>
        /// <param name="id">Id продукта</param>
        /// <returns>Полная информация о продукте (id, название, описание, цена)</returns>
        /// <remarks></remarks>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductDetailDto>> GetProduct (int id) 
        {
            if (id <= 0)
                return BadRequest(new { error = "id должен быть положительным числом" });
            
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound(new { error = $"Продукт с id {id} не найден" });

            var dto = new ProductDetailDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price
            };

            return Ok(dto);
        }


        private ActionResult? ValidateFilterParameters(decimal? minPrice, decimal? maxPrice)
        {
            if (minPrice.HasValue && minPrice < 0)
                return BadRequest(new { error = "mixPrice не может быть отрицательным" });
            if (maxPrice.HasValue && maxPrice < 0)
                return BadRequest(new { error = "maxPrice не может быть отрицательным" });
            if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
                return BadRequest(new { error = "minPrice не может быть больше maxPrice" });

            return null;
        }


        private async Task<IEnumerable<ProductDto>> GetFilteredProducts(string? name, decimal? minPrice, decimal? maxPrice)
        {
            var query = _context.Products.AsQueryable();

            if (!string.IsNullOrEmpty(name))
                query = query.Where(p => p.Name.ToLower().Contains(name.ToLower()));

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            return await query
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price
                })
                .ToListAsync();

        }
    }
}
