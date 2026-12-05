using System;
using Library.API;
using Library.Entities.Entities;
using Library.Entities.Entities.DTO;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace LibraryAPI.Integration.Test.Controllers
{
    public class AdminControllerIntegrationTests
        : IDisposable
    {
        private readonly HttpClient _client;
        private readonly LibraryWebApplicationFactory<Program> _factory;

        public AdminControllerIntegrationTests()
        {
            _factory = new LibraryWebApplicationFactory<Program>();
            _client = _factory.CreateClient();
        }

        public void Dispose()
        {
            _client.Dispose();
            _factory.Dispose();
        }

        [Fact]
        public async Task GetAllUsers_WhenCalled_ReturnsOkResult()
        {
            HttpResponseMessage response = await _client.GetAsync(
                "api/Admin/GetAllUsers",
                TestContext.Current.CancellationToken);

            response.EnsureSuccessStatusCode();
        }

        [Theory]
        [InlineData("1", "Admin1")]
        public async Task GetUserById_GetsForAValidUser_ReturnsOkResult(
            string id,
            string userFirstName)
        {
            HttpResponseMessage response = await _client.GetAsync(
                $"api/Admin/GetUserById/{id}",
                TestContext.Current.CancellationToken);

            response.EnsureSuccessStatusCode();

            string stringResponse =
                await response.Content.ReadAsStringAsync(
                    TestContext.Current.CancellationToken);

            User user = JsonConvert.DeserializeObject<User>(
                stringResponse);

            Assert.NotNull(user);
            Assert.Equal(userFirstName, user.FirstName);
        }

        [Fact]
        public async Task GetUserById_GetsInvalidUser_ReturnsNotContentObjectResult()
        {
            HttpResponseMessage response = await _client.GetAsync(
                "api/Admin/GetUserById/-1",
                TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Fact]
        public async Task RegisterUser_UserAlreadyExists_ReturnsBadRequestResult()
        {
            RegisterUserRequest content = new RegisterUserRequest
            {
                Email = "admin1@library.com",
                FirstName = "Admin1",
                LastName = "SeededAdmin",
                UserName = "Admin1",
                Password = "@Secret"
            };

            string json = JsonConvert.SerializeObject(content);

            StringContent stringContent = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            HttpResponseMessage response = await _client.PostAsync(
                "api/Admin/RegisterUser",
                stringContent,
                TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task RegisterUser_CreatedSuccessfully_ReturnsOkRequestObject()
        {
            RegisterUserRequest content = new RegisterUserRequest
            {
                Email = "Kach@library.com",
                FirstName = "Try",
                LastName = "Kach",
                UserName = "try_kach",
                Password = "@Secret"
            };

            string json = JsonConvert.SerializeObject(content);

            StringContent stringContent = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            HttpResponseMessage response = await _client.PostAsync(
                "api/Admin/RegisterUser",
                stringContent,
                TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task DeleteUserById_NoUserFound_ReturnsNotContentRequestObject()
        {
            HttpResponseMessage response = await _client.DeleteAsync(
                "api/Admin/DeleteUserById/0",
                TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        [Fact]
        public async Task DeleteUserById_ReturnsOkRequestObject()
        {
            HttpResponseMessage response = await _client.DeleteAsync(
                "api/Admin/DeleteUserById/1",
                TestContext.Current.CancellationToken);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }
    }
}