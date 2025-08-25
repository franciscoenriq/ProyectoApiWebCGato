using System.ComponentModel;
using AutoMapper;
using Azure;
using BibliotecaAPI.Datos;
using BibliotecaAPI.DTOs;
using BibliotecaAPI.Entidades;
using BibliotecaAPI.Servicios;
using BibliotecaAPI.Servicios.V1;
using BibliotecaAPI.Utilidades;
using BibliotecaAPI.Utilidades.V1;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
namespace BibliotecaAPI.Controllers.V1
{
    [Authorize]
    [ApiController]
    [Route("api/v1/autores")]
    [Authorize(Policy = "esadmin")]
    [FiltroAgregarCabeceras("controlador","autores")]
    public class AutoresController: ControllerBase
    {
        private readonly ApplicationDbContext context;
        private readonly IMapper mapper;
        private readonly IAlacenadorArchivos almacenadorArchivos;
        private readonly IOutputCacheStore outputCacheStore;
        private readonly IServiciosAutores servicioAutoresV1;
        private const string contenedor = "autores";
        private const string cache = "auttores-obtener";


        public AutoresController(
            ApplicationDbContext context, IMapper mapper,
            IAlacenadorArchivos almacenadorArchivos,
            IOutputCacheStore outputCacheStore,
            IServiciosAutores servicioAutoresV1)
        {
            this.context = context;
            this.mapper = mapper;
            this.almacenadorArchivos = almacenadorArchivos;
            this.outputCacheStore = outputCacheStore;
            this.servicioAutoresV1 = servicioAutoresV1;
        }


        [HttpPost(Name = "CrearAutorV1")]
        public async Task<ActionResult> Post(AutorCreacionDTO autorCreacionDTO)
        {
            var autor = mapper.Map<Autor>(autorCreacionDTO);
            // esto es equivalente a add  de abajo context.Autores.Add(autor);
            context.Add(autor); //esta marcando el objeto autor para que sea guardado en el fututo cuando guardemos los cambios
            await context.SaveChangesAsync();
            await outputCacheStore.EvictByTagAsync(cache,default);
            var autorDTO = mapper.Map<AutorDTO>(autor);
            return CreatedAtRoute("ObtenerAutorv1", new {autor.id}, autorDTO);    
        }
        [HttpGet(Name ="ObtenerAutoresV1")]
        [AllowAnonymous]
        //[OutputCache(Tags = [cache])]
        [ServiceFilter<MiFiltroDeAccion>()]
        [FiltroAgregarCabeceras("accion","obtener-autores")]
        [ServiceFilter<HATEOASAutoresAttribute>()]  
         public async Task<IEnumerable<AutorDTO>> 
            Get( [FromQuery] PaginacionDTO paginacionDTO,
                [FromQuery] bool incluirHATEOAS = false
            )
        {
            return await servicioAutoresV1.Get(paginacionDTO);
        }

        
        [HttpGet("{id:int}", Name = "ObtenerAutorv1")] // api/autores/2 , 22 ....
        [AllowAnonymous]
        [EndpointSummary("obtiene autor por id")]
        [EndpointDescription("holaaaa")]
        [ProducesResponseType<AutorConLibros>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        //[OutputCache(Tags = [cache])]
        [ServiceFilter<HATEOASAutorAttribute>()]
        public async Task<ActionResult<AutorConLibros>> Get([Description("Id del autor")]int id)
        {
            var autor = await context.Autores
                .Include(x => x.Libros)
                .ThenInclude(x=>x.Libro)
                .FirstOrDefaultAsync(x => x.id == id);
            if (autor is null)
            {
                return NotFound();
            }
            var autorDTO = mapper.Map<AutorConLibros>(autor);

            return autorDTO;
        }


        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var autor = await context.Autores.FirstOrDefaultAsync(x => x.id == id);
            if (autor is null)
            {
                return NotFound();
            }
            context.Remove(autor);
            await context.SaveChangesAsync();
            await outputCacheStore.EvictByTagAsync(cache, default);
            await almacenadorArchivos.Borrar(autor.Foto, contenedor);
            return NoContent();
        }
        [HttpPut("{id:int}",Name ="ActualizarAutorV1")]
        public async Task<ActionResult> Put(int id,[FromForm] AutorCreacionDTOConFoto autorCreacionDTO)
        {
            var existeAutor = await context.Autores.AnyAsync(x => x.id == id);
            if (!existeAutor)
            {
                return NotFound();
            }
            var autor = mapper.Map<Autor>(autorCreacionDTO);
            autor.id = id;
            if (autorCreacionDTO.Foto is not null)
            {
                var fotoActual = await context
                                .Autores.Where(x => x.id == id)
                                .Select(x => x.Foto)
                                .FirstAsync();
                var url = await almacenadorArchivos.Editar(fotoActual, contenedor,
                    autorCreacionDTO.Foto);
                autor.Foto = url; 
            }

            context.Update(autor);
            await context.SaveChangesAsync();
            await outputCacheStore.EvictByTagAsync(cache, default);
            return NoContent(); 
        }
        [HttpPatch("{id:int}",Name ="PatchAutorV1")]
        public async Task<ActionResult> Patch(int id, JsonPatchDocument<AutorPatchDTO> patchDoc)
        {
            if (patchDoc == null)
            {
                return BadRequest();
            }
            var autorDB = await context.Autores.FirstOrDefaultAsync(x => x.id == id);

            if (autorDB == null)
            {
                return NotFound();
            }
            var autorPatchDTO = mapper.Map<AutorPatchDTO>(autorDB); 

            patchDoc.ApplyTo(autorPatchDTO,ModelState);

            var esValido = TryValidateModel(autorPatchDTO);
            if (!esValido)
            {
                return ValidationProblem();
            }
            mapper.Map(autorPatchDTO, autorDB);
            await context.SaveChangesAsync();
            await outputCacheStore.EvictByTagAsync(cache, default);
            return NoContent();
        }
        [HttpPost("con-foto")]
        public async Task<ActionResult> PostConFoto([FromForm]AutorCreacionDTOConFoto autorCreacionDTO)
        {
            var autor = mapper.Map<Autor>(autorCreacionDTO);

            if(autorCreacionDTO.Foto is not null)
            {
                var url = await almacenadorArchivos.Almacenar(contenedor,
                    autorCreacionDTO.Foto);
                autor.Foto = url;  
            }


            // esto es equivalente a add  de abajo context.Autores.Add(autor);
            context.Add(autor); //esta marcando el objeto autor para que sea guardado en el fututo cuando guardemos los cambios
            await context.SaveChangesAsync();
            var autorDTO = mapper.Map<AutorDTO>(autor);
            return CreatedAtRoute("ObtenerAutorv1", new { autor.id }, autorDTO);
        }

        [HttpGet("filtrar",Name ="FiltrarAutoresV1")]
        [AllowAnonymous]
        public async Task<ActionResult> Filtrar([FromQuery] AutorFiltroDTO autorFiltroDTO)
        {
            var queryable = context.Autores.AsQueryable();
            if (!string.IsNullOrEmpty(autorFiltroDTO.Nombres))
            {
                queryable = queryable.Where(x => x.Nombres.Contains(autorFiltroDTO.Nombres));

            }
            if (!string.IsNullOrEmpty(autorFiltroDTO.Apellidos))
            {
                queryable = queryable.Where(x => x.Apellidos.Contains(autorFiltroDTO.Apellidos));

            }
            if (autorFiltroDTO.IncluirLibros)
            {
                queryable = queryable.Include(x => x.Libros).ThenInclude(x => x.Libro);
            }

            if (autorFiltroDTO.TieneFoto.HasValue)
            {
                if (autorFiltroDTO.TieneFoto.Value)
                {
                    queryable = queryable.Where(x => x.Foto != null);
                }
                else
                {
                    queryable = queryable.Where(x => x.Foto == null);
                }
            }
            if (autorFiltroDTO.TieneLibros.HasValue)
            {
                if (autorFiltroDTO.TieneLibros.Value)
                {
                    queryable = queryable.Where(x => x.Libros.Any());
                }
                else
                {
                    queryable = queryable.Where(x => !x.Libros.Any());
                }
            }
            if (!string.IsNullOrEmpty(autorFiltroDTO.TituloLibro))
            {
                queryable = queryable.Where(x =>
                    x.Libros.Any(y => y.Libro!.Nombre.Contains(autorFiltroDTO.TituloLibro)));
            }

            var autores = await queryable.OrderBy(x => x.Nombres)
                            .Paginar(autorFiltroDTO.PaginacionDTO)
                            .ToListAsync();
            if (autorFiltroDTO.IncluirLibros)
            {
                var autoresDTO = mapper.Map<IEnumerable<AutorConLibros>>(autores);
                return Ok(autoresDTO);
            }
            else
            {
                var autoresDTO = mapper.Map<IEnumerable<AutorDTO>>(autores);
                return Ok(autoresDTO);
            }

        }
    }
}
