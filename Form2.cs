using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace MediaPlayer
{
    public partial class Form2 : Form
    {
        private ListaVideos lista = new ListaVideos();
        public Form2()
        {
            InitializeComponent();
            ActualizarPantalla();
        }

        private void ActualizarPantalla()
        {
            if (lista.EstaVacia())
            {
                lblVideoActual.Text = "No hay videos agregados";
                lblCantidad.Text = "Cantidad de videos: 0";
                wmpVideo.URL = "";
                return;
            }

            lblVideoActual.Text = "Video actual: " + lista.Actual.Nombre;
            lblCantidad.Text = "Cantidad de videos: " + lista.Cantidad;
            wmpVideo.URL = lista.Actual.Ruta;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            OpenFileDialog abrir = new OpenFileDialog();
            abrir.Title = "Seleccionar video";
            abrir.Filter = "Archivos de video|*.mp4;*.avi;*.wmv;*.mpeg;*.mpg;*.mov|Todos los archivos|*.*";

            if (abrir.ShowDialog() == DialogResult.OK)
            {
                string nombre = Path.GetFileNameWithoutExtension(abrir.FileName);
                lista.Agregar(nombre, abrir.FileName);
                ActualizarPantalla();
            }
        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            if (!lista.EstaVacia())
            {
                lista.Siguiente();
                ActualizarPantalla();
            }
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (!lista.EstaVacia())
            {
                lista.Anterior();
                ActualizarPantalla();
            }
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            lista.Reiniciar();
            ActualizarPantalla();
        }

        private void btnVideos_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ya estás en la galeria de videos.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnImagenes_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1(); // Crear una instancia del formulario Form1
            form1.FormClosed += (s, args) => this.Close(); // Cerrar el formulario actual (Form2) cuando Form1 se cierre
            form1.Show(); // Mostrar el formulario Form1
            this.Hide(); // Ocultar el formulario actual (Form2)
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (lista.EstaVacia())
            {
                MessageBox.Show("No hay videos para eliminar.");
                return;
            }

            lista.EliminarActual();
            wmpVideo.Ctlcontrols.stop();
            ActualizarPantalla();
        }
    }
}
