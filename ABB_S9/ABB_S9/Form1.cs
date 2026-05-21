using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ABB_S9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Arbol a = new Arbol();
        Nodo raiz;
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (raiz == null)
            {
                raiz = a.insertar(null, int.Parse(textBoxNumero.Text));
                treeView1.Nodes.Clear();
                a.mostrar(raiz, treeView1, null);
            }
            else
            {
                a.insertar(raiz, int.Parse(textBoxNumero.Text));
                treeView1.Nodes.Clear();
                a.mostrar(raiz, treeView1, null);
                treeView1.ExpandAll();
                textBoxNumero.Clear();
            }
        }

        private void btnRecorrido_Click(object sender, EventArgs e)
        {
            textBoxPre.Clear();
            textBoxIn.Clear();
            textBoxPost.Clear();

            a.PreOrden(raiz, textBoxPre);
            a.InOrden(raiz, textBoxIn);
            a.PostOrden(raiz, textBoxPost);
        }
    }
}
