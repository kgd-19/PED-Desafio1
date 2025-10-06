using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Core.Clases
{
    public class NodoArchivo : Nodo
    {
        private readonly Regex regexValidadorArchivo = new Regex(@"[a-zA-z0-9 ]+\.[a-zA-z0-9]+$");

        private TipoNodo tipoNodo = TipoNodo.Archivo;

        public NodoArchivo() { }

        public NodoArchivo(string nombre):base(nombre) 
        {
            if (!IsFileName(nombre))
            { 
               throw new ArgumentException($"el nombre:{nombre} no es valido.");

            }
            this.TipoNodo = tipoNodo;
        }

        public NodoArchivo(string nombre, Nodo nodoPadre) : base(nombre, nodoPadre)
        {
            if (!IsFileName(nombre))
            {
                throw new ArgumentException($"el nombre:{nombre} no es valido.");

            }
            this.TipoNodo = tipoNodo;
        }
        public bool IsFileName(string filename)
        {
            if (ValidadorGeneral(filename) && regexValidadorArchivo.IsMatch(filename)) 
            {
                return true;
            }

            return false;
        }
    }
}
