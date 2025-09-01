using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaAPI.Controllers.V1;
using BibliotecaAPI.DTOs;
using BibliotecaAPI.Entidades;
using BibliotecaAPI.Servicios;
using BibliotecaApiTests.Utilidades;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using NSubstitute;

namespace BibliotecaApiTests.PruebasUnitarias.Controllers.V1
{
    [TestClass]
    public class UsuariosControllerPruebas: BasePrueba
    {
        private string nombreBD = Guid.NewGuid().ToString();
        private UserManager<Usuario> userManager = null!;
        private SignInManager<Usuario> signInManager = null!;
        private UsuariosController controller = null!;

        [TestInitialize]
        public void SetUp()
        {
            var context = ConstruirContext(nombreBD);
            userManager = Substitute.For<UserManager<Usuario>>(
               Substitute.For<IUserStore<Usuario>>(), null, null, null, null, null, null, null, null);
            var miConfiguracion = new Dictionary<string, string>
            {
                {
                    "llavejwt","lkdsjkfladsjfklKLDSFJLKDSF"
                }
            };
            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(miConfiguracion!)
                .Build();

            var contextAccessor = Substitute.For<IHttpContextAccessor>();
            var userClaimsFactory = Substitute.For<IUserClaimsPrincipalFactory<Usuario>>();
            signInManager = Substitute.For<SignInManager<Usuario>>(userManager,
                contextAccessor, userClaimsFactory, null, null, null, null);

            var servicioUsuarios = Substitute.For<IServiciosUsuario>();
            var mapper = ConfigurarAutoMapper();

            controller = new UsuariosController(userManager, configuration, signInManager,
                servicioUsuarios, context, mapper);

        }


        [TestMethod]
        public async Task Registrar_DevuelveValidationProblem_CuandoNoEsExitoso()
        {
            //Preparacion 
            var mensajeDeError = "prueba";
            var credenciales = new CredencialesUsuariosDTO
            {
                Email = "prueba@hotmail.com",
                Password = "aA123456!"
            };
            userManager.CreateAsync(Arg.Any<Usuario>(), Arg.Any<string>())
                .Returns(IdentityResult.Failed(new IdentityError
                {
                    Code = "prueba",
                    Description = mensajeDeError
                }));
            //Prueba 
            var respuesta = await controller.Registrar(credenciales);
            //verificacion 
            var resultado = respuesta.Result as ObjectResult;
            var problemDetails = resultado!.Value as ValidationProblemDetails;
            Assert.IsNotNull(problemDetails);
            Assert.AreEqual(expected: 1, actual: problemDetails.Errors.Keys.Count);
            Assert.AreEqual(expected: mensajeDeError, actual: problemDetails.Errors.Values.First().First());
        }
        [TestMethod]
        public async Task Registrar_DevuelveToken_CuandoEsExitoso()
        {
            //Preparacion 
            var mensajeDeError = "prueba";
            var credenciales = new CredencialesUsuariosDTO
            {
                Email = "prueba@hotmail.com",
                Password = "aA123456!"
            };
            userManager.CreateAsync(Arg.Any<Usuario>(), Arg.Any<string>())
                .Returns(IdentityResult.Success);
            //Prueba 
            var respuesta = await controller.Registrar(credenciales);
            //verificacion 
            Assert.IsNotNull(respuesta.Value);
            Assert.IsNotNull(respuesta.Value.Token);
        }

        [TestMethod]
        public async Task Login_DevuelveValidationProblem_CuandoUsuarioNoExiste()
        {

            //Preparacion 

            var credenciales = new CredencialesUsuariosDTO
            {
                Email = "prueba@hotmail.com",
                Password = "aA123456!"
            };
            userManager.FindByEmailAsync(credenciales.Email)!.Returns(Task.FromResult<Usuario>(null!));
            //prueba 
            
            var respuesta = await controller.Login(credenciales);

            //verificacion 
            var resultado = respuesta.Result as ObjectResult;
            var problemDetails = resultado!.Value as ValidationProblemDetails;
            Assert.IsNotNull(problemDetails);
            Assert.AreEqual(expected: 1, actual: problemDetails.Errors.Keys.Count);
            Assert.AreEqual(expected: "Login incorrecto",
                actual: problemDetails.Errors.Values.First().First());

        }


        [TestMethod]
        public async Task Login_DevuelveValidationProblem_CuandoLoginEsIncorrecto()
        {

            //Preparacion 

            var credenciales = new CredencialesUsuariosDTO
            {
                Email = "prueba@hotmail.com",
                Password = "aA123456!"
            };

            var usuario = new Usuario { Email = credenciales.Email };
            userManager.FindByEmailAsync(credenciales.Email)!.Returns(Task.FromResult<Usuario>(null!));
            signInManager.CheckPasswordSignInAsync(usuario, credenciales.Password, false)
                .Returns(Microsoft.AspNetCore.Identity.SignInResult.Failed);

            //prueba 

            var respuesta = await controller.Login(credenciales);

            //verificacion 
            var resultado = respuesta.Result as ObjectResult;
            var problemDetails = resultado!.Value as ValidationProblemDetails;
            Assert.IsNotNull(problemDetails);
            Assert.AreEqual(expected: 1, actual: problemDetails.Errors.Keys.Count);
            Assert.AreEqual(expected: "Login incorrecto",
                actual: problemDetails.Errors.Values.First().First());

        }

        [TestMethod]
        public async Task Login_DevuelveToken_CuandoLoginEsCorrecto()
        {

            //Preparacion 

            var credenciales = new CredencialesUsuariosDTO
            {
                Email = "prueba@hotmail.com",
                Password = "aA123456!"
            };

            var usuario = new Usuario { Email = credenciales.Email };
            userManager.FindByEmailAsync(credenciales.Email)!.Returns(Task.FromResult<Usuario>(null!));
            signInManager.CheckPasswordSignInAsync(usuario, credenciales.Password, false)
                .Returns(Microsoft.AspNetCore.Identity.SignInResult.Success);

            //prueba 

            var respuesta = await controller.Login(credenciales);

            //verificacion 
            Assert.IsNotNull(respuesta.Value);
            Assert.IsNotNull(respuesta.Value.Token);    

        }
    }
}
