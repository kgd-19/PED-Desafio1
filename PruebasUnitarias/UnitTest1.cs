using System.Security.Cryptography.X509Certificates;
using Core.Clases;
using Xunit.Sdk;

namespace PruebasUnitarias
{
    public class UnitTest1
    {
        [Theory]
        [InlineData("Archivo.txt", true)]
        [InlineData("ArchiH|vo2.txt", false)]
        [InlineData("Archivo\\hola.txt", false)]
        [InlineData("Archivo1>archivo2", false)]
        public void EsValido_ValidadorGeneral(string nombre, bool esperado)
        {
            var validador = new NodoArchivo();

            bool Resultado = validador.ValidadorGeneral(nombre);

            Assert.Equal(esperado, Resultado);
        }
        [Theory]
        [InlineData("Archivo.txt",true)]
        [InlineData("ArchiH|vo2.txt",false)]
        [InlineData("Archivo\\hola.txt",false)]
        public void EsUnNombreArchivo_Valido(string nombre, bool esperado)
        {
            var Nodo = new NodoArchivo();

            var resultado = Nodo.IsFileName(nombre);
            Assert.Equal(esperado, resultado);
        }

        [Theory]
        [InlineData("Archivo.txt")]
        [InlineData("ArchiH|vo2.txt")]
        [InlineData("Archivo\\hola.txt")]
        public void EsUnArchivo_Valido(string nombre)
        {
            Nodo nodo = new NodoArchivo(nombre);

            Assert.NotNull(nodo);
            Assert.Equal(nombre, nodo.Nombre);
        }

        [Theory]
        [InlineData("Carpeta1")]
        public void CrearNodo(string nombre)
        {
            NodoDirectorio nodo = new NodoDirectorio(nombre);
            Assert.Equal(nombre, nodo.Nombre);
        }

        [Fact]
        public void AsignarNodoPadre()
        {
            var nodoPadre = new NodoDirectorio("root");
            var nodo = new NodoDirectorio("Nombre1", nodoPadre);

            Assert.Null(nodo.NodoPadre);
        }

        [Fact]
        public void EnviarunaExcepcionNodoArchivoPadre()
        {
            
            Assert.ThrowsAny<ArgumentException>(() =>
            {
                var nodoArchivo = new NodoArchivo("archivo.jpg");
                var nodoHijo = new NodoDirectorio("Carpeta", nodoArchivo);
            });
        }

    }
}