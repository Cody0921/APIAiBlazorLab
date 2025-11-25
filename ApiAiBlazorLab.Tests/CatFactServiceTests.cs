using ApiAiBlazorLab.Services;
using ApiAiBlazorLab.Models;
using Xunit;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
namespace ApiAiBlazorLab.Tests;

public class CatFactServiceTests
{

    [Fact]
    public async Task GetRandomFact_ReturnsFact()
    {
        var json = "{\"fact\":\"Cats sleep 16 hours a day.\",\"length\":32}";
        var client = new HttpClient(new FakeHandler(json));

        var service = new CatFactService(client);

        var result = await service.GetRandomFactAsync();

        Assert.Equal("Cats sleep 16 hours a day.", result);
    }

    [Fact]
    public async Task GetRandomFact_MissingFactProperty_ReturnsFallback()
    {
        var json = "{\"length\":32}";
        var client = new HttpClient(new FakeHandler(json));

        var service = new CatFactService(client);

        var result = await service.GetRandomFactAsync();

        Assert.Equal("No cat fact received.", result);
    }

    [Fact]
    public async Task GetRandomFact_EmptyResponse_Throws()
    {
        var client = new HttpClient(new FakeHandler(""));

        var service = new CatFactService(client);

        await Assert.ThrowsAsync<JsonException>(() => service.GetRandomFactAsync());
    }

    [Fact]
    public async Task GetRandomFact_InvalidJson_Throws()
    {
        var json = "{NOT_VALID_JSON}";
        var client = new HttpClient(new FakeHandler(json));

        var service = new CatFactService(client);

        await Assert.ThrowsAsync<JsonException>(() => service.GetRandomFactAsync());
    }
}


    // Fake HTTP Message Handler for Testing
    public class FakeHandler : HttpMessageHandler
    {
        private readonly string? _responseContent;

        public FakeHandler(string? responseContent)
        {
            _responseContent = responseContent;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var message = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = _responseContent != null
                    ? new StringContent(_responseContent)
                    : null
            };

            return Task.FromResult(message);
        }
    }
