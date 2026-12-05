using Microsoft.EntityFrameworkCore;
using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Data;

namespace MascotasCostaRica.Infrastructure.Repository;

public class DuennoRepository : Repository<Duenno>, IDuennoRepository
{
    public DuennoRepository(ApplicationDbContext context) : base(context)
    {
    }

    protected override IQueryable<Duenno> Consulta()
    {
        return _dbSet.AsNoTracking().OrderBy(d => d.Nombre);
    }

    public async Task<bool> TieneMascotasAsync(int duennoId, CancellationToken cancellationToken = default)
    {
        return await _context.Mascotas.AsNoTracking().AnyAsync(m => m.DuennoId == duennoId, cancellationToken);
    }
}
