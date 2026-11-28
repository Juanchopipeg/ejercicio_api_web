using Granja.Domain.Exceptions;
using Granja.Domain.Interfaces;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Granja.Infrastructure.Data;

public class UnitOfWork(GranjaDbContext context) : IUnitOfWork
{
    private const int SqliteConstraintError = 19;

    // SaveChanges de EF Core ejecuta todos los cambios dentro de una transacción.
    public async Task SaveChangesAsync()
    {
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new ConflictoException("Los datos cambiaron mientras se procesaba la operación. Intente de nuevo.");
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqliteException { SqliteErrorCode: SqliteConstraintError })
        {
            throw new ConflictoException("La operación choca con un registro existente.");
        }
    }
}
