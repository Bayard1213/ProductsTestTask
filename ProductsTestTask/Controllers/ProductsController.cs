using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductsTestTask.Data;
using ProductsTestTask.Models;

namespace ProductsTestTask.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить список всех продуктов
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Index()
        {
            try
            {
                var products = await _context.Products
                    .OrderBy(p => p.Id)
                    .ToListAsync();

                return View(products);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Ошибка при загрузке продуктов: {ex.Message}");
                return View(new List<Product>());
            }
        }

        /// <summary>
        /// Отобразить форму создания нового продукта
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        /// <summary>
        /// Сохранить новый продукт
        /// </summary>
        /// <param name="product"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    product.Id = 0;

                    _context.Add(product);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = $"Продукт '{product.Name}' успешно создан!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, $"Ошибка при сохранении: {ex.Message}");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Неожиданная ошибка: {ex.Message}");
                }
            }

            return View(product);
        }

        /// <summary>
        /// Отобразить форму редактирования продукта
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || id <= 0)
                return BadRequest("Некорректный id продукта");

            try
            {
                var product = await _context.Products.FindAsync(id);

                if (product == null)
                    return NotFound($"Продукт с id {id} не найден");

                return View(product);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Ошибка при загрузке продукта: {ex.Message}");
                return RedirectToAction(nameof(Index));
            }
        }

        /// <summary>
        /// Сохранить изменения продукта
        /// </summary>
        /// <param name="id"></param>
        /// <param name="product"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            // Валидация совпадения id
            if (id != product.Id)
                return BadRequest("id не совпадает");

            if (ModelState.IsValid)
            {
                try
                {
                    var existingProduct = await _context.Products.FindAsync(id);
                    if (existingProduct == null)
                        return NotFound($"Продукт с id {id} не найден");

                    existingProduct.Name = product.Name;
                    existingProduct.Description = product.Description;
                    existingProduct.Price = product.Price;

                    _context.Update(existingProduct);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = $"Продукт '{product.Name}' успешно обновлен!";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    var exists = await ProductExists(product.Id);
                    if (!exists)
                        return NotFound();
                    else
                        throw;
                }
                catch (DbUpdateException ex)
                {
                    ModelState.AddModelError(string.Empty, $"Ошибка при сохранении: {ex.Message}");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError(string.Empty, $"Неожиданная ошибка: {ex.Message}");
                }
            }

            return View(product);
        }

        /// <summary>
        /// Удалить продукт
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || id <= 0)
                return BadRequest("Некорректный id продукта");

            try
            {
                var product = await _context.Products.FindAsync(id);

                if (product == null)
                    return NotFound($"Продукт с id {id} не найден");

                var productName = product.Name;
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Продукт '{productName}' успешно удален!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Ошибка при удалении: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task<bool> ProductExists(int id)
        {
            return await _context.Products.AnyAsync(p => p.Id == id);
        }
    }
}
