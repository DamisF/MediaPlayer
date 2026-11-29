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
        private Rectangle rect = new Rectangle(1500, 300, 36, 50); // Rectángulo para el área del botón "Siguiente"
        private Image NextIcon; // Imagen del ícono del botón "Siguiente"

        public Form1()
        {
            InitializeComponent();
            Galeria(); // Inicializar la galería de imágenes
            NextIcon = Properties.Resources.NextIcon; // Cargar la imagen del ícono del botón "Siguiente"
            pbImagenes.Invalidate(); // Forzar la actualización del PictureBox para dibujar el ícono del botón "Siguiente"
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
            ActualizarPictureBox(Imagenes.ObtenerImagenActual());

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
                    ActualizarPictureBox(Imagenes.ObtenerImagenActual()); // Mostrar la primera imagen nuevamente
                }
            }

        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            Imagenes.Reiniciar(); // Reiniciar el puntero Actual al inicio de la lista
            ActualizarPictureBox(Imagenes.ObtenerImagenActual()); // Mostrar la primera imagen nuevamente
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {

            Image ImagenAnterior = Imagenes.ObtenerImagenAnterior();
            if (ImagenAnterior != null)
            {
                // Actualizar el PictureBox con la imagen anterior
                ActualizarPictureBox(ImagenAnterior);
            }
            else
            {
                // Si no hay más imágenes anteriores, mostrar un mensaje
                MessageBox.Show("No hay imagenes anteriores.", "Fin de la galeria", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void btnVideos_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2(); // Crear una instancia del formulario Form2
            form2.FormClosed += (s, args) => this.Close(); // Cerrar el formulario actual (Form1) cuando Form2 se cierre
            form2.Show(); // Mostrar el formulario Form2
            this.Hide(); // Ocultar el formulario actual (Form1)
        }

        private void btnImagenes_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ya estás en la galería de imágenes.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
