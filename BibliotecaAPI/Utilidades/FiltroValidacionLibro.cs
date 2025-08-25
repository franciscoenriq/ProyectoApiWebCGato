using BibliotecaAPI.Datos;
using BibliotecaAPI.DTOs;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaAPI.Utilidades
{
    public class FiltroValidacionLibro : IAsyncActionFilter
    {
        private readonly ApplicationDbContext dbContext;

        public FiltroValidacionLibro(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            if(context.ActionArguments.TryGetValue("libroCreacionDTO", out var value) || 
                value is not LibroCreacionDTO libroCreacionDTO)
            {
                context.ModelState.AddModelError(string.Empty, "El modelo enviado no es valido");
                context.Result = context.ModelState.ConstruirProblemDetail();
                return;
            }

            if (libroCreacionDTO is null || libroCreacionDTO.AutoresIds.Count == 0)
            {
                context.ModelState.AddModelError(nameof(libroCreacionDTO.AutoresIds),
                    "No se puede crear un libro si autores");
                context.Result = context.ModelState.ConstruirProblemDetail();
                return;
            }
            var autoresIdsExisten = await dbContext.Autores
                                    .Where(x => libroCreacionDTO.AutoresIds.Contains(x.id))
                                    .Select(x => x.id).ToListAsync();
            if (autoresIdsExisten.Count != libroCreacionDTO.AutoresIds.Count)
            {
                var autoresNoexisten = libroCreacionDTO.AutoresIds.Except(autoresIdsExisten);
                var autoresNoexistenString = string.Join(",", autoresNoexisten);
                var mensajeError = $"Los siguientes autores no existen {autoresNoexistenString}";
                context.ModelState.AddModelError(nameof(libroCreacionDTO.AutoresIds), mensajeError);
                context.Result = context.ModelState.ConstruirProblemDetail();
                return;
            }
            await next();   
        }
    }
}
