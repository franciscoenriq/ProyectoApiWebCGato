using BibliotecaAPI.Entidades;
using Microsoft.AspNetCore.Identity;

namespace BibliotecaAPI.Servicios
{
    public interface IServiciosUsuario
    {
        Task<Usuario?> ObtenerUsuario();
    }
}