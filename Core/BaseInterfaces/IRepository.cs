using Ardalis.Specification;
using Core.BaseEntities;

namespace Core.BaseInterfaces;

public interface IRepository
{
    Task<T> GetByIdAsync<T>(Guid id) where T : BaseEntity, IAggregateRoot;
    Task<T> GetByIdAsync<T>(ISpecification<T> spec) where T : BaseEntity, IAggregateRoot;
    Task<TResult> GetByIdAsync<T, TResult>(ISpecification<T, TResult> spec) where T : BaseEntity;
    Task<List<T>> ListAsync<T>() where T : BaseEntity, IAggregateRoot;
    IQueryable<T> QueryableList<T>() where T : BaseEntity, IAggregateRoot;
    IQueryable<T> QueryableList<T>(ISpecification<T> spec) where T : BaseEntity, IAggregateRoot;
    Task<List<T>> ListAsync<T>(ISpecification<T> spec) where T : BaseEntity, IAggregateRoot;
    Task<List<TResult>> ListAsync<T, TResult>(ISpecification<T, TResult> spec) where T : BaseEntity;
    Task<T> AddAsync<T>(T entity) where T : BaseEntity, IAggregateRoot;
    Task AddRangeAsync<T>(List<T> entity) where T : BaseEntity, IAggregateRoot;
    Task UpdateAsync<T>(T entity) where T : BaseEntity, IAggregateRoot;
    Task UpdateRangeAsync<T>(List<T> entities) where T : BaseEntity, IAggregateRoot;
    //Task DeleteAsync<T>(T entity) where T : BaseEntity, IAggregateRoot;
    //Task DeleteAsync<T>(ISpecification<T> spec) where T : BaseEntity, IAggregateRoot;
    //Task DeleteAllAsync<T>() where T : BaseEntity, IAggregateRoot;
    Task<int> GetCountAsync<T>(ISpecification<T> spec) where T : BaseEntity, IAggregateRoot;
    Task<PagedResponse<T>> PageAsync<T>(PaginationQueryParams pagination, ISpecification<T> spec) where T : BaseEntity, IAggregateRoot;
    Task<PagedResponse<TResult>> PageAsync<T, TResult>(PaginationQueryParams pagination, ISpecification<T, TResult> spec) where T : BaseEntity, IAggregateRoot;
}