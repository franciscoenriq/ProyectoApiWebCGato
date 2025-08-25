using BibliotecaAPI.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BibliotecaAPI.Controllers.V1
{
    [ApiController]
    [Route("api/v1")]
    [Authorize]
    public class RootController:ControllerBase
    {
        private readonly IAuthorizationService authorizationService;

        public RootController(IAuthorizationService authorizationService)
        {
            this.authorizationService = authorizationService;
        }
        [HttpGet(Name ="ObtenerRootV1")]
        [AllowAnonymous]
        public async Task<IEnumerable<DatosHATEOASDTO>> Get()
        {
            var esAdmin = await authorizationService.AuthorizeAsync(User, "esadmin");
            var datosHATEOAS = new List<DatosHATEOASDTO>();

            //acciones que cualquier usuario puede acceder
            datosHATEOAS.Add(new DatosHATEOASDTO(Enlace:Url.Link("ObtenerRootV1",new {})!,
                Descripcion:"self",Metodo:"GET"));
            datosHATEOAS.Add(new DatosHATEOASDTO(Enlace: Url.Link("ObtenerAutoresV1", new { })!,
                Descripcion: "autores-obtener", Metodo: "GET"));

            if (User.Identity!.IsAuthenticated) {
            //acciones para usuarios autenticados
            }
            //acciones que solo usuarios autorizados pueden acceder 
            if (esAdmin.Succeeded)
            {
                
                datosHATEOAS.Add(new DatosHATEOASDTO(Enlace: Url.Link("CrearAutorV1", new { })!,
                    Descripcion: "autor-crear", Metodo: "POST"));
            }

            return datosHATEOAS;
        }
        
    }
}
