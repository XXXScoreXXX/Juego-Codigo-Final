    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Windows.Forms;

    namespace yugioh2
    {
        public partial class Form3 : Form
        {
            private List<Carta> cartasDisponibles = new List<Carta>();
            private List<Carta> cartasSeleccionadas = new List<Carta>();

            public Form3()
            {
                InitializeComponent();
                CargarCartas();
                MostrarCartas();
            }

            private void CargarCartas()
            {
                cartasDisponibles.Add(new Carta("Time Wizard", 500, 400, "Un mago del tiempo.",
                    Image.FromFile(@"MisCartas\TimeWizard.jpg")));

                cartasDisponibles.Add(new Carta("Red-Eyes Black Dragon", 2400, 2000, "Un poderoso dragón.",
                    Image.FromFile(@"MisCartas\RedEyesBlackDragon.jpg")));

                cartasDisponibles.Add(new Carta("Dark Mystical Elf", 800, 2000, "Un elfo místico.",
                    Image.FromFile(@"MisCartas\Dark Magician.jpg")));


                cartasDisponibles.Add(new Carta("Blue-Eyes White Dragon", 3000, 2500, "El dragón legendario.",
                    Image.FromFile(@"MisCartas\BlueEyesWhiteDragon.jpg")));

                cartasDisponibles.Add(new Carta("Winged-Kuriboh", 300, 200, "Un monstruo pequeño pero útil.",
                    Image.FromFile(@"MisCartas\WingedKuriboh.jpg")));

                cartasDisponibles.Add(new Carta("Summoned Skull", 2500, 1200, "Un demonio invocado.",
                    Image.FromFile(@"MisCartas\Summoned-Skull.jpg")));

                cartasDisponibles.Add(new Carta("Pot Of Greed", 1000, 1000, "Piezas de Exodia.",
                    Image.FromFile(@"MisCartas\PotOfGreed.jpg")));

                cartasDisponibles.Add(new Carta("Celtic Guardian", 1400, 1200, "Un guerrero celta.",
                    Image.FromFile(@"MisCartas\CelticGuardian.jpg")));

                cartasDisponibles.Add(new Carta("Dark Mystical Elf", 800, 2000, "Un elfo místico.",
                    Image.FromFile(@"MisCartas\MysticalElf.jpg")));

                cartasDisponibles.Add(new Carta("Raigeki", 1300, 1400, "Un demonio feroz.",
                    Image.FromFile(@"MisCartas\Raigeki.jpg")));

                cartasDisponibles.Add(new Carta("Giant Soldier of Stone", 1300, 2000, "Una estatua viviente.",
                    Image.FromFile(@"MisCartas\GiantSoldierOfStone.jpg")));

                cartasDisponibles.Add(new Carta("Man-Eater Bug", 450, 600, "Un insecto peligroso.",
                    Image.FromFile(@"MisCartas\ManEaterBug.jpg")));
            }


            private void MostrarCartas()
            {
                PictureBox[] pictureBoxes = new PictureBox[]
                {
                    pbCarta1, pbCarta2, pbCarta3, pbCarta4, pbCarta5, pbCarta6,
                    pbCarta7, pbCarta8, pbCarta9, pbCarta10, pbCarta11, pbCarta12
                };

                for (int i = 0; i < cartasDisponibles.Count; i++)
                {
                    pictureBoxes[i].Image = cartasDisponibles[i].Imagen;
                    pictureBoxes[i].Tag = cartasDisponibles[i];
                    pictureBoxes[i].SizeMode = PictureBoxSizeMode.StretchImage;
                    pictureBoxes[i].Click += PictureBox_Click;
                }
            }

            private void PictureBox_Click(object? sender, EventArgs e)
            {
                if (sender is PictureBox pb && pb.Tag is Carta cartaSeleccionada)
                {
                    if (cartasSeleccionadas.Count >= 6)
                    {
                        MessageBox.Show("Ya seleccionaste 6 cartas.");
                        return;
                    }

                    if (!cartasSeleccionadas.Contains(cartaSeleccionada))
                    {
                        cartasSeleccionadas.Add(cartaSeleccionada);
                        ActualizarSeleccion();
                    }
                }
            }

            private void ActualizarSeleccion()
            {
                PictureBox[] pbSeleccion = new PictureBox[]
                {
                    pbSeleccion1, pbSeleccion2, pbSeleccion3,
                    pbSeleccion4, pbSeleccion5, pbSeleccion6
                };

                for (int i = 0; i < pbSeleccion.Length; i++)
                {
                    if (i < cartasSeleccionadas.Count)
                        pbSeleccion[i].Image = cartasSeleccionadas[i].Imagen;
                    else
                        pbSeleccion[i].Image = null;
                }
            }

            // Guardar mazo y empezar duelo
            private void btnEmpezarDuelo_Click(object sender, EventArgs e)
            {
                if (cartasSeleccionadas.Count != 6)
                {
                    MessageBox.Show("Debes seleccionar 6 cartas.");
                    return;
                }

                GameManager.MazoJugador = new List<Carta>(cartasSeleccionadas);
                // opcionalmente inicializar mazo enemigo:
                GameManager.MazoEnemigo = new List<Carta>(/* algún mazo o duplicado */);

                FormDuelo duelo = new FormDuelo(GameManager.MazoJugador);
                duelo.Show();
                this.Hide();
            }
        }
    }
