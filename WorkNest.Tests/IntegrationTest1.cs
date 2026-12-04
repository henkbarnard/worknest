using Microsoft.Extensions.Logging;

namespace WorkNest.Tests;

[TestClass]
public class IntegrationTest1
{
    public TestContext TestContext { get; set; }

    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);

    [TestMethod]
    public async Task GetWebResourceRootReturnsOkStatusCode()
    {
         // Arrange
         var cancellationToken = TestContext.CancellationTokenSource.Token;
         var appHost = await DistributedApplicationTestingBuilder.CreateAsync<Projects.WorknestV2_AppHost>();
         appHost.Services.AddLogging(logging =>
         {
            logging.SetMinimumLevel(LogLevel.Debug);
            // Override the logging filters from the app's configuration
            logging.AddFilter(appHost.Environment.ApplicationName, LogLevel.Debug);
            logging.AddFilter("Aspire.", LogLevel.Debug);
         });
         appHost.Services.ConfigureHttpClientDefaults(clientBuilder =>
         {
            clientBuilder.AddStandardResilienceHandler();
         });
    
         await using var app = await appHost.BuildAsync(cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);
         await app.StartAsync(cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);
    
         // Act
         using var httpClient = app.CreateHttpClient("webfrontend");
         await app.ResourceNotifications.WaitForResourceHealthyAsync("webfrontend", cancellationToken).WaitAsync(DefaultTimeout, cancellationToken);
         using var response = await httpClient.GetAsync("/", cancellationToken);
    
         // Assert
         Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
    }
}
