using AutoMapper;
using WebBibliotecaREV.DTOs;
using WebBibliotecaREV.Models;

namespace WebBibliotecaREV.Mapper
{
    public class AutoMapperProfileREV : Profile
    {
        public AutoMapperProfileREV()
        {
            // Usuario
            CreateMap<UsuarioREV, UsuarioDtoREV>().ReverseMap();

            // Libro
            CreateMap<LibroREV, LibroDtoREV>()
                .ForMember(dest => dest.AutorNombre, opt => opt.MapFrom(src => src.Autor.Nombre))
                .ForMember(dest => dest.CategoriaNombre, opt => opt.MapFrom(src => src.Categoria.Nombre))
                .ForMember(dest => dest.Disponible, opt => opt.MapFrom(src => src.Disponible)) // NUEVO
                .ReverseMap();

            // Prestamo
            CreateMap<PrestamoREV, PrestamoDtoREV>()
                .ForMember(dest => dest.UsuarioNombre, opt => opt.MapFrom(src => src.Usuario.Nombre))
                .ForMember(dest => dest.LibroTitulo, opt => opt.MapFrom(src => src.Libro.Titulo))
                .ReverseMap();
        }
    }
}
