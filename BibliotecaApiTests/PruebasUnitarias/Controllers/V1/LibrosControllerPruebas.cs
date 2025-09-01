using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaAPI.Controllers.V1;
using BibliotecaAPI.DTOs;
using BibliotecaApiTests.Utilidades;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.OutputCaching;

namespace BibliotecaApiTests.PruebasUnitarias.Controllers.V1
{
    [TestClass] 
    public class LibrosControllerPruebas:BasePrueba
    {
        [TestMethod]
        public async Task GetRetornaCeroLibros_CuandoNoHayLibros()
        {
            //preparacion 
            var nombreBD = Guid.NewGuid().ToString();
            var context = ConstruirContext(nombreBD);
            var mapper = ConfigurarAutoMapper();
            IOutputCacheStore outputCacheStore = null!;

            var controller = new LibrosControlller(context, mapper, null!, outputCacheStore);
            // aca usamos este http context 
            controller.ControllerContext.HttpContext = new DefaultHttpContext();
            
            var paginacionDTO = new PaginacionDTO(1, 1);

            // Prueba 
            var respuesta = await controller.Get(paginacionDTO);

            //Verificacion 
            Assert.AreEqual(expected: 0, actual: respuesta.Count());
        }

    }
}
