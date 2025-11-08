using System.ComponentModel.DataAnnotations;
using ProductsTestTask.ViewModels;

namespace ProductsTestTask.Tests.ViewModels
{
    [TestFixture]
    public class LoginViewModelTests
    {
        [Test]
        public void LoginViewModel_ValidData_IsValid()
        {
            var model = new LoginViewModel
            {
                Username = "user",
                Password = "user",
                RememberMe = false
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(model);
            bool isValid = Validator.TryValidateObject(model, context, validationResults, validateAllProperties: true);

            Assert.That(isValid, Is.True);
            Assert.That(validationResults.Count, Is.EqualTo(0));
        }

        [Test]
        public void LoginViewModel_EmptyUsername_IsInvalid()
        {
            var model = new LoginViewModel
            {
                Username = "",
                Password = "user",
                RememberMe = false
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(model);
            bool isValid = Validator.TryValidateObject(model, context, validationResults, validateAllProperties: true);

            Assert.That(isValid, Is.False);
            Assert.That(validationResults, Has.Count.GreaterThan(0));
        }

        [Test]
        public void LoginViewLogin_EmptyPassword_IsInvalid()
        {
            var model = new LoginViewModel
            {
                Username = "user",
                Password = "",
                RememberMe = false
            };

            var validationResults = new List<ValidationResult>();
            var context = new ValidationContext(model);
            var isValid = Validator.TryValidateObject(model, context,validationResults, validateAllProperties: true);

            Assert.That(isValid, Is.False);
        }

    }
}
