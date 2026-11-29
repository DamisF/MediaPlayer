using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer
{
    internal class Nodo
    {

        //Atributos de la clase Nodo
        public Image Imagen { get; set; }
        public Nodo Siguiente { get; set; }
        public Nodo Anterior { get; set; }

        //Constructor de la clase Nodo
        public Nodo(Image NodoImagen)
        {
            Imagen = NodoImagen;
            Siguiente = null;
            Anterior = null;
        }

    }
}
