using AutoMapper;
using EventosAPI.DTOs.Consulta;
using EventosAPI.DTOs.Entrada;
using EventosAPI.DTOs.Evento;
using EventosAPI.DTOs.Inscripcion;
using EventosAPI.DTOs.Lugar;
using EventosAPI.DTOs.Usuario;
using EventosAPI.Entidades;

namespace EventosAPI.Utilidades
{
    public class AutoMapperProfiles : Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Lugar, LugarDTO>();
            CreateMap<Lugar, LugarConEventosDTO>();
            CreateMap<LugarCreacionDTO, Lugar>();

            CreateMap<Evento, EventoDTO>().ForMember(dto => dto.EsPrivado, config => config.MapFrom(ent => ent.CodigoAccesoHash != null));
            CreateMap<Evento, EventoConLugarDTO>().ForMember(dto => dto.EsPrivado, config => config.MapFrom(ent => ent.CodigoAccesoHash != null));
            CreateMap<EventoCreacionDTO, Evento>();
            CreateMap<Evento, EventoPatchDTO>().ReverseMap();

            CreateMap<Usuario, UsuarioDTO>();
            CreateMap<RegistroUsuarioDTO, Usuario>().ForMember(ent => ent.UserName, config => config.MapFrom(dto => dto.Email));
            CreateMap<Usuario, UsuarioPatchDTO>().ReverseMap();

            CreateMap<Inscripcion, InscripcionDTO>().ForMember(dto => dto.TituloEvento, config => config.MapFrom(ent => ent.Evento!.Titulo));
            CreateMap<Inscripcion, InscripcionConEntradaDTO>().ForMember(dto => dto.TituloEvento, config => config.MapFrom(ent => ent.Evento!.Titulo));
            CreateMap<Inscripcion, InscriptoDTO>().ForMember(dto => dto.NombreCompleto, config => config.MapFrom(ent => $"{ent.Usuario!.Nombres} {ent.Usuario!.Apellidos}")).ForMember(dto => dto.Email, config => config.MapFrom(ent => ent.Usuario!.Email));
            CreateMap<Inscripcion, EntradaDTO>().ForMember(dto => dto.TituloEvento, config => config.MapFrom(ent => ent.Evento!.Titulo)).ForMember(dto => dto.NombreCompleto, config => config.MapFrom(ent => $"{ent.Usuario!.Nombres} {ent.Usuario!.Apellidos}")).ForMember(dto => dto.Email, config => config.MapFrom(ent => ent.Usuario!.Email));

            CreateMap<Consulta, ConsultaDTO>();
        }
    }
}
