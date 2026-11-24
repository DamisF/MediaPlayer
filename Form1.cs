using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MediaPlayer
{
    public partial class Form1 : Form
    {
        private ListaSimpleEnlazada Imagenes; // Instancia de la lista enlazada para almacenar imágenes

        public Form1()
        {
            InitializeComponent();
            Galeria(); // Inicializar la galería de imágenes
        }


        private void Galeria()
        {
            // Crear una instancia de la lista enlazada
            Imagenes = new ListaSimpleEnlazada();
            // Agregar imágenes a la lista enlazada
            Imagenes.AgregarImagen(Properties.Resources.Image1);
            Imagenes.AgregarImagen(Properties.Resources.Image2);
            Imagenes.AgregarImagen(Properties.Resources.Image3);

            // Mostrar la primera imagen en el PictureBox
            ActualizarPictureBox(Imagenes.ObtenerSiguienteImagen());

        }
        
        private void ActualizarPictureBox(Image imagen)
        {
            // Actualizar la imagen del PictureBox con la imagen proporcionada
            pbImagenes.Image = imagen;
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            // Obtener la siguiente imagen de la lista enlazada
            Image SiguienteImagen = Imagenes.ObtenerSiguienteImagen();
            if (SiguienteImagen != null)
            {
                // Actualizar el PictureBox con la siguiente imagen
                ActualizarPictureBox(SiguienteImagen);
            }
            else
            {
                // Si no hay más imágenes, mostrar un mensaje y preguntar si se desea reiniciar la galería
                DialogResult result = MessageBox.Show("No hay mas imagenes. ¿Desea reiniciar la galeria?", "Fin de la galeria", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    // Reiniciar la galería si el usuario elige Sí
                    Imagenes.Reiniciar(); // Reiniciar el puntero Actual al inicio de la lista
                    ActualizarPictureBox(Imagenes.ObtenerSiguienteImagen()); // Mostrar la primera imagen nuevamente
                }
            }

        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            Imagenes.Reiniciar(); // Reiniciar el puntero Actual al inicio de la lista
            ActualizarPictureBox(Imagenes.ObtenerSiguienteImagen()); // Mostrar la primera imagen nuevamente
        }
    }
}
