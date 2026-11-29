using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer
{
    public class NodoVideo
    {
        public string Nombre { get; set; }
        public string Ruta { get; set; }
        public NodoVideo Siguiente { get; set; }
        public NodoVideo Anterior { get; set; }

        public NodoVideo(string nombre, string ruta)
        {
            Nombre = nombre;
            Ruta = ruta;
            Siguiente = null;
            Anterior = null;
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}
