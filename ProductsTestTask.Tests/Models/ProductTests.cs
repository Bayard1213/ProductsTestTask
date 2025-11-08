using ProductsTestTask.Models;
using System.ComponentModel.DataAnnotations;

namespace ProductsTestTask.Tests.Models
{
    [TestFixture]
    public class ProductTests
    {

        #region Data Validation
        [Test]
        public void Product_ValidData_IsValid()
        {
            var product = new Product
            {
                Id = 1,
                Name = "Product",
                Description = "Description",
                Price = 100.50m
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(product);
            bool isValid = Validator.TryValidateObject(product, context, validationResults, validateAllProperties: true);

            Assert.That(isValid, Is.True);
            Assert.That(validationResults.Count, Is.EqualTo(0));
        }

        [Test]
        public void Product_ValidPrices_IsValid()
        {
            var validPrices = new decimal[] { 0.01m, 1m, 100.50m, 999999.99m };

            foreach (var price in validPrices)
            {
                var product = new Product
                {
                    Id = 1,
                    Name = "Product",
                    Price = price
                };

                var validationResults = new List<ValidationResult>();
                var context = new ValidationContext(product);
                bool isValid = Validator.TryValidateObject(product, context, validationResults, validateAllProperties: true);

                Assert.That(isValid, Is.True, $"Price {price} should be valid");
                Assert.That(validationResults.Count, Is.EqualTo(0));
            }
        }

        [Test]
        public void Product_WithoutDescription_IsValid()
        {
            var product = new Product
            {
                Id = 1,
                Name = "Product",
                Description = null,
                Price = 100.50m
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(product);
            bool isValid = Validator.TryValidateObject(product, context, validationResults, validateAllProperties: true);

            Assert.That(isValid, Is.True);
        }
        #endregion

        #region Name Validation
        [Test]
        public void Product_EmptyName_IsInvalid() 
        {
            var product = new Product
            {
                Id = 1,
                Name = "",
                Price = 100.50m,
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(product);
            bool isValid = Validator.TryValidateObject(product, context, validationResults, validateAllProperties: true);

            Assert.That(isValid, Is.False);
            Assert.That(validationResults, Has.Count.GreaterThan(0));
        }

        [Test]
        public void Product_NameExactlyMinLength_IsValid()
        {
            var product = new Product
            {
                Id = 1,
                Name = "P", 
                Price = 100.50m
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(product);
            bool isValid = Validator.TryValidateObject(product, context, validationResults, validateAllProperties: true);

            Assert.That(isValid, Is.True);
        }

        [Test]
        public void Product_NameTooLong_IsInvalid()
        {
            var product = new Product
            {
                Id = 1,
                Name = new string('P', 256), 
                Price = 100.50m
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(product);
            bool isValid = Validator.TryValidateObject(product, context, validationResults, validateAllProperties: true);

            Assert.That(isValid, Is.False);
        }

        [Test]
        public void Product_NameExactlyMaxLength_IsValid()
        {
            var product = new Product
            {
                Id = 1,
                Name = new string('P', 255),
                Price = 100.50m
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(product);
            bool isValid = Validator.TryValidateObject(product, context, validationResults, validateAllProperties: true);

            Assert.That(isValid, Is.True);
        }
        #endregion

        #region Price Validation

        [Test]
        public void Product_MissingPrice_IsInvalid()
        {
            var product = new Product
            {
                Id = 1,
                Name = "Product",
                Price = 0
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(product);
            bool isValid = Validator.TryValidateObject(product, context, validationResults, validateAllProperties: true);

            Assert.That(isValid, Is.False);
        }

        [Test]
        public void Product_NegativePrice_IsInvalid()
        {
            var product = new Product
            {
                Id = 1,
                Name = "Product",
                Price = -100.50m
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(product);
            bool isValid = Validator.TryValidateObject(product, context, validationResults, validateAllProperties: true);

            Assert.That(isValid, Is.False);
        }

        [Test]
        public void Product_PriceBelowMinimum_IsInvalid()
        {
            var product = new Product
            {
                Id = 1,
                Name = "Product",
                Price = 0.001m 
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(product);
            bool isValid = Validator.TryValidateObject(product, context, validationResults, validateAllProperties: true);

            Assert.That(isValid, Is.False);
        }

        [Test]
        public void Product_PriceAboveMaximum_IsInvalid()
        {
            var product = new Product
            {
                Id = 1,
                Name = "Product",
                Price = 1000000m 
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(product);
            bool isValid = Validator.TryValidateObject(product, context, validationResults, validateAllProperties: true);

            Assert.That(isValid, Is.False);
        }

        [Test]
        public void Product_PriceWithMoreThan2DecimalPlaces_IsInvalid()
        {
            var product = new Product
            {
                Id = 1,
                Name = "Product",
                Price = 100.555m 
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(product);
            bool isValid = Validator.TryValidateObject(product, context, validationResults, validateAllProperties: true);
            
            Assert.That(isValid, Is.False);
            Assert.That(validationResults, Has.Some.Property("ErrorMessage").Contains("2 знаками"));
        }
        #endregion

        #region Description Validation

        [Test]
        public void Product_DescriptionTooLong_IsInvalid()
        {
            var product = new Product
            {
                Id = 1,
                Name = "Product",
                Description = new string('P', 1001),
                Price = 100.50m
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(product);
            bool isValid = Validator.TryValidateObject(product, context, validationResults, validateAllProperties: true);

            Assert.That(isValid, Is.False);
        }

        [Test]
        public void Product_DescriptionExactlyMaxLength_IsValid()
        {
            var product = new Product
            {
                Id = 1,
                Name = "Product",
                Description = new string('P', 1000),
                Price = 100.50m
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(product);
            bool isValid = Validator.TryValidateObject(product, context, validationResults, validateAllProperties: true);

            Assert.That(isValid, Is.True);
        }

        [Test]
        public void Product_EmptyDescription_IsValid()
        {
            var product = new Product
            {
                Id = 1,
                Name = "Product",
                Description = "",
                Price = 100.50m
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(product);
            bool isValid = Validator.TryValidateObject(product, context, validationResults, validateAllProperties: true);

            Assert.That(isValid, Is.True);
        }

        #endregion


    }
}
