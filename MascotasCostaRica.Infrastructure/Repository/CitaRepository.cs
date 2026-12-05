using Microsoft.EntityFrameworkCore;
using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Data;

namespace MascotasCostaRica.Infrastructure.Repository;

public class CitaRepository : Repository<Cita>, ICitaRepository
{
    public CitaRepository(ApplicationDbContext context) : base(context)
    {
    }

    protected override IQueryable<Cita> Consulta()
    {
        return _dbSet.AsNoTracking().Include(c => c.Mascota).ThenInclude(m => m!.Duenno);
    }

    public async Task<List<Cita>> GetFuturasAsync(DateTime desde, CancellationToken cancellationToken = default)
    {
        return await Consulta()
            .Where(c => c.Fecha >= desde)
            .OrderBy(c => c.Fecha)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Cita>> GetByMascotaAsync(int mascotaId, CancellationToken cancellationToken = default)
    {
        return await Consulta()
            .Where(c => c.MascotaId == mascotaId)
            .OrderByDescending(c => c.Fecha)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExisteCitaAsync(int mascotaId, DateTime fecha, int citaIdExcluida = 0, CancellationToken cancellationToken = default)
    {
        return await _dbSet.AsNoTracking()
            .AnyAsync(c => c.MascotaId == mascotaId && c.Fecha == fecha && c.Id != citaIdExcluida, cancellationToken);
    }
}
