using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using ProyectoJeringozo;
using Xunit;


namespace ProyectoJeringozo.Tests
{
    public class JeringozoTests
    {
        [Fact]
        public void Encriptar_gato_Devuelve_Gapatapo()
        {

            Jeringozo jeringoso = new Jeringozo();

            string resultado = jeringoso.Encriptar("gato");

            Assert.Equal("gapatopo", resultado);
        }

        [Fact]
        public void Desencriptar_Gapatopo_Devuelve_Gato()
        {
            Jeringozo jeringozo = new Jeringozo();

            string resultado = jeringozo.Desencriptar("gapatopo");

            Assert.Equal("gato", resultado);
        }

        [Theory]

        [InlineData("perro", "peperropo")]
        [InlineData("pato","papatopo")]
        [InlineData("conejo", "coponepejopo")]

        public void Encriptar_Varios_Nombres_Devolver_NombresJeringozos(string textoIngresado, string resultadoEsperado)
        {
            Jeringozo jeringozo = new Jeringozo();

            string resultado = jeringozo.Encriptar(textoIngresado );

            Assert.Equal(resultadoEsperado, resultado);


        }
        [Theory]

        [InlineData("gapatopo", "gato")]
        [InlineData("peperropo", "perro")]
        [InlineData("coponepejopo", "conejo")]

        public void Desencriptar_Varios_NombresJeringozos_Devolver_NombresNormales(string nombreEncriptado, string nombreNormal)
        {
            Jeringozo jeringozo = new Jeringozo();

            string resultado = jeringozo.Desencriptar(nombreEncriptado);

            Assert.Equal(nombreNormal, resultado);
        }

    }
}