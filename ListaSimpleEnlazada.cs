using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer
{
    internal class ListaSimpleEnlazada
    {
        private Nodo Cabeza { get; set; }
        private Nodo Actual { get; set; }
        private Nodo Ultimo { get; set; }

        //Constructor de la clase ListaSimpleEnlazada
        public ListaSimpleEnlazada()
        {
            Cabeza = null;
            Actual = null;
            Ultimo = null;
        }

        //Metodo para agregar un nodo (Imagen) a la lista
        public void AgregarImagen(Image Imagen)
        {
            // Crear un nuevo nodo con la imagen proporcionada
            Nodo NuevoNodo = new Nodo(Imagen);
            // Verificar si la lista está vacía
            if (Cabeza == null)
            {
                // Si la lista está vacía, el nuevo nodo se convierte en la cabeza y el último nodo
                Cabeza = NuevoNodo;
                Ultimo = NuevoNodo;
                Actual = Cabeza;
                return;
            }

            // Agregar el nuevo nodo al final de la lista
            Ultimo.Siguiente = NuevoNodo;
            Ultimo = NuevoNodo;

        }
        //Metodo para obtener la siguiente imagen en la lista
        public Image ObtenerSiguienteImagen()
        {
            // Verificar si la lista está vacía
            if (Actual == null)
            {
                return null; // No hay imágenes en la lista
            }
            // Obtener la imagen del nodo actual y avanzar al siguiente nodo
            Image ImagenActual = Actual.Imagen;
            // Avanzar al siguiente nodo
            Actual = Actual.Siguiente;
            return ImagenActual;
        }

        public void Reiniciar()
        {
            Actual = Cabeza; // Reiniciar el puntero Actual al inicio de la lista
        }

    }
}
