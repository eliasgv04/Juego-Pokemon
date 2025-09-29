namespace IPOkemon_RHL_EGV.Clases
{
    public class PokemonInfo
    {
        public string Nombre { get; set; }
        public string Tipo { get; set; }
        public string Descripcion { get; set; }
        public string ImagenPath { get; set; } 
        public iPokemon InstanciaPokemon { get; set; } 

        public PokemonInfo(string nombre, string tipo, string descripcion, string imagenPath, iPokemon instancia)
        {
            Nombre = nombre;
            Tipo = tipo;
            Descripcion = descripcion;
            ImagenPath = imagenPath;
            InstanciaPokemon = instancia;
        }
    }
}
