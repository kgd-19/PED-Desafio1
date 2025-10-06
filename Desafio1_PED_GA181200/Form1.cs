using Core.Clases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Desafio1_PED_GA181200
{
    public partial class Form1 : Form
    {

        private CargarArbolTreeView cargarArbol;
        private ArbolSistemaArchivos Arbol;
        public Form1()
        {
            InitializeComponent();
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            MostrarRuta(cargarArbol.ObtenerNodoSeleccionado().ObtenerRuta());
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            comboBox1.Items.Add("Carpeta");
            comboBox1.Items.Add("Archivo");

            //Seleccionamos por defecto las carpetas.
            comboBox1.SelectedIndex = 0;

            Arbol = new ArbolSistemaArchivos();
            var CarpetaA = new NodoDirectorio("Carpeta2");

            this.cargarArbol = new CargarArbolTreeView(treeView1);
            cargarArbol.CargarDesdeArbol(Arbol);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var nodoSeleccionado = cargarArbol.ObtenerNodoSeleccionado();

            if (validatorText(textBox1)) return;
            if (nodoSeleccionado == null)
            {

                MessageBox.Show("Debe seleccionar un directorio antes.");
            }

            switch (comboBox1.SelectedIndex)
            {
                case 0:
                    IngresarCarpeta(nodoSeleccionado);
                    break;
                case 1:
                    IngresarArchivo(nodoSeleccionado);
                    break;
            }


        }

        public bool validatorText(TextBox textBox)
        {
            if (string.IsNullOrEmpty(textBox.Text) || string.IsNullOrWhiteSpace(textBox.Text))
            {
                MessageBox.Show($"El campo no puede estar vacio.");
                return true;
            }
            return false;
        }

        //Metodo encargado de crear e ingresar una carpeta a nuestro directorio.
        private void IngresarCarpeta(Nodo nodoSeleccionado)
        {
            if (!(nodoSeleccionado is NodoDirectorio directorio))
            {
                MessageBox.Show("Solo se puede agregar archivos y/o directorios dentro de un directorio.");
                return;
            }


            string nombreCarpeta = textBox1.Text;
            if (string.IsNullOrWhiteSpace(nombreCarpeta)) return;

            try
            {
                var Carpeta = new NodoDirectorio(nombreCarpeta, directorio);
                Arbol.AgregarNodo(directorio, Carpeta);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Error al crear un directorio: {ex.Message}");
                return;
            }
            finally
            {
                textBox1.Clear();
            }


            cargarArbol.RefrescarNodo(nodoSeleccionado);
        }

        private void IngresarArchivo(Nodo nodoSeleccionado)
        {
            if (!(nodoSeleccionado is NodoDirectorio directorio))
            {
                MessageBox.Show("Solo se puede agregar archivos y/o directorios dentro de un directorio.");
                return;
            }

            string nombreArchivo = textBox1.Text;
            if (string.IsNullOrWhiteSpace(nombreArchivo)) return;

            try
            {
                var archivo = new NodoArchivo(nombreArchivo, directorio);
                Arbol.AgregarNodo(directorio, archivo);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Error al crear un archivo: {ex.Message}");
                return;
            }
            finally
            {
                textBox1.Clear();
            }


            cargarArbol.RefrescarNodo(nodoSeleccionado);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (validatorText(textBox2)) return;

            var encontrarNodo = Arbol.BuscarPorNombre(textBox2.Text);
            if (encontrarNodo == null)
            {
                MessageBox.Show("Archivo no encontrado.");
                return;
            }

            var NodoVisual = cargarArbol.BuscarNodo(encontrarNodo);

            if (NodoVisual != null)
            {
                MessageBox.Show("Archivo encontrado.");
                treeView1.SelectedNode = NodoVisual;
                NodoVisual.EnsureVisible();
                treeView1.Focus();
                MostrarRuta(encontrarNodo.ObtenerRuta());

            }
        }


        private void MostrarRuta(string ruta)
        {
            textBox3.Text = ruta;
        }

        private async void button3_Click(object sender, EventArgs e)
        {
           await cargarArbol.RecorrerPreordenVisualAsync(treeView1.Nodes[0]);
        }
    }
}
