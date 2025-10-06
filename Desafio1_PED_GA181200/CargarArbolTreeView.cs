using Core.Clases;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.TreeView;
namespace Desafio1_PED_GA181200
{
    internal class CargarArbolTreeView
    {
        private readonly TreeView _treeView;

        public CargarArbolTreeView(TreeView treeView)
        {
            _treeView = treeView;
        }

        public void CargarDesdeArbol(ArbolSistemaArchivos arbol)
        {
            _treeView.Nodes.Clear();

            if (arbol.nodoRaiz == null)
                return;

            var nodoRaizVisual = CrearNodoVisual(arbol.nodoRaiz);
            _treeView.Nodes.Add(nodoRaizVisual);
            _treeView.ExpandAll();
        }

        private TreeNode CrearNodoVisual(Nodo nodo)
        {
            var treeNode = new TreeNode(nodo.Nombre)
            {
                Tag = nodo
            };

            if (nodo is NodoDirectorio dir)
            {
                foreach (var hijo in dir.ObtenerHijos())
                {
                    treeNode.Nodes.Add(CrearNodoVisual(hijo));
                }
            }
            return treeNode;
        }

        public Nodo ObtenerNodoSeleccionado()
        {
            return _treeView.SelectedNode?.Tag as Nodo;
        }

        public void RefrescarNodo(Nodo nodo)
        {
            var nodoVisual = BuscarNodoVisual(_treeView.Nodes, nodo);
            if (nodoVisual != null)
            {
                nodoVisual.Nodes.Clear();
                if (nodo is NodoDirectorio dir)
                {
                    foreach (var hijo in dir.ObtenerHijos())
                    {
                        nodoVisual.Nodes.Add(CrearNodoVisual(hijo));
                    }
                }
            }
        }

        private TreeNode BuscarNodoVisual(TreeNodeCollection nodes, Nodo nodo)
        {
            foreach (TreeNode n in nodes)
            {
                if (n.Tag == nodo)
                    return n;

                var encontrado = BuscarNodoVisual(n.Nodes, nodo);
                if (encontrado != null)
                    return encontrado;
            }
            return null;
        }


        public TreeNode BuscarNodo(Nodo nodo)
        {
            return BuscarNodoVisual(_treeView.Nodes, nodo);

        }
       public async Task RecorrerPreordenVisualAsync(TreeNode node)
        {
            if (node == null) return;

            _treeView.SelectedNode = node;
            node.EnsureVisible();
            _treeView.Focus();
            _treeView.Update();
            
            await Task.Delay(500);

            foreach (TreeNode hijo in node.Nodes)
            {
                await RecorrerPreordenVisualAsync(hijo);
            }
        }
    }
}
