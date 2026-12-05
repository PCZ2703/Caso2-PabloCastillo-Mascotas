using AutoMapper;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Application.Mapping;
using MascotasCostaRica.Application.Services;
using MascotasCostaRica.Infrastructure.Data;
using MascotasCostaRica.Infrastructure.Repository;

namespace MascotasCostaRica.test;

/// <summary>Reloj fijo para probar la regla de "cita futura" sin depender de la fecha real.</summary>
public class RelojFijo : TimeProvider
{
    private readonly DateTimeOffset _ahora;

    public RelojFijo(DateTime ahora) => _ahora = new DateTimeOffset(ahora, TimeSpan.Zero);

    public override DateTimeOffset GetUtcNow() => _ahora;

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;
}

/// <summary>
/// Pruebas de los servicios con repositorios reales sobre SQLite en memoria.
/// </summary>
public class ServiciosTest : IDisposable
{
    private static readonly DateTime Ahora = new(2026, 12, 1, 9, 0, 0);

    private readonly SqliteConnection _conexion;
    private readonly ApplicationDbContext _context;
    private readonly DuennoServicio _duennos;
    private readonly MascotaServicio _mascotas;
    private readonly CitaServicio _citas;

    public ServiciosTest()
    {
        _conexion = new SqliteConnection("Data Source=:memory:");
        _conexion.Open();
        _context = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>().UseSqlite(_conexion).Options);
        _context.Database.EnsureCreated();

        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<MapeoClases>(), Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance).CreateMapper();
        var duennoRepository = new DuennoRepository(_context);
        var mascotaRepository = new MascotaRepository(_context);
        var citaRepository = new CitaRepository(_context);

        _duennos = new DuennoServicio(duennoRepository, mapper);
        _mascotas = new MascotaServicio(mascotaRepository, duennoRepository, mapper);
        _citas = new CitaServicio(citaRepository, mascotaRepository, mapper, new RelojFijo(Ahora));
    }

    public void Dispose()
    {
        _context.Dispose();
        _conexion.Dispose();
    }

    private async Task<(int duennoId, int mascotaId)> CrearDuennoConMascotaAsync()
    {
        var duenno = await _duennos.CrearAsync(new DuennoDto { Nombre = "Ana Mora", Telefono = "88887777" });
        var mascota = await _mascotas.CrearAsync(new MascotaDto { Nombre = "Rex", Especie = "Perro", Edad = 3, DuennoId = duenno.Dato!.Id });
        return (duenno.Dato.Id, mascota.Dato!.Id);
    }

    [Theory]
    [InlineData("1234567")]
    [InlineData("123456789")]
    [InlineData("8888-777")]
    [InlineData("abcdefgh")]
    [InlineData("")]
    public async Task CrearDuenno_TelefonoInvalido_Rechaza(string telefono)
    {
        var respuesta = await _duennos.CrearAsync(new DuennoDto { Nombre = "Ana", Telefono = telefono });

        Assert.False(respuesta.EsCorrecto);
        Assert.Equal(400, respuesta.Codigo);
    }

    [Fact]
    public async Task CrearDuenno_Valido_AsignaIdNuevo()
    {
        var primero = await _duennos.CrearAsync(new DuennoDto { Id = 99, Nombre = "Ana", Telefono = "88887777" });
        var segundo = await _duennos.CrearAsync(new DuennoDto { Id = 99, Nombre = "Luis", Telefono = "77776666" });

        Assert.True(primero.EsCorrecto);
        Assert.True(segundo.EsCorrecto);
        Assert.NotEqual(primero.Dato!.Id, segundo.Dato!.Id);
    }

    [Fact]
    public async Task EliminarDuenno_ConMascotas_Rechaza()
    {
        var (duennoId, _) = await CrearDuennoConMascotaAsync();

        var respuesta = await _duennos.EliminarAsync(duennoId);

        Assert.False(respuesta.EsCorrecto);
        Assert.Equal(409, respuesta.Codigo);
    }

    [Fact]
    public async Task EliminarDuenno_SinMascotas_Elimina()
    {
        var duenno = await _duennos.CrearAsync(new DuennoDto { Nombre = "Ana", Telefono = "88887777" });

        var respuesta = await _duennos.EliminarAsync(duenno.Dato!.Id);

        Assert.True(respuesta.EsCorrecto);
        Assert.Equal(404, (await _duennos.ObtenerAsync(duenno.Dato.Id)).Codigo);
    }

    [Fact]
    public async Task CrearMascota_EdadNegativa_Rechaza()
    {
        var duenno = await _duennos.CrearAsync(new DuennoDto { Nombre = "Ana", Telefono = "88887777" });

        var respuesta = await _mascotas.CrearAsync(new MascotaDto { Nombre = "Rex", Especie = "Perro", Edad = -1, DuennoId = duenno.Dato!.Id });

        Assert.False(respuesta.EsCorrecto);
        Assert.Equal(400, respuesta.Codigo);
    }

    [Fact]
    public async Task CrearMascota_EdadCero_Acepta()
    {
        var duenno = await _duennos.CrearAsync(new DuennoDto { Nombre = "Ana", Telefono = "88887777" });

        var respuesta = await _mascotas.CrearAsync(new MascotaDto { Nombre = "Cachorro", Especie = "Perro", Edad = 0, DuennoId = duenno.Dato!.Id });

        Assert.True(respuesta.EsCorrecto);
    }

    [Fact]
    public async Task CrearMascota_DuennoInexistente_Rechaza()
    {
        var respuesta = await _mascotas.CrearAsync(new MascotaDto { Nombre = "Rex", Especie = "Perro", Edad = 2, DuennoId = 123 });

        Assert.False(respuesta.EsCorrecto);
    }

    [Fact]
    public async Task ListarMascotas_PorDuenno_SoloDevuelveLasSuyas()
    {
        var (duennoId, _) = await CrearDuennoConMascotaAsync();
        var otro = await _duennos.CrearAsync(new DuennoDto { Nombre = "Luis", Telefono = "77776666" });
        await _mascotas.CrearAsync(new MascotaDto { Nombre = "Michi", Especie = "Gato", Edad = 1, DuennoId = otro.Dato!.Id });

        var respuesta = await _mascotas.ListarAsync(duennoId);

        Assert.Single(respuesta.Dato!);
        Assert.Equal("Rex", respuesta.Dato![0].Nombre);
    }

    [Fact]
    public async Task AgendarCita_MismaMascotaMismaFechaHora_Rechaza()
    {
        var (_, mascotaId) = await CrearDuennoConMascotaAsync();
        var fecha = Ahora.AddDays(2).AddHours(1);

        var primera = await _citas.AgendarAsync(new CitaDto { MascotaId = mascotaId, Fecha = fecha, Motivo = "Vacuna" });
        var repetida = await _citas.AgendarAsync(new CitaDto { MascotaId = mascotaId, Fecha = fecha, Motivo = "Control" });

        Assert.True(primera.EsCorrecto);
        Assert.False(repetida.EsCorrecto);
        Assert.Equal(409, repetida.Codigo);
    }

    [Fact]
    public async Task AgendarCita_MismaFechaConSegundosDistintos_TambienRechaza()
    {
        var (_, mascotaId) = await CrearDuennoConMascotaAsync();
        var fecha = Ahora.AddDays(2);

        await _citas.AgendarAsync(new CitaDto { MascotaId = mascotaId, Fecha = fecha, Motivo = "Vacuna" });
        var repetida = await _citas.AgendarAsync(new CitaDto { MascotaId = mascotaId, Fecha = fecha.AddSeconds(30), Motivo = "Control" });

        Assert.Equal(409, repetida.Codigo);
    }

    [Fact]
    public async Task AgendarCita_OtraMascotaMismaHora_Acepta()
    {
        var (duennoId, mascotaId) = await CrearDuennoConMascotaAsync();
        var otra = await _mascotas.CrearAsync(new MascotaDto { Nombre = "Michi", Especie = "Gato", Edad = 2, DuennoId = duennoId });
        var fecha = Ahora.AddDays(2);

        await _citas.AgendarAsync(new CitaDto { MascotaId = mascotaId, Fecha = fecha, Motivo = "Vacuna" });
        var respuesta = await _citas.AgendarAsync(new CitaDto { MascotaId = otra.Dato!.Id, Fecha = fecha, Motivo = "Vacuna" });

        Assert.True(respuesta.EsCorrecto);
    }

    [Fact]
    public async Task AgendarCita_FechaPasada_Rechaza()
    {
        var (_, mascotaId) = await CrearDuennoConMascotaAsync();

        var respuesta = await _citas.AgendarAsync(new CitaDto { MascotaId = mascotaId, Fecha = Ahora.AddDays(-1), Motivo = "Vacuna" });

        Assert.False(respuesta.EsCorrecto);
        Assert.Equal(400, respuesta.Codigo);
    }

    [Fact]
    public async Task ListarFuturas_SoloFuturasOrdenadasPorFecha()
    {
        var (_, mascotaId) = await CrearDuennoConMascotaAsync();
        await _citas.AgendarAsync(new CitaDto { MascotaId = mascotaId, Fecha = Ahora.AddDays(5), Motivo = "C" });
        await _citas.AgendarAsync(new CitaDto { MascotaId = mascotaId, Fecha = Ahora.AddDays(1), Motivo = "A" });
        await _citas.AgendarAsync(new CitaDto { MascotaId = mascotaId, Fecha = Ahora.AddDays(3), Motivo = "B" });

        // Cita pasada insertada directo en la BD (el servicio no permite agendarla)
        _context.Citas.Add(new MascotasCostaRica.Domain.Cita { MascotaId = mascotaId, Fecha = Ahora.AddDays(-2), Motivo = "Vieja" });
        await _context.SaveChangesAsync();

        var respuesta = await _citas.ListarFuturasAsync();

        Assert.Equal(["A", "B", "C"], respuesta.Dato!.Select(c => c.Motivo));
    }

    [Fact]
    public async Task Historial_IncluyeCitasPasadasYFuturas_ConMascotaInexistente404()
    {
        var (_, mascotaId) = await CrearDuennoConMascotaAsync();
        _context.Citas.Add(new MascotasCostaRica.Domain.Cita { MascotaId = mascotaId, Fecha = Ahora.AddDays(-2), Motivo = "Vieja" });
        await _context.SaveChangesAsync();
        await _citas.AgendarAsync(new CitaDto { MascotaId = mascotaId, Fecha = Ahora.AddDays(2), Motivo = "Nueva" });

        var historial = await _citas.ListarPorMascotaAsync(mascotaId);
        var inexistente = await _citas.ListarPorMascotaAsync(999);

        Assert.Equal(2, historial.Dato!.Count);
        Assert.Equal("Nueva", historial.Dato[0].Motivo); // La mas reciente primero
        Assert.Equal(404, inexistente.Codigo);
    }

    [Fact]
    public async Task EliminarMascota_ConHistorial_Rechaza()
    {
        var (_, mascotaId) = await CrearDuennoConMascotaAsync();
        await _citas.AgendarAsync(new CitaDto { MascotaId = mascotaId, Fecha = Ahora.AddDays(2), Motivo = "Vacuna" });

        var respuesta = await _mascotas.EliminarAsync(mascotaId);

        Assert.Equal(409, respuesta.Codigo);
    }
}
