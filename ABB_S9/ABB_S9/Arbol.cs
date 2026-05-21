using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ABB_S9
{
    internal class Arbol
    {
        public Nodo insertar(Nodo actual, int num)
        {
            if (actual == null)
                return new Nodo(num);

            if (num < actual.numero)
                actual.izquierda = insertar(actual.izquierda, num);

            else if (num > actual.numero)
                actual.derecha = insertar(actual.derecha, num);

            else
                MessageBox.Show("Número repetido");

            return actual;
        }

        public void mostrar(Nodo actual, TreeView t, TreeNode rama)
        {
            if (actual == null) return;

            TreeNode raiz = new TreeNode(actual.numero.ToString());
            raiz.Tag = actual;

            if (rama == null)
                t.Nodes.Add(raiz);
            else
                rama.Nodes.Add(raiz);

            mostrar(actual.izquierda, t, raiz);
            mostrar(actual.derecha, t, raiz);
        }
        public void PreOrden(Nodo actual, TextBox t)
        {
            if (actual == null) return;

            t.Text += actual.numero.ToString() + " ";
            PreOrden(actual.izquierda, t);
            PreOrden(actual.derecha, t);
        }

        public void InOrden(Nodo actual, TextBox t)
        {
            if (actual == null) return;

            InOrden(actual.izquierda, t);
            t.Text += actual.numero.ToString() + " ";
            InOrden(actual.derecha, t);
        }

        public void PostOrden(Nodo actual, TextBox t)
        {
            if (actual == null) return;

            PostOrden(actual.izquierda, t);
            PostOrden(actual.derecha, t);
            t.Text += actual.numero.ToString() + " ";
        }
    }
}
