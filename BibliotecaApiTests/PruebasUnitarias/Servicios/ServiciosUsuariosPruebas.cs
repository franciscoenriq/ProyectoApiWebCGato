using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using BibliotecaAPI.Entidades;
using BibliotecaAPI.Servicios;
using BibliotecaApiTests.Utilidades;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using NSubstitute;

namespace BibliotecaApiTests.PruebasUnitarias.Servicios
{
    [TestClass]
    public class ServiciosUsuariosPruebas:BasePrueba
    {
        private UserManager<Usuario> userManager = null!;
        private IHttpContextAccessor contextAccessor = null!;
        private ServiciosUsuario servicioUsuarios = null!;

        [TestInitialize]
        public void SetUp()
        {
            userManager = Substitute.For<UserManager<Usuario>>(
               Substitute.For<IUserStore<Usuario>>(),null,null,null,null,null,null,null,null     );
            contextAccessor = Substitute.For<IHttpContextAccessor>();
            servicioUsuarios = new ServiciosUsuario(userManager, contextAccessor);

        
        }
        [TestMethod]
        public async Task ObtenerUsuario_RetornarNulo_CuandoNoHayClaimEmail()
        {
            //prepraracion 

            var httpContext = new DefaultHttpContext();
            contextAccessor.HttpContext.Returns(httpContext);
            //prueba 
            var usuario = await servicioUsuarios.ObtenerUsuario();

            //verificaicon 
            Assert.IsNull(usuario); 
        }

        [TestMethod]
        public async Task ObtenerUsuario_RetornaUsuario_CuandoHayClaimEmail()
        {
            //prepraracion

            var email = "prueba@hormail.com";
            var usuarioEsperado = new Usuario { Email = email };
            userManager.FindByEmailAsync(email)!.Returns(Task.FromResult(usuarioEsperado));

            var claims = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim("email",email)
            }));

            var httpContext = new DefaultHttpContext() { User= claims};
            contextAccessor.HttpContext.Returns(httpContext);
            //prueba 
            var usuario = await servicioUsuarios.ObtenerUsuario();

            //verificaicon 
            Assert.IsNotNull(usuario);
            Assert.AreEqual(expected: email, actual: usuario.Email);
        }

        [TestMethod]
        public async Task ObtenerUsuario_RetornaNulo_CuandoUsuarioNoExiste()
        {
            //prepraracion

            var email = "prueba@hormail.com";
            var usuarioEsperado = new Usuario { Email = email };
            userManager.FindByEmailAsync(email)!.Returns(Task.FromResult<Usuario>(null!));

            var claims = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
            {
                new Claim("email",email)
            }));

            var httpContext = new DefaultHttpContext() { User = claims };
            contextAccessor.HttpContext.Returns(httpContext);
            //prueba 
            var usuario = await servicioUsuarios.ObtenerUsuario();

            //verificaicon 
            Assert.IsNull(usuario);

        }



    }
}
