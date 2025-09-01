using System.Security.Claims;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BibliotecaApiTests.Utilidades
{
    public class UsuarioFalsoFiltro : IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            //antes de la accion 

            context.HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity(new List<Claim>
            {
                new Claim("email","ejemplo@hotmail.com")
            },"prueba"));
            await next();
        }
    }
}
