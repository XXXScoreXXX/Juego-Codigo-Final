using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace yugioh2
{
    public partial class FormDuelo : Form
    {
        private Carta cartaSeleccionadaJugador = null;
        private Carta cartaSeleccionadaEnemigo = null;

        public FormDuelo(List<Carta> mazoJugador)
        {
            InitializeComponent();

            GameManager.MazoJugador = mazoJugador;

            // ENEMIGO (puedes mejorarlo luego)
            GameManager.MazoEnemigo = new List<Carta>(mazoJugador);

            GameManager.InicializarPartida();

            CargarCampo();
            ActualizarHUD();
        }

        private void CargarCampo()
        {
            // Asignación de pictureboxes
            PictureBox[] pbJugador = { pbJ1, pbJ2, pbJ3, pbJ4, pbJ5 };
            PictureBox[] pbEnemigo = { pbE1, pbE2, pbE3, pbE4, pbE5 };

            // Campo jugador
            for (int i = 0; i < GameManager.CampoJugador.Count; i++)
            {
                pbJugador[i].Image = GameManager.CampoJugador[i].Imagen;
                pbJugador[i].Tag = GameManager.CampoJugador[i];
                pbJugador[i].Click += CartaJugador_Click;
                pbJugador[i].SizeMode = PictureBoxSizeMode.StretchImage;
            }

            // Campo enemigo
            for (int i = 0; i < GameManager.CampoEnemigo.Count; i++)
            {
                pbEnemigo[i].Image = GameManager.CampoEnemigo[i].Imagen;
                pbEnemigo[i].Tag = GameManager.CampoEnemigo[i];
                pbEnemigo[i].Click += CartaEnemigo_Click;
                pbEnemigo[i].SizeMode = PictureBoxSizeMode.StretchImage;
            }
        }

        private void CartaJugador_Click(object sender, EventArgs e)
        {
            if (!GameManager.TurnoJugador)
            {
                MessageBox.Show("No es tu turno.");
                return;
            }

            PictureBox pb = sender as PictureBox;
            cartaSeleccionadaJugador = pb.Tag as Carta;

            lblSeleccionJugador.Text =
                $"Seleccionada: {cartaSeleccionadaJugador.Nombre}\nATK {cartaSeleccionadaJugador.Ataque} / DEF {cartaSeleccionadaJugador.Defensa}";
        }

        private void CartaEnemigo_Click(object sender, EventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            cartaSeleccionadaEnemigo = pb.Tag as Carta;

            lblSeleccionEnemigo.Text =
                $"{cartaSeleccionadaEnemigo.Nombre}\nATK {cartaSeleccionadaEnemigo.Ataque} / DEF {cartaSeleccionadaEnemigo.Defensa}";
        }

        private void btnAtacar_Click(object sender, EventArgs e)
        {
            if (!GameManager.TurnoJugador)
            {
                MessageBox.Show("Es turno del enemigo.");
                return;
            }
            if (cartaSeleccionadaJugador == null || cartaSeleccionadaEnemigo == null)
            {
                MessageBox.Show("Debes seleccionar una carta propia y una del enemigo.");
                return;
            }

            int daño = 0;

            if (cartaSeleccionadaEnemigo.Modo == ModoCarta.Ataque)
            {
                daño = cartaSeleccionadaJugador.Ataque - cartaSeleccionadaEnemigo.Ataque;
            }
            else
            {
                daño = cartaSeleccionadaJugador.Ataque - cartaSeleccionadaEnemigo.Defensa;
            }

            if (daño > 0)
            {
                GameManager.VidaEnemigo -= daño;
                lblLog.Text = $"Daño directo al enemigo: {daño}";
            }
            else
            {
                GameManager.VidaJugador += daño; // daño es negativo
                lblLog.Text = $"Recibiste daño: {Math.Abs(daño)}";
            }

            ActualizarHUD();
            VerificarFin();
        }

        private void btnDefender_Click(object sender, EventArgs e)
        {
            if (cartaSeleccionadaJugador == null)
            {
                MessageBox.Show("Selecciona tu carta.");
                return;
            }

            cartaSeleccionadaJugador.Modo = ModoCarta.Defensa;
            lblLog.Text = $"{cartaSeleccionadaJugador.Nombre} ahora está en modo defensa.";
        }

        private void btnCambiarModo_Click(object sender, EventArgs e)
        {
            if (cartaSeleccionadaJugador == null)
                return;

            cartaSeleccionadaJugador.Modo =
                cartaSeleccionadaJugador.Modo == ModoCarta.Ataque ? ModoCarta.Defensa : ModoCarta.Ataque;

            lblLog.Text = $"{cartaSeleccionadaJugador.Nombre} cambió a {cartaSeleccionadaJugador.Modo}";
        }

        private void btnTerminarTurno_Click(object sender, EventArgs e)
        {
            GameManager.TurnoJugador = !GameManager.TurnoJugador;

            lblTurno.Text = GameManager.TurnoJugador ? "Turno del jugador" : "Turno del enemigo";

            lblLog.Text = GameManager.TurnoJugador
                ? "Tu turno comienza."
                : "El enemigo está pensando... (no hace nada todavía)";
        }

        private void ActualizarHUD()
        {
            lblVidaJugador.Text = $"Vida Jugador: {GameManager.VidaJugador}";
            lblVidaEnemigo.Text = $"Vida Enemigo: {GameManager.VidaEnemigo}";
        }

        private void VerificarFin()
        {
            if (GameManager.VidaJugador <= 0)
            {
                MessageBox.Show("¡Has perdido!");
                this.Close();
            }

            if (GameManager.VidaEnemigo <= 0)
            {
                MessageBox.Show("¡Has ganado!");
                this.Close();
            }
        }
    }
}


