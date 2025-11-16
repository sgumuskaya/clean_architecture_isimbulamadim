using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using Core.BaseEntities;
using Core.BaseInterfaces;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class Repository : IRepository
{
    private readonly DatabaseContext _dbContext;

    public Repository(DatabaseContext dbContext)
    {
        _dbContext = dbContext;
    }

    public T GetById<T>(Guid id) where T : BaseEntity, IAggregateRoot
    {
        return _dbContext.Set<T>().SingleOrDefault(e => e.Id == id);
    }

    public Task<T> GetByIdAsync<T>(Guid id) where T : BaseEntity, IAggregateRoot
    {
        return _dbContext.Set<T>().SingleOrDefaultAsync(e => e.Id == id);
    }

    public async Task<T> GetByIdAsync<T>(ISpecification<T> spec) where T : BaseEntity, IAggregateRoot
    {
        var specificationResult = ApplySpecification(spec);
        return await specificationResult.SingleOrDefaultAsync();
    }

    public async Task<TResult> GetByIdAsync<T, TResult>(ISpecification<T, TResult> spec) where T : BaseEntity
    {
        var specificationResult = ApplySpecification(spec);
        return await specificationResult.SingleOrDefaultAsync();
    }

    public Task<List<T>> ListAsync<T>() where T : BaseEntity, IAggregateRoot
    {
        return _dbContext.Set<T>().ToListAsync();
    }

    public IQueryable<T> QueryableList<T>() where T : BaseEntity, IAggregateRoot
    {
        return _dbContext.Set<T>().AsQueryable();
    }

    public IQueryable<T> QueryableList<T>(ISpecification<T> spec) where T : BaseEntity, IAggregateRoot
    {
        return new SpecificationEvaluator().GetQuery(_dbContext.Set<T>().AsQueryable(), spec);
    }

    public async Task<List<T>> ListAsync<T>(ISpecification<T> spec) where T : BaseEntity, IAggregateRoot
    {
        var specificationResult = ApplySpecification(spec);
        return await specificationResult.ToListAsync();
    }

    public async Task<List<TResult>> ListAsync<T, TResult>(ISpecification<T, TResult> spec) where T : BaseEntity
    {
        var specificationResult = ApplySpecification(spec);
        return await specificationResult.ToListAsync();
    }

    public async Task<T> AddAsync<T>(T entity) where T : BaseEntity, IAggregateRoot
    {
        await _dbContext.Set<T>().AddAsync(entity);
        await _dbContext.SaveChangesAsync();

        return entity;
    }

    public async Task AddRangeAsync<T>(List<T> entities) where T : BaseEntity, IAggregateRoot
    {
        await _dbContext.Set<T>().AddRangeAsync(entities);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync<T>(T entity) where T : BaseEntity, IAggregateRoot
    {
        entity.UpdateTime();
        _dbContext.Entry(entity).State = EntityState.Modified;
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdateRangeAsync<T>(List<T> entities) where T : BaseEntity, IAggregateRoot
    {
        foreach (var entity in entities)
        {
            entity.UpdateTime();
        }

        _dbContext.UpdateRange(entities);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync<T>(T entity) where T : BaseEntity, IAggregateRoot
    {
        _dbContext.Set<T>().Remove(entity);
        await _dbContext.SaveChangesAsync();
    }

    //public async Task DeleteAsync<T>(ISpecification<T> spec) where T : BaseEntity, IAggregateRoot =>
    //    await ApplySpecification(spec).DeleteFromQueryAsync();

    public async Task DeleteAllAsync<T>() where T : BaseEntity, IAggregateRoot
    {
        foreach (var entity in _dbContext.Set<T>())
        {
            _dbContext.Set<T>().Remove(entity);
        }

        await _dbContext.SaveChangesAsync();
    }

    private IQueryable<T> ApplySpecification<T>(ISpecification<T> spec) where T : BaseEntity
    {
        var evaluator = new SpecificationEvaluator();
        return evaluator.GetQuery(_dbContext.Set<T>().AsQueryable(), spec);
    }

    private IQueryable<TResult> ApplySpecification<T, TResult>(ISpecification<T, TResult> spec) where T : BaseEntity
    {
        var evaluator = new SpecificationEvaluator();
        return evaluator.GetQuery(_dbContext.Set<T>().AsQueryable(), spec);
    }

    public async Task<int> GetCountAsync<T>(ISpecification<T> spec) where T : BaseEntity, IAggregateRoot =>
        await new SpecificationEvaluator().GetQuery(_dbContext.Set<T>().AsQueryable(), spec).CountAsync();

    public async Task<PagedResponse<T>> PageAsync<T>(PaginationQueryParams pagination, ISpecification<T> spec) where T : BaseEntity, IAggregateRoot =>
        new(pagination.Page,
            pagination.PageSize,
            (uint)await GetCountAsync(spec),
            await new SpecificationEvaluator().GetQuery(_dbContext.Set<T>().AsQueryable(), spec)
                .Skip((int)((pagination.Page - 1) * pagination.PageSize))
                .Take((int)pagination.PageSize)
                .ToListAsync());

    public async Task<PagedResponse<TResult>> PageAsync<T, TResult>(PaginationQueryParams pagination, ISpecification<T, TResult> spec) where T : BaseEntity, IAggregateRoot =>
        new(pagination.Page,
            pagination.PageSize,
            (uint)await GetCountAsync(spec),
            await new SpecificationEvaluator().GetQuery(_dbContext.Set<T>().AsQueryable(), spec)
                .Skip((int)((pagination.Page - 1) * pagination.PageSize))
                .Take((int)pagination.PageSize)
                .ToListAsync());
}