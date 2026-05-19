using Microsoft.EntityFrameworkCore;

namespace SmartShoppingAssistantLigaAc.DataAccess.Repositories;

public class BaseRepository<TEntity>(SmartShoppingAssistantDbContext context) : IRepository<TEntity>
    where TEntity : class
{
    protected readonly SmartShoppingAssistantDbContext Context = context;

    public async Task<TEntity> GetByIdAsync(int id)
    {
        try
        {
            var entity = await Context.Set<TEntity>().FindAsync(id);

            if (entity == null)
            {
                throw new Exception($"Entity with id {id} not found");
            }

            return entity;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error retrieving entity with id {id}: {ex.Message}", ex);
        }
    }

    public async Task<List<TEntity>> GetAllAsync()
    {
        try
        {
            return await Context.Set<TEntity>().ToListAsync();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error retrieving entities: {ex.Message}", ex);
        }
    }

    public async Task<TEntity> AddAsync(TEntity entity)
    {
        try
        {
            await Context.Set<TEntity>().AddAsync(entity);
            await Context.SaveChangesAsync();

            return entity;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error adding entity: {ex.Message}", ex);
        }
    }

    public async Task<TEntity> UpdateAsync(TEntity entity)
    {
        try
        {
            Context.Set<TEntity>().Update(entity);
            await Context.SaveChangesAsync();

            return entity;
        }
        catch (Exception ex)
        {
            throw new Exception($"Error updating entity: {ex.Message}", ex);
        }
    }

    public async Task DeleteAsync(int id)
    {
        try
        {
            var entity = await Context.Set<TEntity>().FindAsync(id);

            if (entity == null)
            {
                throw new Exception($"Entity with id {id} not found");
            }

            Context.Set<TEntity>().Remove(entity);
            await Context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new Exception($"Error while deleting entity with id {id}, {ex.Message}", ex);
        }
    }
}