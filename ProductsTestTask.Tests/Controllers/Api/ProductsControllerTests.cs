using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using ProductsTestTask.Controllers.Api;
using ProductsTestTask.Data;
using ProductsTestTask.Dtos;
using ProductsTestTask.Models;

namespace ProductsTestTask.Tests.Controllers.Api
{
    [TestFixture]
    public class ProductsControllerTests
    {
        private AppDbContext _context;
        private ProductsController _controller;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new AppDbContext(options);
            _controller = new ProductsController(_context);

            SeedDatabase();
        }

        [TearDown]
        public void TearDown()
        {
            _context?.Dispose();
        }

        private void SeedDatabase()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Description = "Gaming laptop", Price = 1500.00m },
                new Product { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 25.50m },
                new Product { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 75.00m },
                new Product { Id = 4, Name = "Monitor", Description = "4K monitor", Price = 350.00m },
                new Product { Id = 5, Name = "Laptop Pro", Description = "Professional laptop", Price = 2500.00m }
            };

            _context.Products.AddRange(products);
            _context.SaveChanges();
        }

        #region GetAll

        [Test]
        public async Task GetProducts_WithNoFilters_ReturnsAllProducts()
        {
            var result = await _controller.GetProductes();

            var okResult = result.Result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.StatusCode, Is.EqualTo(200));

            var products = okResult.Value as List<ProductDto>;

            Assert.That(products, Is.Not.Null);
            Assert.That(products, Has.Count.EqualTo(5));
        }

        [Test]
        public async Task GetProducts_FilterByName_ReturnsMatchingProducts()
        {
            var result = await _controller.GetProductes(name: "Laptop");

            var okResult = result.Result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);

            var products = okResult.Value as List<ProductDto>;

            Assert.That(products, Is.Not.Null);
            Assert.That(products, Has.Count.EqualTo(2));
            Assert.That(products.All(p => p.Name?.Contains("Laptop") ?? false), Is.True);
        }

        [Test]
        public async Task GetProducts_FilterByMinPrice_ReturnsProductsAboveMinPrice()
        {
            var result = await _controller.GetProductes(minPrice: 100);

            var okResult = result.Result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);

            var products = okResult.Value as List<ProductDto>;

            Assert.That(products, Is.Not.Null);
            Assert.That(products, Has.Count.EqualTo(3)); 
            Assert.That(products.All(p => p.Price >= 100), Is.True);
        }

        [Test]
        public async Task GetProducts_FilterByMaxPrice_ReturnsProductsBelowMaxPrice()
        {
            var result = await _controller.GetProductes(maxPrice: 100);

            var okResult = result.Result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);

            var products = okResult.Value as List<ProductDto>;

            Assert.That(products, Is.Not.Null);
            Assert.That(products, Has.Count.EqualTo(2)); 
            Assert.That(products.All(p => p.Price <= 100), Is.True);
        }

        [Test]
        public async Task GetProducts_FilterByPriceRange_ReturnsProductsInRange()
        {
            var result = await _controller.GetProductes(minPrice: 50, maxPrice: 400);

            var okResult = result.Result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);

            var products = okResult.Value as List<ProductDto>;

            Assert.That(products, Is.Not.Null);
            Assert.That(products, Has.Count.EqualTo(2));
            Assert.That(products.All(p => p.Price >= 50 && p.Price <= 400), Is.True);
        }

        [Test]
        public async Task GetProducts_FilterByNameAndPrice_ReturnsMatchingProducts()
        {
            var result = await _controller.GetProductes(name: "Laptop", minPrice: 2000);

            var okResult = result.Result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);

            var products = okResult.Value as List<ProductDto>;

            Assert.That(products, Is.Not.Null);
            Assert.That(products, Has.Count.EqualTo(1)); 
            Assert.That(products.First().Name, Is.EqualTo("Laptop Pro"));
        }

        [Test]
        public async Task GetProducts_NoMatchingProducts_ReturnsEmptyList()
        {
            var result = await _controller.GetProductes(name: "NonExistent");

            var okResult = result.Result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);

            var products = okResult.Value as List<ProductDto>;

            Assert.That(products, Is.Not.Null);
            Assert.That(products, Is.Empty);
        }

        #endregion

        #region Validation

        [Test]
        public async Task GetProducts_NegativeMinPrice_ReturnsBadRequest()
        {
            var result = await _controller.GetProductes(minPrice: -10);

            var badRequestResult = result.Result as BadRequestObjectResult;

            Assert.That(badRequestResult, Is.Not.Null);
            Assert.That(badRequestResult.StatusCode, Is.EqualTo(400));
        }

        [Test]
        public async Task GetProducts_NegativeMaxPrice_ReturnsBadRequest()
        {
            var result = await _controller.GetProductes(maxPrice: -10);

            var badRequestResult = result.Result as BadRequestObjectResult;

            Assert.That(badRequestResult, Is.Not.Null);
            Assert.That(badRequestResult.StatusCode, Is.EqualTo(400));
        }

        [Test]
        public async Task GetProducts_MinPriceGreaterThanMaxPrice_ReturnsBadRequest()
        {
            var result = await _controller.GetProductes(minPrice: 100, maxPrice: 50);

            var badRequestResult = result.Result as BadRequestObjectResult;

            Assert.That(badRequestResult, Is.Not.Null);
            Assert.That(badRequestResult.StatusCode, Is.EqualTo(400));
        }

        #endregion

        #region Get by Id

        [Test]
        public async Task GetProduct_ValidId_ReturnsProduct()
        {
            var result = await _controller.GetProduct(1);

            var okResult = result.Result as OkObjectResult;

            Assert.That(okResult, Is.Not.Null);
            Assert.That(okResult.StatusCode, Is.EqualTo(200));

            var product = okResult.Value as ProductDetailDto;

            Assert.That(product, Is.Not.Null);
            Assert.That(product.Id, Is.EqualTo(1));
            Assert.That(product.Name, Is.EqualTo("Laptop"));
            Assert.That(product.Description, Is.EqualTo("Gaming laptop"));
            Assert.That(product.Price, Is.EqualTo(1500.00m));
        }

        [Test]
        public async Task GetProduct_InvalidId_ReturnsNotFound()
        {
            var result = await _controller.GetProduct(999);

            var notFoundResult = result.Result as NotFoundObjectResult;

            Assert.That(notFoundResult, Is.Not.Null);
            Assert.That(notFoundResult.StatusCode, Is.EqualTo(404));
        }

        [Test]
        public async Task GetProduct_NegativeId_ReturnsBadRequest()
        {
            var result = await _controller.GetProduct(-1);

            var badRequestResult = result.Result as BadRequestObjectResult;

            Assert.That(badRequestResult, Is.Not.Null);
            Assert.That(badRequestResult.StatusCode, Is.EqualTo(400));
        }

        [Test]
        public async Task GetProduct_ZeroId_ReturnsBadRequest()
        {
            var result = await _controller.GetProduct(0);

            var badRequestResult = result.Result as BadRequestObjectResult;

            Assert.That(badRequestResult, Is.Not.Null);
            Assert.That(badRequestResult.StatusCode, Is.EqualTo(400));
        }

        #endregion
    }
}
