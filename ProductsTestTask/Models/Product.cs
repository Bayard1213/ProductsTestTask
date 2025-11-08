using System.ComponentModel.DataAnnotations;

namespace ProductsTestTask.Models;

public partial class Product
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Название обязательно")]
    [StringLength(255, MinimumLength = 1,
        ErrorMessage = "Название должно быть от 1 до 255 символов")]
    [Display(Name = "Название")]
    public string Name { get; set; } = null!;

    [StringLength(1000, 
        ErrorMessage = "Описание не должно превышать 1000 символов")]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Цена обязательна")]
    [Range(0.01, 999999.99,
        ErrorMessage = "Цена должна быть от 0.01 до 999999.99")]
    [RegularExpression(@"\d+([.,]\d{1,2})?$",
    ErrorMessage = "Цена должна быть положительным числом с не более чем 2 знаками после запятой")]
    [Display(Name = "Цена")]
    [DataType(DataType.Currency)]
    public decimal Price { get; set; }
}
