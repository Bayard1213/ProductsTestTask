using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using ProductsTestTask.Controllers;
using ProductsTestTask.ViewModels;
using System.Security.Claims;

namespace ProductsTestTask.Tests.Controllers
{
    [TestFixture]
    public class AccountControllerTests
    {

        private Mock<IConfiguration> _mockConfiguration;
        private Mock<HttpContext> _mockHttpContext;
        private AccountController _controller;

        [SetUp]
        public void SetUp()
        {
            _mockConfiguration = new Mock<IConfiguration>();
            _mockHttpContext = new Mock<HttpContext>();

            var mockLogger = new Mock<ILogger<AccountController>>();

            _controller = new AccountController(_mockConfiguration.Object, mockLogger.Object);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = _mockHttpContext.Object
            };
        }

        [TearDown]
        public void TearDown()
        {
            _controller?.Dispose();
        }

        #region Login

        [Test]
        public void Login_Get_ReturnsView()
        {
            var result = _controller.Login();

            Assert.That(result, Is.InstanceOf<ViewResult>());
        }

        [Test]
        public void Login_GetWithReturnUrl_SetsReturnUrlInViewData()
        {
            var result = _controller.Login("/Products/Index") as ViewResult;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.ViewData["ReturnUrl"], Is.EqualTo("/Products/Index"));
        }

        #endregion

        #region Post login

        [Test]
        public async Task Login_Post_InvalidModel_ReturnsViewWithModel()
        {
            var model = new LoginViewModel
            {
                Username = "",
                Password = ""
            };

            _controller.ModelState.AddModelError("Username", "Поле обязательно");

            var result = await _controller.Login(model);

            var viewResult = result as ViewResult;

            Assert.That(viewResult, Is.Not.Null);
            Assert.That(viewResult.Model, Is.EqualTo(model));
        }

        [Test]
        public async Task Logout_RedirectsToLogin()
        {
            var mockAuthService = new Mock<IAuthenticationService>();
            mockAuthService
                .Setup(x => x.SignOutAsync(
                    It.IsAny<HttpContext>(),
                    It.IsAny<string>(),
                    It.IsAny<AuthenticationProperties>()))
                .Returns(Task.CompletedTask);

            SetupLogoutMock(mockAuthService);

            var result = await _controller.Logout();

            var redirectResult = result as RedirectResult;

            Assert.That(redirectResult, Is.Not.Null);
            Assert.That(redirectResult.Url, Is.EqualTo("/Account/Login"));
        }

        [Test]
        public async Task Logout_OnException_RedirectsToLogin()
        {
            var mockAuthService = new Mock<IAuthenticationService>();
            mockAuthService
                .Setup(x => x.SignOutAsync(
                    It.IsAny<HttpContext>(),
                    It.IsAny<string>(),
                    It.IsAny<AuthenticationProperties>()))
                .ThrowsAsync(new Exception("Logout failed"));

            SetupLogoutMock(mockAuthService);

            var result = await _controller.Logout();

            var redirectResult = result as RedirectResult;

            Assert.That(redirectResult, Is.Not.Null);
            Assert.That(redirectResult.Url, Is.EqualTo("/Account/Login"));
        }

        private void SetupLogoutMock(Mock<IAuthenticationService> mockAuthService)
        {
            var mockServiceProvider = new Mock<IServiceProvider>();
            mockServiceProvider
                .Setup(x => x.GetService(typeof(IAuthenticationService)))
                .Returns(mockAuthService.Object);

            _mockHttpContext
                .Setup(x => x.RequestServices)
                .Returns(mockServiceProvider.Object);

            var claims = new List<Claim> { new Claim(ClaimTypes.Name, "user") };
            var identity = new ClaimsIdentity(claims);
            var principal = new ClaimsPrincipal(identity);
            _mockHttpContext.Setup(x => x.User).Returns(principal);
        }

        #endregion

        #region Access denied

        [Test]
        public void AccessDenied_ReturnsView()
        {
            var result = _controller.AccessDenied();

            Assert.That(result, Is.InstanceOf<ViewResult>());
        }

        #endregion
    }
}
