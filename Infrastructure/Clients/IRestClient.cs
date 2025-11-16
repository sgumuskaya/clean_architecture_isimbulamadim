namespace Infrastructure.Clients;

public interface IRestClient<out T> where T : RestClient<T>
{
    public T Client { get; }
}