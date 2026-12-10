using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WorknestV2.ApiService;

namespace WorknestV2.Tests.ApiService.Controller
{
    [TestClass]
    public class ProjectControllerTests
    {
        private static WebApplicationFactory<ApiEntryPoint> _factory = null!;
        private static HttpClient _client = null!;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        [ClassInitialize]
        public static void ClassInit(TestContext context)
        {
            // Uses the real SQL Server connection configured in Program.cs.
            _factory = new WebApplicationFactory<ApiEntryPoint>();
            _client = _factory.CreateClient();
        }

        [ClassCleanup]
        public static void ClassCleanup()
        {
            _client?.Dispose();
            _factory?.Dispose();
        }

        private static string UniqueName(string prefix) =>
            $"{prefix}-{Guid.NewGuid():N}";

        private async Task<JsonElement> CreateProjectAsync(string name, string? description = "Test description")
        {
            var response = await _client.PostAsJsonAsync("/api/projects", new
            {
                name,
                description
            });

            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode,
                "Create project should return 201 Created.");

            var json = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
            return json;
        }

        [TestMethod]
        public async Task CreateProject_WithValidData_ReturnsCreatedProject()
        {
            var name = UniqueName("Create");

            var created = await CreateProjectAsync(name, "Created by test");

            Assert.AreEqual(name, created.GetProperty("name").GetString());
            Assert.AreEqual("Created by test", created.GetProperty("description").GetString());
        }

        [TestMethod]
        public async Task GetProjectById_WithExistingId_ReturnsProject()
        {
            var name = UniqueName("GetById");
            var created = await CreateProjectAsync(name);
            var id = created.GetProperty("id").ToString();

            var response = await _client.GetAsync($"/api/projects/{id}");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var project = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
            Assert.AreEqual(name, project.GetProperty("name").GetString());
        }

        [TestMethod]
        public async Task GetProjectById_WithUnknownId_ReturnsNotFound()
        {
            var unknownId = Guid.NewGuid().ToString();

            var response = await _client.GetAsync($"/api/projects/{unknownId}");

            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [TestMethod]
        public async Task GetProjects_ReturnsPaginatedList()
        {
            var name = UniqueName("List");
            await CreateProjectAsync(name);

            var response = await _client.GetAsync("/api/projects?pageNumber=1&pageSize=100");

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var result = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
            Assert.AreEqual(JsonValueKind.Array, result.GetProperty("items").ValueKind);
            Assert.IsTrue(result.GetProperty("totalCount").GetInt32() >= 1);

            var names = result.GetProperty("items").EnumerateArray()
                .Select(p => p.GetProperty("name").GetString())
                .ToList();
            Assert.IsTrue(names.Contains(name), "Newly created project should appear in the list.");
        }

        [TestMethod]
        public async Task GetProjects_WithInvalidPaging_ReturnsBadRequest()
        {
            var response = await _client.GetAsync("/api/projects?pageNumber=0&pageSize=0");

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [TestMethod]
        public async Task UpdateProject_WithValidData_ReturnsUpdatedProject()
        {
            var created = await CreateProjectAsync(UniqueName("Before"));
            var id = created.GetProperty("id").ToString();
            var updatedName = UniqueName("After");

            var response = await _client.PutAsJsonAsync($"/api/projects/{id}", new
            {
                id = Guid.Empty,
                name = updatedName,
                description = "Updated by test"
            });

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);

            var updated = await response.Content.ReadFromJsonAsync<JsonElement>(JsonOptions);
            Assert.AreEqual(updatedName, updated.GetProperty("name").GetString());
            Assert.AreEqual("Updated by test", updated.GetProperty("description").GetString());
        }

        [TestMethod]
        public async Task UpdateProject_WithUnknownId_ReturnsBadRequest()
        {
            var unknownId = Guid.NewGuid().ToString();

            var response = await _client.PutAsJsonAsync($"/api/projects/{unknownId}", new
            {
                name = UniqueName("Missing"),
                description = "Should fail"
            });

            Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        }
    }
}