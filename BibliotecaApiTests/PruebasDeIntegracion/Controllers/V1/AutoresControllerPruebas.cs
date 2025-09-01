using System.Net;
using BibliotecaAPI.DTOs;
using BibliotecaAPI.Entidades;
using BibliotecaApiTests.Utilidades;

using System.Text.Json;
using System.Security.Claims;
namespace BibliotecaApiTests.PruebasDeIntegracion.Controllers.V1
{
    [TestClass]
    public class AutoresControllerPruebas:BasePrueba
    {
        private static readonly string url = "/api/v1/autores";
        private string nombreBD = Guid.NewGuid().ToString();    
        [TestMethod]
        public async Task Get_Devuelve404_CuandoAutorNoExiste()
        {

            //prepracion 
            var factory = ConstruirWebApplicationFactory(nombreBD);
            var cliente = factory.CreateClient(); //para realizar peticiones http 
            //prueba
            var respuesta = await cliente.GetAsync($"{url}/1");
            //verificacion 
            var statusCode = respuesta.StatusCode;
            Assert.AreEqual(expected: HttpStatusCode.NotFound, actual: respuesta.StatusCode);

        }
        [TestMethod]
        public async Task Get_DevuelveAutor_CuandoAutorExiste()
        {

            //prepracion 
            var context = ConstruirContext(nombreBD);
            context.Autores.Add(new Autor { Nombres="Felipe",Apellidos="Gavilan"});
            context.Autores.Add(new Autor { Nombres = "Francisco", Apellidos = "Almeida" });
            await context.SaveChangesAsync();   

            var factory = ConstruirWebApplicationFactory(nombreBD);
            var cliente = factory.CreateClient(); //para realizar peticiones http 
            //prueba
            var respuesta = await cliente.GetAsync($"{url}/1");

            //verificacion 
            respuesta.EnsureSuccessStatusCode();//VERIFICA QUE TUVIMOS ALGUN CODIGO 200 
            var autor = JsonSerializer.Deserialize<AutorConLibros>(
                await respuesta.Content.ReadAsStringAsync(),
                jsonSerializerOptions)!;

            Assert.AreEqual(expected: 1, actual: autor.Id);

        }
        [TestMethod]
        public async Task Post_Devuelve401_CuandoUsuarioNoEstaAutenticado()
        {
            //preparacion 
            var factory = ConstruirWebApplicationFactory(nombreBD, ignorarSeguridad: false);

            var cliente = factory.CreateClient();
            var autorCreacionDTO = new AutorCreacionDTO { 
                Nombres = "Francisco", 
                Apellidos = "Almeida" ,
                Identificacion = "123"
            };
            //prueba 
            var respuesta = await cliente.PostAsJsonAsync(url,autorCreacionDTO);

            //verificacion 
            Assert.AreEqual(expected:HttpStatusCode.Unauthorized, respuesta.StatusCode);    
        }


        [TestMethod]
        public async Task Post_Devuelve403_CuandoUsuarioNoEsAdmin()
        {
            //preparacion 
            var factory = ConstruirWebApplicationFactory(nombreBD, ignorarSeguridad: false);
            var token = await CrearUsuario(nombreBD, factory);  

            var cliente = factory.CreateClient();

            cliente.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var autorCreacionDTO = new AutorCreacionDTO
            {
                Nombres = "Francisco",
                Apellidos = "Almeida",
                Identificacion = "123"
            };
            //prueba 
            var respuesta = await cliente.PostAsJsonAsync(url, autorCreacionDTO);

            //verificacion 
            Assert.AreEqual(expected: HttpStatusCode.Forbidden, respuesta.StatusCode);
        }


        [TestMethod]
        public async Task Post_Devuelve201_CuandoUsuarioEsAdmin()
        {
            //preparacion 
            var factory = ConstruirWebApplicationFactory(nombreBD, ignorarSeguridad: false);

            var claims = new List<Claim> { adminClaim };    
            var token = await CrearUsuario(nombreBD, factory,claims);

            var cliente = factory.CreateClient();

            cliente.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var autorCreacionDTO = new AutorCreacionDTO
            {
                Nombres = "Francisco",
                Apellidos = "Almeida",
                Identificacion = "123"
            };
            //prueba 
            var respuesta = await cliente.PostAsJsonAsync(url, autorCreacionDTO);

            //verificacion 

            respuesta.EnsureSuccessStatusCode();    

            Assert.AreEqual(expected: HttpStatusCode.Created, respuesta.StatusCode);
        }

    }
}
