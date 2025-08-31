// src/Infrastructure/Declaration.Infrastructure/Persistence/Repositories/BaseRepository.cs
using System.Linq.Expressions;
using Declaration.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Declaration.Infrastructure.Persistence.Repositories;

public class BaseRepository<T> : IAsyncRepository<T> where T : class
{
    protected readonly ApplicationDbContext _db;
    protected readonly DbSet<T> _set;

    public BaseRepository(ApplicationDbContext db)
    {
        _db = db;
        _set = db.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _set.FindAsync(new object?[] { id }, ct);

    public virtual async Task<IReadOnlyList<T>> ListAsync(CancellationToken ct = default)
        => await _set.AsNoTracking().ToListAsync(ct);

    public virtual async Task<IReadOnlyList<T>> ListAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        => await _set.AsNoTracking().Where(predicate).ToListAsync(ct);

    public virtual async Task<T> AddAsync(T entity, CancellationToken ct = default)
    {
        try
        {
            Console.WriteLine($"💾 REPOSITORY: Ajout de l'entité {typeof(T).Name}...");
            await _set.AddAsync(entity, ct);
            Console.WriteLine($"💾 REPOSITORY: Entité ajoutée au contexte, sauvegarde en cours...");
            
            var result = await _db.SaveChangesAsync(ct);
            Console.WriteLine($"💾 REPOSITORY: SaveChangesAsync terminé avec {result} entités modifiées");
            
            return entity;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"💥 REPOSITORY: ERREUR lors de l'ajout de {typeof(T).Name}: {ex.Message}");
            Console.WriteLine($"💥 REPOSITORY: Type d'exception: {ex.GetType().Name}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"💥 REPOSITORY: Exception interne: {ex.InnerException.Message}");
            }
            throw;
        }
    }

    public virtual async Task UpdateAsync(T entity, CancellationToken ct = default)
    {
        _set.Update(entity);
        await _db.SaveChangesAsync(ct);
    }

    public virtual async Task DeleteAsync(T entity, CancellationToken ct = default)
    {
        _set.Remove(entity);
        await _db.SaveChangesAsync(ct);
    }
}
