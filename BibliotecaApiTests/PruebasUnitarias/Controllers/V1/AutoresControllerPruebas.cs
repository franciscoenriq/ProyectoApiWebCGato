using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure;
using BibliotecaAPI.Controllers.V1;
using BibliotecaAPI.DTOs;
using BibliotecaAPI.Entidades;
using BibliotecaAPI.Servicios;
using BibliotecaAPI.Servicios.V1;
using BibliotecaApiTests.Utilidades;
using BibliotecaApiTests.Utilidades.Dobles;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace BibliotecaApiTests.PruebasUnitarias.Controllers.V1
{
    [TestClass]
    public class AutoresControllerPruebas: BasePrueba
    {
        IAlacenadorArchivos almacenadorArchivos = null!;
        ILogger<AutoresController> logger = null!;
        IOutputCacheStore outputCacheStore = null!;
        IServiciosAutores serviciosAutores = null!;
        private string nombreBD = Guid.NewGuid().ToString();
        private AutoresController controller = null!;

        [TestInitialize]
        public void SetUp()
        {
            var context = ConstruirContext(nombreBD);
            var mapper = ConfigurarAutoMapper();
            almacenadorArchivos = Substitute.For<IAlacenadorArchivos>();
            logger = Substitute.For<ILogger<AutoresController>>();
            outputCacheStore = Substitute.For<IOutputCacheStore>();
            serviciosAutores = Substitute.For<IServiciosAutores>();//esto es el paquete que instalamos de nsubstitute
            controller = new AutoresController(context, mapper, almacenadorArchivos,
                 outputCacheStore, serviciosAutores);
        }



        [TestMethod]
        public async Task Get_Retorna404_CuandoAutorConIdNoExiste()
        {
            //preparacion 


            //prueba 
            var respuesta = await controller.Get(1);

            //verificacion 
            var resultado = respuesta.Result as StatusCodeResult;
            Assert.AreEqual(expected: 404, actual: resultado!.StatusCode);   
        }


        [TestMethod]
        public async Task Get_RetornaAutor_CuandoAutorConIdExiste()
        {
            //preparacion 

            var context = ConstruirContext(nombreBD);
            context.Autores.Add(new BibliotecaAPI.Entidades.Autor { Nombres = "Francisco", Apellidos = "Gavilan" });
            context.Autores.Add(new BibliotecaAPI.Entidades.Autor { Nombres = "Ramon", Apellidos = "Valdez" });

            await context.SaveChangesAsync(); 

            //prueba 
            var respuesta = await controller.Get(1);

            //verificacion 
            var resultado = respuesta.Value;

            Assert.AreEqual(expected: 1, actual: resultado!.Id);
        }
        [TestMethod]
        public async Task Get_RetornaAutorConLibros_CuandoAutorTieneLibros()
        {
            
            var context = ConstruirContext(nombreBD);

            var libro1 = new Libro { Nombre = "Libro1" };
            var libro2 = new Libro { Nombre = "Libro2" };
            var autor = new Autor
            {
                Nombres = "Francisco",
                Apellidos = "Almeida",
                Libros = new List<AutorLibro>
                {
                    new AutorLibro{Libro = libro1},
                    new AutorLibro{Libro=libro2},
                }
            };
            context.Add(autor);


            await context.SaveChangesAsync();
            //ahora el setup se encagar de esto 
            //var context2 = ConstruirContext(nombreBD);//debemos si o si darle otro contexto para leer los datos, porque el context 1 esta contaminado
            //var controller = new AutoresController(context2, mapper, almacenadorArchivos,
            //     outputCacheStore, serviciosAutores
            //    );

            //prueba 
            var respuesta = await controller.Get(1);

            //verificacion 
            var resultado = respuesta.Value;

            Assert.AreEqual(expected: 1, actual: resultado!.Id);
            Assert.AreEqual(expected: 2, actual: resultado.Libros.Count);
        }

        [TestMethod]
        public async Task Get_DebeLlamarGetDelServicioAutores()
        {
            //preparacion
            
            var paginacionDTO = new PaginacionDTO(2, 3);
            //prueba 
            await controller.Get(paginacionDTO);

            //verificacion 
            await serviciosAutores.Received(1).Get(paginacionDTO);
        }
        [TestMethod]
        public async Task Post_DebeCrearAutor_CuandoEnviamosAutor()
        {
            var context = ConstruirContext(nombreBD);

            var nuevoAutor = new AutorCreacionDTO { Nombres = "nuevo", Apellidos = " autor" };
            //prueba 

            var respuesta = await controller.Post(nuevoAutor);

            //verificacion 
            var resultado = respuesta as CreatedAtRouteResult;
            Assert.IsNotNull(resultado);
            var contexto2 = ConstruirContext(nombreBD); // se crea un nuevo contexto para evitar trabajar con contexto contaminado 

            var cantidad = await contexto2.Autores.CountAsync();
            Assert.AreEqual(expected: 1, actual:cantidad);

        }
        [TestMethod]
        public async Task Put_Retorna404_CuandoAutorNoExiste()
        {
            //prueba 
            var respuesta = await controller.Put(1, autorCreacionDTO: null!);
            //verificacion 

            var resultado = respuesta as StatusCodeResult;
            Assert.AreEqual(404, resultado!.StatusCode);        
        }

        private const string contenedor = "autores";
        private const string cache = "auttores-obtener";
        [TestMethod]
        public async Task Put_ActualizaAutor_CuandoEnviamosAutorSinFoto()
        {
            //preparacion 
            var context = ConstruirContext(nombreBD);
            context.Autores.Add(new Autor
            {
                Nombres = "Francisco",
                Apellidos = "Almeida",
                Identificacion = "Id"
            });
            await context.SaveChangesAsync();
            var AutorCreacionDTO = new AutorCreacionDTOConFoto
            {
                Nombres = "Francisco2",
                Apellidos = "Almeida2",
                Identificacion = "Id2"
            };

            //prueba 
            var respuesta = await controller.Put(1, AutorCreacionDTO);
            //verificacion 

            var resultado = respuesta as StatusCodeResult;
            Assert.AreEqual(204, resultado!.StatusCode);

            var context3 = ConstruirContext(nombreBD);
            var autorActualizado = await context3.Autores.SingleAsync();
            Assert.AreEqual(expected: "Francisco2", actual: autorActualizado.Nombres);
            Assert.AreEqual(expected: "Almeida2", actual: autorActualizado.Apellidos);
            Assert.AreEqual(expected: "Id2", actual: autorActualizado.Identificacion);
            await outputCacheStore.Received(1).EvictByTagAsync(cache, default);
            await almacenadorArchivos.DidNotReceiveWithAnyArgs().Editar(default, default!, default!);
        }


        [TestMethod]
        public async Task Put_ActualizaAutor_CuandoEnviamosAutorConFoto()
        {
            //preparacion 
            var context = ConstruirContext(nombreBD);

            var urlAnterior = "URL-1";
            var urlNueva = "URL-2";
            almacenadorArchivos.Editar(default, default!, default!).ReturnsForAnyArgs(urlNueva);

            context.Autores.Add(new Autor
            {
                Nombres = "Francisco",
                Apellidos = "Almeida",
                Identificacion = "Id",
                Foto = urlAnterior
            });
            await context.SaveChangesAsync();
            var formFile = Substitute.For<IFormFile>();
            var AutorCreacionDTO = new AutorCreacionDTOConFoto
            {
                Nombres = "Francisco2",
                Apellidos = "Almeida2",
                Identificacion = "Id2",
                Foto = formFile
            };

            //prueba 
            var respuesta = await controller.Put(1, AutorCreacionDTO);
            //verificacion 

            var resultado = respuesta as StatusCodeResult;
            Assert.AreEqual(204, resultado!.StatusCode);

            var context3 = ConstruirContext(nombreBD);
            var autorActualizado = await context3.Autores.SingleAsync();
            Assert.AreEqual(expected: "Francisco2", actual: autorActualizado.Nombres);
            Assert.AreEqual(expected: "Almeida2", actual: autorActualizado.Apellidos);
            Assert.AreEqual(expected: "Id2", actual: autorActualizado.Identificacion);
            Assert.AreEqual(expected: urlNueva, actual: autorActualizado.Foto);
            await outputCacheStore.Received(1).EvictByTagAsync(cache, default);
            await almacenadorArchivos.Received(1).Editar(urlAnterior, contenedor, formFile);

        }


        [TestMethod]
        public async Task Patch_Retorna400_CuandoPatchDocEsNulo()
        {
            //prueba 
            var respuesta = await controller.Patch(1, patchDoc: null!);


            // verificacion 
            var resultado = respuesta as StatusCodeResult;
            Assert.Equals(400,resultado!.StatusCode);   
        }

        [TestMethod]
        public async Task Patch_Retorna404_CuandoAutorNoExiste()
        {
            //preparacion 
            var patchDoc = new JsonPatchDocument<AutorPatchDTO>();
            //prueba
            var respuesta = await controller.Patch(1, patchDoc);

            // verificacion 
            var resultado = respuesta as StatusCodeResult;
            Assert.Equals(400, resultado!.StatusCode);
        }

        [TestMethod]
        public async Task Patch_RetornarValidationProblem_CuandoHayErrorDeValidacion()
        {
            //prepraracion 
            var context = ConstruirContext(nombreBD);
            context.Autores.Add(
                new Autor 
                {
                    Nombres="Francisco",
                    Apellidos = "Almeida",
                    Identificacion ="123"
                });
            await context.SaveChangesAsync();
            var objectValidator = Substitute.For<IObjectModelValidator>();
            controller.ObjectValidator = objectValidator;
            var mensajeError = "mensaje de error";
            controller.ModelState.AddModelError("", mensajeError);

            var patchDoc = new JsonPatchDocument<AutorPatchDTO>();

            //prueba 
            var respuesta = await controller.Patch(1, patchDoc);

            // verificacion 
            var resultado = respuesta as ObjectResult;
            var problemDetails = resultado!.Value as ValidationProblemDetails;
            Assert.IsNotNull(problemDetails);
            Assert.AreEqual(expected: 1, actual: problemDetails.Errors.Keys.Count);
            Assert.AreEqual(expected: mensajeError, actual: problemDetails.Errors.Values.First().First());
        }

        [TestMethod]
        public async Task Patch_ActualizaUnCampo_CuandoSeLeEnviaUnaOperacion()
        {
            //prepraracion 
            var context = ConstruirContext(nombreBD);
            context.Autores.Add(
                new Autor
                {
                    Nombres = "Francisco",
                    Apellidos = "Almeida",
                    Identificacion = "123",
                    Foto = "URL-1"
                });
            await context.SaveChangesAsync();
            var objectValidator = Substitute.For<IObjectModelValidator>();
            controller.ObjectValidator = objectValidator;


            var patchDoc = new JsonPatchDocument<AutorPatchDTO>();
            patchDoc.Replace(a => a.Nombres, "Francisco2");

            //prueba 
            var respuesta = await controller.Patch(1, patchDoc);

            // verificacion 
            var resultado = respuesta as StatusCodeResult;
            Assert.AreEqual(expected: 204, resultado!.StatusCode);
            await outputCacheStore.Received(1).EvictByTagAsync(cache, default);

            var context2 = ConstruirContext(nombreBD);

            var autorBD = await context2.Autores.SingleAsync();
            Assert.AreEqual(expected:"Francisco2", autorBD.Nombres);
            Assert.AreEqual(expected: "Almeida", autorBD.Apellidos);
            Assert.AreEqual(expected: "123", autorBD.Identificacion);
            Assert.AreEqual(expected: "URL-1", autorBD.Foto);

        }


        [TestMethod]

        public async Task Delete_Retorna404_CuandoAutorNoExiste()
        {
            //Preuba 
            var respuesta = await controller.Delete(1);


            //verificacion 

            var resultado = respuesta as StatusCodeResult; 
            Assert.AreEqual(404, resultado!.StatusCode);
        }

        [TestMethod]

        public async Task Delete_BorraAutor_CuandoAutorExiste()
        {
            //Prepraracion 
            var urlFoto = "URL-1";
            var context = ConstruirContext(nombreBD);
            context.Autores.Add(new Autor
            {
                Nombres = "Autor1",
                Apellidos = "Autor1",
                Foto = urlFoto
            });
            context.Autores.Add(new Autor
            {
                Nombres = "Autor1",
                Apellidos = "Autor1"
            });
            //Preuba 
            var respuesta = await controller.Delete(1);


            //verificacion 

            var resultado = respuesta as StatusCodeResult;
            Assert.AreEqual(204, resultado!.StatusCode);
            var context2 = ConstruirContext(nombreBD);
            var cantidadAutores = await context2.Autores.CountAsync();
            Assert.AreEqual(expected:1 , actual:cantidadAutores);
            var autor2Existe = await context2.Autores.AnyAsync(x => x.Nombres == "Autor2");
            Assert.IsTrue(autor2Existe);

            await outputCacheStore.Received(1).EvictByTagAsync(cache, default);
            await almacenadorArchivos.Received(1).Borrar(urlFoto, contenedor);
        }
    }
}
