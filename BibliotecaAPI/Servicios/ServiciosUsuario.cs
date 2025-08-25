using BibliotecaAPI.Entidades;
using Microsoft.AspNetCore.Identity;

namespace BibliotecaAPI.Servicios
{
    //para obtener el id del usuario a partir de jwt 
    public class ServiciosUsuario : IServiciosUsuario
    {
        private readonly UserManager<Usuario> userManager;
        private readonly IHttpContextAccessor contextAccesor; // para sacar los claims del usuario

        public ServiciosUsuario(UserManager<Usuario> userManager,
            IHttpContextAccessor contextAccessor)
        {
            this.userManager = userManager;
            this.contextAccesor = contextAccessor;
        }
        public async Task<Usuario?> ObtenerUsuario()
        {
            var emailClaim = contextAccesor.HttpContext!.User.Claims.Where(x => x.Type == "email").FirstOrDefault();
            if (emailClaim is null)
            {
                return null;
            }
            var email = emailClaim.Value;
            return await userManager.FindByEmailAsync(email);
        }
    }
}
