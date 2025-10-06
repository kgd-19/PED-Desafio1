using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Core.Clases
{
    public class NodoDirectorio : Nodo
    {
        private readonly Regex validador = new Regex(@"^[a-zA-Z0-9]+$");

        private List<Nodo> Hijos;

        private TipoNodo tipoNodo= TipoNodo.Directorio;

        public NodoDirectorio(string Name):base(Name)
        {
            if (!isDirectoryName(Name))
            {
                throw new ArgumentException($"Nombre de directorio no valido. nombre: {Name}");
            }

            this.Nombre = Name;
            this.TipoNodo = tipoNodo;
            this.Hijos = new List<Nodo>();
        }

        public NodoDirectorio(string Name, Nodo nodoPadre) : base(Name, nodoPadre)
        {
            if (!isDirectoryName(Name))
            {
                throw new ArgumentException($"Nombre de directorio no valido. nombre: {Name}");
            }
            this.TipoNodo = tipoNodo;
            this.Hijos = new List<Nodo>();
        }


        private bool isDirectoryName(string Name)
        {
            if (this.ValidadorGeneral(Name) && validador.IsMatch(Name))
            {
                return true;
            }

            return false;
        }

        public void AgregarHijo(Nodo nodo)
        {
            this.Hijos.Add(nodo);
        }

        public List<Nodo> ObtenerHijos()
        {
            return this.Hijos;
        }
    }
}
