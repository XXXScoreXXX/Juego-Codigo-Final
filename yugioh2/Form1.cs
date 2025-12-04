using AxWMPLib;

namespace yugioh2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Suscribirse al evento de fin de reproducción
            axWindowsMediaPlayer1.PlayStateChange += AxWindowsMediaPlayer1_PlayStateChange;

            // Ruta del archivo de video
            string rutaVideo = @"C:\Users\ESTUDIANTES\Desktop\YuGiOh-ProjectoFinal\yugioh2\VideosYuGiOh\KONAMI.wmv";

            // Reproducir el video
            axWindowsMediaPlayer1.URL = rutaVideo;
            axWindowsMediaPlayer1.Ctlcontrols.play();
        }

        private void AxWindowsMediaPlayer1_PlayStateChange(object sender, _WMPOCXEvents_PlayStateChangeEvent e)
        {
            // Estado 8 significa que el video terminó
            if (e.newState == 8)
            {
                Form2 f2 = new Form2();
                f2.Show();

                this.Hide(); // o this.Close() si quieres cerrarlo
            }
        }

        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {

        }
    }
}
