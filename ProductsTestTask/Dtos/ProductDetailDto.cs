namespace ProductsTestTask.Dtos
{
    public class ProductDetailDto
    {
        /// <example>1</example>
        public int Id { get; set; }
        /// <example>Gaming Laptop</example>
        public string? Name { get; set; }
        /// <example>Laptop for gaming</example>
        public string? Description { get; set; }
        /// <example>1500.50</example>
        public decimal Price { get; set; }
    }
}
