using AutoMapper;
using BibliotecaAPI.DTOs;
using BibliotecaAPI.Entidades; 
namespace BibliotecaAPI.Utilidades
{
    public class AutoMapperProfiles: Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<Autor, AutorDTO>().
                ForMember(dto => dto.NombreCompleto,
                config => config.MapFrom(autor => MapearNombreyApellidoAutor(autor)));
            CreateMap<Autor, AutorConLibros>().
                ForMember(dto => dto.NombreCompleto,
                config => config.MapFrom(autor => MapearNombreyApellidoAutor(autor)));
            CreateMap<AutorCreacionDTO, Autor>();
            CreateMap<Autor, AutorPatchDTO>().ReverseMap();

            CreateMap<Libro, LibroDTO>();
            CreateMap<LibroCreacionDTO, Libro>()
                .ForMember(ent => ent.Autores, config =>
                config.MapFrom(dto => dto.AutoresIds.Select(id => new AutorLibro { AutorId = id })));
            CreateMap<AutorLibro, AutorDTO>()
                .ForMember(dto => dto.Id, config => config.MapFrom(ent => ent.AutorId))
                .ForMember(dto => dto.NombreCompleto,
                    config => config.MapFrom(ent => MapearNombreyApellidoAutor(ent.Autor!))); 

            CreateMap<Libro,LibroConAutoresDTO>();
            CreateMap<ComentarioCreacionDTO,Comentario>();
            CreateMap<Comentario, ComentarioDTO>()
                .ForMember(dto => dto.UsuarioEmail, config => config.MapFrom(ent => ent.Usuario!.Email));
            CreateMap<ComentarioPatchDTO, Comentario>().ReverseMap();
            CreateMap<AutorLibro, LibroDTO>()
                .ForMember(dto => dto.Id, config => config.MapFrom(ent => ent.LibroId))
                .ForMember(dto => dto.Nombre, config => config.MapFrom(ent => ent.Libro!.Nombre));

            //ahora vamos a hacer que AutorCreacionDTO entregue una lista de
            CreateMap<LibroCreacionDTO, AutorLibro>()
                .ForMember(ent => ent.Libro,
                config => config.MapFrom(dto => new Libro { Nombre = dto.Nombre}));
            CreateMap<Usuario, UsuarioDTO>();
            CreateMap<AutorCreacionDTOConFoto, Autor>()
                .ForMember(ent => ent.Foto, config => config.Ignore());
        }
         
        private string MapearNombreyApellidoAutor(Autor autor) => $"{autor.Nombres} {autor.Apellidos}";
    }
}
