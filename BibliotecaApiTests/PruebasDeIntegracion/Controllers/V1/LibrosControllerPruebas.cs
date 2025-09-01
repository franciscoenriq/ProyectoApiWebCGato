using System.Net;
using BibliotecaAPI.DTOs;
using BibliotecaApiTests.Utilidades;

namespace BibliotecaApiTests.PruebasDeIntegracion.Controllers.V1
{
    [TestClass]
    public class LibrosControllerPruebas:BasePrueba
    {
        private readonly string url = "/api/v1/libros";
        private readonly string nombreBD = Guid.NewGuid().ToString();   

        [TestMethod]

        public async Task Post_Devuelve400_CuandoAutoresIdsEsVacio()
        {
            //preparacion 
            var factory = ConstruirWebApplicationFactory(nombreBD);
            var cliente = factory.CreateClient();
            var libroCreacionDTO = new LibroCreacionDTO
            {
                Nombre = "Titutlo"
            };
            //prueba 
            var respuesta = await cliente.PostAsJsonAsync(url, libroCreacionDTO);

            //verificacion 
            Assert.AreEqual(expected: HttpStatusCode.BadRequest, actual: respuesta.StatusCode);
        }
    }
}
