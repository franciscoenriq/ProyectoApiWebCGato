using BibliotecaAPI.DTOs;
using BibliotecaAPI.Servicios.V1;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BibliotecaAPI.Utilidades.V1
{
    public class HATEOASAutorAttribute:HATEOASFilterAttribute
    {
        private readonly IGeneradorEnlaces generadorEnlaces;

        public HATEOASAutorAttribute(IGeneradorEnlaces generadorEnlaces)
        {
            this.generadorEnlaces = generadorEnlaces;
        }
        public override async Task OnResultExecutionAsync
            (ResultExecutingContext context, ResultExecutionDelegate next)
        {
            var incluirHATESOAS = DebeIncluirHateOAS(context);
            if (!incluirHATESOAS)
            {
                await next();
                return;
            }
            var result = context.Result as ObjectResult;
            var modelo = result!.Value as AutorDTO ?? throw new ArgumentNullException("se esperaba una instancia de AutorDTO");
            await generadorEnlaces.GenerarEnlace(modelo);
            await next();
        }


    }
}
