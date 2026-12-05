using Microsoft.EntityFrameworkCore;
using MascotasCostaRica.Domain;
using MascotasCostaRica.Infrastructure.Data;

namespace MascotasCostaRica.Infrastructure.Repository;

public class MascotaRepository : Repository<Mascota>, IMascotaRepository
{
    public MascotaRepository(ApplicationDbContext context) : base(context)
    {
    }

    protected override IQueryable<Mascota> Consulta()
    {
        return _dbSet.AsNoTracking().Include(m => m.Duenno).OrderBy(m => m.Nombre);
    }

    public async Task<List<Mascota>> GetByDuennoAsync(int duennoId, CancellationToken cancellationToken = default)
    {
        return await Consulta().Where(m => m.DuennoId == duennoId).ToListAsync(cancellationToken);
    }

    public async Task<bool> TieneCitasAsync(int mascotaId, CancellationToken cancellationToken = default)
    {
        return await _context.Citas.AsNoTracking().AnyAsync(c => c.MascotaId == mascotaId, cancellationToken);
    }
}
