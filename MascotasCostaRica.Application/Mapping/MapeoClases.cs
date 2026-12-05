using AutoMapper;
using MascotasCostaRica.Application.Dtos;
using MascotasCostaRica.Domain;

namespace MascotasCostaRica.Application.Mapping;

public class MapeoClases : Profile
{
    public MapeoClases()
    {
        CreateMap<Duenno, DuennoDto>().ReverseMap();

        CreateMap<Mascota, MascotaDto>()
            .ForMember(d => d.NombreDuenno, o => o.MapFrom(m => m.Duenno != null ? m.Duenno.Nombre : string.Empty));
        CreateMap<MascotaDto, Mascota>()
            .ForMember(m => m.Duenno, o => o.Ignore())
            .ForMember(m => m.Citas, o => o.Ignore());

        CreateMap<Cita, CitaDto>()
            .ForMember(d => d.NombreMascota, o => o.MapFrom(c => c.Mascota != null ? c.Mascota.Nombre : string.Empty))
            .ForMember(d => d.NombreDuenno, o => o.MapFrom(c => c.Mascota != null && c.Mascota.Duenno != null ? c.Mascota.Duenno.Nombre : string.Empty));
        CreateMap<CitaDto, Cita>()
            .ForMember(c => c.Mascota, o => o.Ignore());
    }
}
