namespace yugioh2
{
    partial class FormDuelo
    {
        private System.ComponentModel.IContainer components = null;

        // === CONTROLES DEL FORMULARIO ===
        private PictureBox pbJ1;
        private PictureBox pbJ2;
        private PictureBox pbJ3;
        private PictureBox pbJ4;
        private PictureBox pbJ5;

        private PictureBox pbE1;
        private PictureBox pbE2;
        private PictureBox pbE3;
        private PictureBox pbE4;
        private PictureBox pbE5;

        private Button btnAtacar;
        private Button btnDefender;
        private Button btnTerminarTurno;
        private Button btnCambiarModo;

        private Label lblVidaJugador;
        private Label lblVidaEnemigo;
        private Label lblTurno;
        private Label lblSeleccionJugador;
        private Label lblSeleccionEnemigo;
        private Label lblLog;

        /// <summary>
        /// Limpieza de recursos
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }
            /// <summary>
        /// Inicialización del formulario
        /// </summary>
        private void InitializeComponent()
        {
            this.pbJ1 = new PictureBox();
            this.pbJ2 = new PictureBox();
            this.pbJ3 = new PictureBox();
            this.pbJ4 = new PictureBox();
            this.pbJ5 = new PictureBox();

            this.pbE1 = new PictureBox();
            this.pbE2 = new PictureBox();
            this.pbE3 = new PictureBox();
            this.pbE4 = new PictureBox();
            this.pbE5 = new PictureBox();

            this.btnAtacar = new Button();
            this.btnDefender = new Button();
            this.btnTerminarTurno = new Button();
            this.btnCambiarModo = new Button();

            this.lblVidaJugador = new Label();
            this.lblVidaEnemigo = new Label();
            this.lblTurno = new Label();
            this.lblSeleccionJugador = new Label();
            this.lblSeleccionEnemigo = new Label();
            this.lblLog = new Label();

            this.SuspendLayout();

            // ================================
            //       CARTAS DEL ENEMIGO
            // ================================
            PictureBox[] pe = { pbE1, pbE2, pbE3, pbE4, pbE5 };
            for (int i = 0; i < pe.Length; i++)
            {
                pe[i].Location = new Point(30 + (i * 150), 20);
                pe[i].Size = new Size(120, 170);
                pe[i].BorderStyle = BorderStyle.FixedSingle;
                pe[i].SizeMode = PictureBoxSizeMode.StretchImage;
                this.Controls.Add(pe[i]);
            }

            // ================================
            //       CARTAS DEL JUGADOR
            // ================================
            PictureBox[] pj = { pbJ1, pbJ2, pbJ3, pbJ4, pbJ5 };
            for (int i = 0; i < pj.Length; i++)
            {
                pj[i].Location = new Point(30 + (i * 150), 260);
                pj[i].Size = new Size(120, 170);
                pj[i].BorderStyle = BorderStyle.FixedSingle;
                pj[i].SizeMode = PictureBoxSizeMode.StretchImage;
                this.Controls.Add(pj[i]);
            }

            // ================================
            //         LABELS DE ESTADO
            // ================================
            lblVidaJugador.Location = new Point(20, 450);
            lblVidaJugador.Size = new Size(200, 30);
            lblVidaJugador.Font = new Font("Arial", 12, FontStyle.Bold);
            lblVidaJugador.Text = "Vida Jugador: 8000";

            lblVidaEnemigo.Location = new Point(20, 0);
            lblVidaEnemigo.Size = new Size(200, 30);
            lblVidaEnemigo.Font = new Font("Arial", 12, FontStyle.Bold);
            lblVidaEnemigo.Text = "Vida Enemigo: 8000";

            lblTurno.Location = new Point(500, 0);
            lblTurno.Size = new Size(200, 30);
            lblTurno.Font = new Font("Arial", 12, FontStyle.Bold);
            lblTurno.Text = "Turno del jugador";

            lblSeleccionJugador.Location = new Point(20, 560);
            lblSeleccionJugador.Size = new Size(300, 80);
            lblSeleccionJugador.Text = "Carta seleccionada jugador:";

            lblSeleccionEnemigo.Location = new Point(500, 560);
            lblSeleccionEnemigo.Size = new Size(300, 80);
            lblSeleccionEnemigo.Text = "Carta seleccionada enemigo:";

            lblLog.Location = new Point(20, 650);
            lblLog.Size = new Size(700, 40);
            lblLog.Font = new Font("Arial", 10, FontStyle.Bold);
            lblLog.Text = "Log del duelo...";

            this.Controls.Add(lblVidaJugador);
            this.Controls.Add(lblVidaEnemigo);
            this.Controls.Add(lblTurno);
            this.Controls.Add(lblSeleccionJugador);
            this.Controls.Add(lblSeleccionEnemigo);
            this.Controls.Add(lblLog);

            // ================================
            //             BOTONES
            // ================================
            btnAtacar.Text = "Atacar";
            btnAtacar.Location = new Point(750, 260);
            btnAtacar.Size = new Size(120, 40);
            btnAtacar.Click += btnAtacar_Click;

            btnDefender.Text = "Defender";
            btnDefender.Location = new Point(750, 310);
            btnDefender.Size = new Size(120, 40);
            btnDefender.Click += btnDefender_Click;

            btnCambiarModo.Text = "Cambiar Modo";
            btnCambiarModo.Location = new Point(750, 360);
            btnCambiarModo.Size = new Size(120, 40);
            btnCambiarModo.Click += btnCambiarModo_Click;

            btnTerminarTurno.Text = "Terminar Turno";
            btnTerminarTurno.Location = new Point(750, 410);
            btnTerminarTurno.Size = new Size(120, 40);
            btnTerminarTurno.Click += btnTerminarTurno_Click;

            this.Controls.Add(btnAtacar);
            this.Controls.Add(btnDefender);
            this.Controls.Add(btnCambiarModo);
            this.Controls.Add(btnTerminarTurno);

            // ================================
            //          CONFIG FORM
            // ================================
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(900, 720);
            this.Name = "FormDuelo";
            this.Text = "Duelo Yu-Gi-Oh!";

            this.ResumeLayout(false);
        }
    }
}