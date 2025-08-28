using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaAPI.Validaciones;

namespace BibliotecaApiTests.PruebasUnitarias.Validaciones
{
    [TestClass]
    public class PrimeraLettraMayusculaAttributePruebas
    {
        [TestMethod]
        [DataRow("")]
        [DataRow("  ")]
        [DataRow(null)]
        [DataRow("Francisco")]
        public void iIsValid_RetornaExitoso_SiValueNotieneLapRimeraLetraMinuscula(string value)
        {
            //Preparacion
            var primeraLetraMayusculaAttribute = new PrimeraLetraMayusculaAttribute();
            var validationContext = new ValidationContext(new object());

            //Prueba 
            var resultado = primeraLetraMayusculaAttribute.GetValidationResult(value, validationContext);

            //Verificacion

            Assert.AreEqual(expected: ValidationResult.Success, resultado); 
        }


        [TestMethod]
        [DataRow("francisco")]
        public void iIsValid_RetornaError_SiValueTieneLapRimeraLetraMinuscula(string value)
        {
            //Preparacion
            var primeraLetraMayusculaAttribute = new PrimeraLetraMayusculaAttribute();
            var validationContext = new ValidationContext(new object());

            //Prueba 
            var resultado = primeraLetraMayusculaAttribute.GetValidationResult(value, validationContext);

            //Verificacion

            Assert.AreEqual(expected: "La primera letra debe ser mayúscula", 
                actual : resultado!.ErrorMessage);
        }



    }
}
