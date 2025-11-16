using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Mime;

namespace Infrastructure.Clients;

public abstract class RestClient<T> : IRestClient<T> where T : RestClient<T>
{
    private readonly string _baseAddress;

    protected RestClient(string baseAddress)
    {
        _baseAddress = baseAddress;
    }

    public T Client => this as T;

    private HttpClient MakeClient(long timeoutSeconds = 3000)
    {
        HttpClient client = new()
        {
            Timeout = TimeSpan.FromSeconds(timeoutSeconds),
            BaseAddress = new Uri(_baseAddress)
        };

        client.DefaultRequestHeaders.Accept.Clear();
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(MediaTypeNames.Application.Json));

        return client;
    }

    private static bool IsSuccess(HttpStatusCode status) => 200 <= (int)status && (int)status < 300;

    protected RestResponse MakeServiceUnavailableResponse(string uri) => new(HttpStatusCode.ServiceUnavailable, $"HTTP call failed on \"{_baseAddress}{uri}\"!");
    protected RestResponse<TOut> MakeServiceUnavailableResponse<TOut>(string uri) where TOut : class => new(HttpStatusCode.ServiceUnavailable, $"HTTP call failed on \"{_baseAddress}{uri}\"!");

    public async Task<RestResponse> Send(HttpMethod method, string uri)
    {
        using HttpClient client = MakeClient();
        HttpResponseMessage response = await client.SendAsync(new HttpRequestMessage(method, uri));

        return new(response.StatusCode, await response.Content.ReadAsStringAsync());
    }

    public async Task<RestResponse> Send<TIn>(HttpMethod method, string uri, TIn content)
    {
        using HttpClient client = MakeClient();
        HttpResponseMessage response = await client.SendAsync(new HttpRequestMessage(method, uri)
        {
            Content = JsonContent.Create(content)
        });

        return new(response.StatusCode, await response.Content.ReadAsStringAsync());

    }

    public async Task<RestResponse<TOut>> Send<TOut>(HttpMethod method, string uri) where TOut : class
    {
        using HttpClient client = MakeClient();
        HttpResponseMessage response = await client.SendAsync(new HttpRequestMessage(method, uri));

        return new(await response.Content.ReadFromJsonAsync<TOut>(), response.StatusCode, IsSuccess(response.StatusCode) ? "" : await response.Content.ReadAsStringAsync());
    }

    public async Task<RestResponse<TOut>> Send<TIn, TOut>(HttpMethod method, string uri, TIn content) where TOut : class
    {
        using HttpClient client = MakeClient();
        HttpResponseMessage response = await client.SendAsync(new HttpRequestMessage(method, uri)
        {
            Content = JsonContent.Create(content)
        });

        return new(await response.Content.ReadFromJsonAsync<TOut>(), response.StatusCode, IsSuccess(response.StatusCode) ? "" : await response.Content.ReadAsStringAsync());
    }

    public Task<RestResponse> Delete(string uri) => Send(HttpMethod.Delete, uri);
    public Task<RestResponse<TOut>> Get<TOut>(string uri) where TOut : class => Send<TOut>(HttpMethod.Get, uri);
    public Task<RestResponse> Get<TIn>(string uri, TIn content) => Send(HttpMethod.Get, uri, content);
    public Task<RestResponse<TOut>> Post<TOut>(string uri) where TOut : class => Send<TOut>(HttpMethod.Post, uri);
    public Task<RestResponse> Post(string uri) => Send(HttpMethod.Post, uri);
    public Task<RestResponse> Post<TIn>(string uri, TIn data) => Send(HttpMethod.Post, uri, data);
    public Task<RestResponse<TOut>> Delete<TOut>(string uri) where TOut : class => Send<TOut>(HttpMethod.Delete, uri);
    public Task<RestResponse<TOut>> Get<TIn, TOut>(string uri, TIn content) where TOut : class => Send<TIn, TOut>(HttpMethod.Get, uri, content);
    public Task<RestResponse<TOut>> Post<TIn, TOut>(string uri, TIn content) where TOut : class => Send<TIn, TOut>(HttpMethod.Post, uri, content);
    public Task<RestResponse<TOut>> Put<TIn, TOut>(string uri, TIn content) where TOut : class => Send<TIn, TOut>(HttpMethod.Put, uri, content);
}