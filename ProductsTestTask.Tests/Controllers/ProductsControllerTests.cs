using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures; 
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using ProductsTestTask.Controllers;
using ProductsTestTask.Data;
using ProductsTestTask.Models;
using System.ComponentModel.DataAnnotations;

namespace ProductsTestTask.Tests.Controllers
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

            var httpContext = new DefaultHttpContext();

            _controller.TempData = new TempDataDictionary(
                httpContext,
                new Mock<ITempDataProvider>().Object
            );

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            };

            SeedDatabase();
        }

        [TearDown]
        public void TearDown()
        {
            _context?.Dispose();
            _controller?.Dispose();
        }
        private void SeedDatabase()
        {
            var products = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Description = "Gaming laptop", Price = 1500.00m },
                new Product { Id = 2, Name = "Mouse", Description = "Wireless mouse", Price = 25.50m },
                new Product { Id = 3, Name = "Keyboard", Description = "Mechanical keyboard", Price = 75.00m }
            };

            _context.Products.AddRange(products);
            _context.SaveChanges();
        }

        private void ValidateModel(object model)
        {
            var context = new ValidationContext(model);
            var results = new List<ValidationResult>();
            Validator.TryValidateObject(model, context, results, true);

            foreach (var error in results)
            {
                _controller.ModelState.AddModelError(string.Empty, error.ErrorMessage ?? "Unknown error");
            }
        }

        #region Index

        [Test]
        public async Task Index_ReturnsViewWithAllProducts()
        {
            var result = await _controller.Index();

            var viewResult = result as ViewResult;

            Assert.That(viewResult, Is.Not.Null);

            var products = viewResult.Model as List<Product>;

            Assert.That(products, Is.Not.Null);
            Assert.That(products, Has.Count.EqualTo(3));
        }

        [Test]
        public async Task Index_ProductsAreOrderedById()
        {
            var result = await _controller.Index();

            var viewResult = result as ViewResult;
            var products = viewResult!.Model as List<Product>;

            Assert.That(products![0].Id, Is.EqualTo(1));
            Assert.That(products[1].Id, Is.EqualTo(2));
            Assert.That(products[2].Id, Is.EqualTo(3));
        }

        [Test]
        public async Task Index_OnException_ReturnsEmptyList()
        {
            _context.Dispose();

            var result = await _controller.Index();

            var viewResult = result as ViewResult;

            Assert.That(viewResult, Is.Not.Null);

            var products = viewResult.Model as List<Product>;

            Assert.That(products, Has.Count.EqualTo(0));
        }

        #endregion

        #region Create Get

        [Test]
        public void Create_Get_ReturnsView()
        {
            var result = _controller.Create();

            Assert.That(result, Is.InstanceOf<ViewResult>());
        }

        #endregion

        #region Create Post

        [Test]
        public async Task Create_Post_ValidProduct_CreatesAndRedirects()
        {
            var product = new Product { Name = "Monitor", Description = "4K monitor", Price = 350.00m };

            _controller.ModelState.Clear();
            ValidateModel(product); 

            var result = await _controller.Create(product);

            var redirectResult = result as RedirectToActionResult;

            Assert.That(redirectResult, Is.Not.Null);
            Assert.That(redirectResult.ActionName, Is.EqualTo("Index"));

            var savedProduct = await _context.Products.FirstOrDefaultAsync(p => p.Name == "Monitor");

            Assert.That(savedProduct, Is.Not.Null);
            Assert.That(savedProduct.Price, Is.EqualTo(350.00m));
        }

        [Test]
        public async Task Create_Post_InvalidModel_ReturnsViewWithModel()
        {
            var product = new Product { Name = "", Price = 100 };
            _controller.ModelState.Clear();
            ValidateModel(product);  

            var result = await _controller.Create(product);

            var viewResult = result as ViewResult;

            Assert.That(viewResult, Is.Not.Null);
            Assert.That(viewResult.Model, Is.EqualTo(product));
        }

        [Test]
        public async Task Create_Post_SetProductIdToZero()
        {
            var product = new Product { Id = 999, Name = "Product", Price = 100 };

            await _controller.Create(product);

            var savedProduct = await _context.Products.FirstOrDefaultAsync(p => p.Name == "Product");

            Assert.That(savedProduct!.Id, Is.Not.EqualTo(999));
        }

        #endregion

        #region Edit Get

        [Test]
        public async Task Edit_Get_ValidId_ReturnsViewWithProduct()
        {
            var result = await _controller.Edit(1);

            var viewResult = result as ViewResult;

            Assert.That(viewResult, Is.Not.Null);

            var product = viewResult.Model as Product;

            Assert.That(product, Is.Not.Null);
            Assert.That(product.Id, Is.EqualTo(1));
        }

        [Test]
        public async Task Edit_Get_InvalidId_ReturnsBadRequest()
        {
            var result = await _controller.Edit(null);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Edit_Get_ZeroId_ReturnsBadRequest()
        {
            var result = await _controller.Edit(0);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Edit_Get_NegativeId_ReturnsBadRequest()
        {
            var result = await _controller.Edit(-1);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Edit_Get_NonExistentId_ReturnsNotFound()
        {
            var result = await _controller.Edit(999);

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }
        #endregion

        #region Edit Post

        [Test]
        public async Task Edit_Post_ValidProduct_UpdatesAndRedirects()
        {
            var product = new Product { Id = 1, Name = "Updated Laptop", Description = "Updated", Price = 2000.00m };

            _controller.ModelState.Clear();
            ValidateModel(product); 

            var result = await _controller.Edit(1, product);

            var redirectResult = result as RedirectToActionResult;

            Assert.That(redirectResult, Is.Not.Null);
            Assert.That(redirectResult.ActionName, Is.EqualTo("Index"));

            var updatedProduct = await _context.Products.FindAsync(1);

            Assert.That(updatedProduct!.Name, Is.EqualTo("Updated Laptop"));
        }

        [Test]
        public async Task Edit_Post_IdMismatch_ReturnsBadRequest()
        {
            var product = new Product { Id = 2, Name = "Product", Price = 100 };
                
            var result = await _controller.Edit(1, product);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Edit_Post_InvalidModel_ReturnsViewWithModel()
        {
            var product = new Product { Id = 1, Name = "", Price = 100 };
            _controller.ModelState.AddModelError("Name", "Поле обязательно");

            var result = await _controller.Edit(1, product);

            var viewResult = result as ViewResult;

            Assert.That(viewResult, Is.Not.Null);
            Assert.That(viewResult.Model, Is.EqualTo(product));
        }

        [Test]
        public async Task Edit_Post_NonExistentProduct_ReturnsNotFound()
        {
            var product = new Product { Id = 999, Name = "Product", Price = 100 };

            var result = await _controller.Edit(999, product);

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        #endregion

        #region Delete

        [Test]
        public async Task Delete_ValidId_DeletesAndRedirects()
        {
            var result = await _controller.Delete(1);

            var redirectResult = result as RedirectToActionResult;

            Assert.That(redirectResult, Is.Not.Null);
            Assert.That(redirectResult.ActionName, Is.EqualTo("Index"));

            var deletedProduct = await _context.Products.FindAsync(1);

            Assert.That(deletedProduct, Is.Null);
        }

        [Test]
        public async Task Delete_InvalidId_ReturnsBadRequest()
        {
            var result = await _controller.Delete(null);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Delete_ZeroId_ReturnsBadRequest()
        {
            var result = await _controller.Delete(0);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Delete_NegativeId_ReturnsBadRequest()
        {
            var result = await _controller.Delete(-1);

            Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        }

        [Test]
        public async Task Delete_NonExistentId_ReturnsNotFound()
        {
            var result = await _controller.Delete(999);

            Assert.That(result, Is.InstanceOf<NotFoundObjectResult>());
        }

        [Test]
        public async Task Delete_OnException_RedirectsWithErrorMessage()
        {
            _context.Dispose(); 

            var result = await _controller.Delete(1);

            var redirectResult = result as RedirectToActionResult;

            Assert.That(redirectResult, Is.Not.Null);
            Assert.That(redirectResult.ActionName, Is.EqualTo("Index"));
        }

        #endregion
    }
}
