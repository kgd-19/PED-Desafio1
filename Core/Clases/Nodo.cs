using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Core.Clases
{
    public class Nodo
    {
        public string Nombre {  get; protected set; }

       private readonly Regex regexValidador = new Regex(@"[/\\*><@|]");

       public TipoNodo TipoNodo { get; protected set;}
       
       public Nodo NodoPadre {  get; protected set;}

      protected Nodo() { }
        
      protected Nodo(string name)
        {

            this.Nombre = name;
            this.NodoPadre = null;
        }


        protected Nodo(string name, Nodo nodoPadre)
        {
            if (IsNotFileNode(nodoPadre))
            {
                throw new ArgumentException("Un archivo no puede contener mas archivos.", nameof(nodoPadre));
            }
            this.Nombre = name;
            this.NodoPadre= nodoPadre;
        }
        //Clase que validara que el archivo cumpla las normas generales de creacion.
        public bool ValidadorGeneral(string nombre)
        {
           //Si el nombre coincide con nuestro Pattern se devolvera falso debido a que se indica que no cumple con el requisito.
         if(regexValidador.IsMatch(nombre)) return false;

         return true;
        }

        //Este metodo estara encargado de validar que nunca se pueda asignar un NodoArchivo como padre de algun Nodo.
        private bool IsNotFileNode(Nodo nodo)
        {
            if (nodo.TipoNodo == TipoNodo.Archivo) return true;

            return false;
        }

        public string ObtenerRuta()
        {
            return NodoPadre == null ? Nombre.ToLower() :  ($"{NodoPadre.ObtenerRuta()}\\{Nombre}").ToLower();
        }
    }
}
