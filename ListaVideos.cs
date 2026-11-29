using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaPlayer
{
    public class ListaVideos
    {
        private NodoVideo primero;
        private NodoVideo actual;
        private int cantidad;

        public NodoVideo Actual
        {
            get { return actual; }
        }

        public int Cantidad
        {
            get { return cantidad; }
        }

        public bool EstaVacia()
        {
            return primero == null;
        }

        public void Agregar(string nombre, string ruta)
        {
            NodoVideo nuevo = new NodoVideo(nombre, ruta);

            if (primero == null)
            {
                primero = nuevo;
                actual = nuevo;
                nuevo.Siguiente = nuevo;
                nuevo.Anterior = nuevo;
            }
            else
            {
                NodoVideo ultimo = primero.Anterior;

                nuevo.Siguiente = primero;
                nuevo.Anterior = ultimo;
                ultimo.Siguiente = nuevo;
                primero.Anterior = nuevo;
            }

            cantidad++;
        }

        public NodoVideo Siguiente()
        {
            if (actual != null)
                actual = actual.Siguiente;

            return actual;
        }

        public NodoVideo Anterior()
        {
            if (actual != null)
                actual = actual.Anterior;

            return actual;
        }

        public void Reiniciar()
        {
            actual = primero;
        }

        public void EliminarActual()
        {
            if (actual == null)
                return;

            if (cantidad == 1)
            {
                primero = null;
                actual = null;
            }
            else
            {
                NodoVideo anterior = actual.Anterior;
                NodoVideo siguiente = actual.Siguiente;

                anterior.Siguiente = siguiente;
                siguiente.Anterior = anterior;

                if (actual == primero)
                    primero = siguiente;

                actual = siguiente;
            }

            cantidad--;
        }
    }
}
