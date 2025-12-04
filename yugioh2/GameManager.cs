public static class GameManager
{
    public static List<Carta> MazoJugador = new();
    public static List<Carta> MazoEnemigo = new();

    public static int VidaJugador { get; set; } = 8000;
    public static int VidaEnemigo { get; set; } = 8000;

    public static bool TurnoJugador { get; set; } = true;

    public static List<Carta> CampoJugador = new List<Carta>();
    public static List<Carta> CampoEnemigo = new List<Carta>();

    public static void InicializarPartida()
    {
        VidaJugador = 8000;
        VidaEnemigo = 8000;
        TurnoJugador = true;

        CampoJugador.Clear();
        CampoEnemigo.Clear();

        // Colocar primeras 5 cartas en el campo automáticamente
        for (int i = 0; i < 5 && i < MazoJugador.Count; i++)
        {
            MazoJugador[i].EnCampo = true;
            MazoJugador[i].Modo = ModoCarta.Ataque;
            CampoJugador.Add(MazoJugador[i]);
        }

        for (int i = 0; i < 5 && i < MazoEnemigo.Count; i++)
        {
            MazoEnemigo[i].EnCampo = true;
            MazoEnemigo[i].Modo = ModoCarta.Ataque;
            CampoEnemigo.Add(MazoEnemigo[i]);
        }
    }
}