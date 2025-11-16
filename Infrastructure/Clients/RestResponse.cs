using System.Net;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;

namespace Infrastructure.Clients;

public class RestResponse
{
    public string Message { get; set; }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public HttpStatusCode Status { get; set; }

    public RestResponse(HttpStatusCode status = HttpStatusCode.OK, string message = "Success")
    {
        Status = status;
        Message = message;
    }

    public RestResponse SetStatus(HttpStatusCode httpStatus)
    {
        Status = httpStatus;

        return this;
    }

    public IActionResult ToActionResult<U>(Func<RestResponse, IActionResult> map) where U : class => map(this);
    public async Task<IActionResult> ToActionResultAsync<U>(Func<RestResponse, Task<IActionResult>> map) where U : class => await map(this);
}

public class RestResponse<T> : RestResponse where T : class
{
    public T Data { get; set; } = null;

    public RestResponse(T data, HttpStatusCode status = HttpStatusCode.OK, string message = "Success") : base(status, message)
    {
        Data = data;
    }

    public RestResponse(HttpStatusCode status = HttpStatusCode.InternalServerError, string message = "An error occured!") : base(status, message)
    {
    }

    public RestResponse<U> Map<U>(Func<T, U> map) where U : class => Data != null ? new(map(Data), Status, Message) : new(Status, Message);
    public async Task<RestResponse<U>> MapAsync<U>(Func<T, Task<U>> map) where U : class => Data != null ? new(await map(Data), Status, Message) : new(Status, Message);
    public RestResponse<U> FlatMap<U>(Func<T, RestResponse<U>> map) where U : class => Data != null ? map(Data) : new(Status, Message);
    public async Task<RestResponse<U>> FlatMapAsync<U>(Func<T, Task<RestResponse<U>>> map) where U : class => Data != null ? await map(Data) : new(Status, Message);
    public IActionResult ToActionResult(Func<RestResponse<T>, IActionResult> map) => Data != null ? map(this) : new ObjectResult(new RestResponse<T>(Status, Message)) { StatusCode = (int)Status };
    public async Task<IActionResult> ToActionResultAsync(Func<RestResponse<T>, Task<IActionResult>> map) => Data != null ? await map(this) : new ObjectResult(new RestResponse<T>(Status, Message)) { StatusCode = (int)Status };
    public async Task<IActionResult> ToActionResultAsync(Func<T, Task<IActionResult>> map) => Data != null ? await map(Data) : new ObjectResult(new RestResponse<T>(Status, Message)) { StatusCode = (int)Status };
}

public static class RestResponseExtensions
{
    public static RestResponse<T> ToRestResponse<T>(this T data, HttpStatusCode status = HttpStatusCode.OK, string message = "Success") where T : class => new(data, status, message);
    public static Task<RestResponse<T>> ToRestResponseAsync<T>(this T data, HttpStatusCode status = HttpStatusCode.OK, string message = "Success") where T : class => Task.FromResult(new RestResponse<T>(data, status, message));

    public static async Task<IActionResult> ToActionResultAsync<T>(this Task<RestResponse<T>> response, Func<RestResponse<T>, IActionResult> map) where T : class => (await response).ToActionResult(map);
    public static async Task<IActionResult> ToActionResultAsync<T>(this Task<RestResponse<T>> response, Func<RestResponse<T>, Task<IActionResult>> map) where T : class => await (await response).ToActionResultAsync(map);
    public static async Task<IActionResult> ToActionResultAsync<T>(this Task<RestResponse<T>> response, Func<T, Task<IActionResult>> map) where T : class => await (await response).ToActionResultAsync(map);
}