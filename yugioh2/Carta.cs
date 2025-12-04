public enum ModoCarta
{
    Ataque,
    Defensa
}

public class Carta
{
    public string Nombre { get; set; }
    public int Ataque { get; set; }
    public int Defensa { get; set; }
    public string Descripcion { get; set; }
    public Image Imagen { get; set; }

    public bool EnCampo { get; set; } = false;  // Si la carta está en el campo
    public ModoCarta Modo { get; set; } = ModoCarta.Ataque;

    public Carta(string nombre, int atk, int def, string desc, Image img)
    {
        Nombre = nombre;
        Ataque = atk;
        Defensa = def;
        Descripcion = desc;
        Imagen = img;
    }
}
