using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Clases
{
  public class ArbolSistemaArchivos
    {
        public NodoDirectorio nodoRaiz { get; private set; }


        public ArbolSistemaArchivos()
        {
            var NodoRaiz = new NodoDirectorio("root");

            this.nodoRaiz = NodoRaiz;
        }

        public void AgregarNodo(NodoDirectorio nodoDirectorio, Nodo nuevoNodo)
        {

            nodoDirectorio.AgregarHijo(nuevoNodo);
        }


        public Nodo BuscarPorNombre(string nombre)
        {
            return BusquedaPorNombre(this.nodoRaiz, nombre);
        }

        public Nodo BusquedaPorNombre(NodoDirectorio carpeta, string nombre)
        {
            if (carpeta.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)) {
                return carpeta;
            }

            foreach (var hijo in carpeta.ObtenerHijos())
            {
                if (hijo.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)) return hijo;

                if(hijo is NodoDirectorio sub)
                {
                    var nodoEncontrado = BusquedaPorNombre(sub, nombre);
                    if(nodoEncontrado != null) return nodoEncontrado;
                }
            }

            return null;
        }
    }
}
