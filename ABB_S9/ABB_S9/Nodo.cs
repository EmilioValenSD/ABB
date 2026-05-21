using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ABB_S9
{
    internal class Nodo
    {
        public Nodo izquierda { get; set; }
        public Nodo derecha { get; set; }
        public int numero { get; set; }

        public Nodo(int numero)
        {
            this.numero = numero;
            izquierda = null;
            derecha = null;
        }
    }
}
