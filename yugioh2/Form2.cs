using AxWMPLib;
using System;
using System.Windows.Forms;

namespace yugioh2
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            // Quitar los controles del reproductor
            axWindowsMediaPlayer1.uiMode = "none";

            // Hacer que el video ocupe todo el formulario
            //axWindowsMediaPlayer1.Dock = DockStyle.Fill;

            // Activar loop automático
            axWindowsMediaPlayer1.settings.setMode("loop", true);

            // Cargar el video
            string rutaVideo = @"C:\Users\ESTUDIANTES\Desktop\YuGiOh-ProjectoFinal\yugioh2\VideosYuGiOh\Fondo_menu.mp4";
            axWindowsMediaPlayer1.URL = rutaVideo;

            // Reproducir
            axWindowsMediaPlayer1.Ctlcontrols.play();
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.Ctlcontrols.stop();   // Detener el video
            axWindowsMediaPlayer1.URL = "";

            Form3 nuevoFormulario = new Form3();  // Crear instancia del otro formulario
            nuevoFormulario.Show();               // Mostrar el nuevo formulario
            this.Hide();                          // Ocultar el formulario actual (opcional)
        }
    }
}
