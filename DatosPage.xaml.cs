using ConfUsuario;
using ControlDeUsuarioPokemon;
using IPOkemon_RHL_EGV;
using ProyectoUWPenBlanco;
using Prueba;
using System.Collections.Generic;
using System.Linq;
using Windows.UI.Text;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;
using WooperEGV;

namespace IPOkemon_RHL_EGV.Paginas
{
    public sealed partial class DatosPage : Page
    {
        private List<(string nombre, iPokemon pokemon)> pokemons;

        public DatosPage()
        {
            this.InitializeComponent();

            pokemons = new List<(string, iPokemon)>
                {
                    ("Dunsparce", new DunsparcePCA()),
                    ("Mimikyu", new MimikyuCBM()),
                    ("Corphish", new Corphish_JFV()),
                    ("Gengar", new GengarRSR()),
                    ("Oshawott", new OshawottJSV()),
                    ("Azumarill", new AzumarillEFAR()),    
                    ("Psyduck", new PsyduckERP()),    
                    ("Porygon", new PorygonCNC()),
                    ("Wooper", new Wooper()),
                    ("Spheal", new SphealRHL())  
                };

            MostrarTodos();
        }

        private iPokemon InstanciarPokemon(string nombre)
        {
            return nombre switch
            {
                "Dunsparce" => new DunsparcePCA(),
                "Mimikyu" => new MimikyuCBM(),
                "Corphish" => new Corphish_JFV(),
                "Gengar" => new GengarRSR(),
                "Oshawott" => new OshawottJSV(),
                "Azumarill" => new AzumarillEFAR(),
                "Psyduck" => new PsyduckERP(),
                "Porygon" => new PorygonCNC(),
                "Wooper" => new Wooper(),
                "Spheal" => new SphealRHL(),  
                _ => null
            };
        }

        private void MostrarTodos()
        {
            ContenedorTarjetas.Children.Clear();

            foreach (var (nombre, pokemon) in pokemons)
            {
                ContenedorTarjetas.Children.Add(CrearTarjeta(nombre, pokemon));
            }
        }

        private UIElement CrearTarjeta(string nombre, iPokemon pokemon)
        {
            var border = new Border
            {
                Background = new SolidColorBrush(Windows.UI.Colors.White),
                BorderBrush = new SolidColorBrush(Windows.UI.Colors.Black),
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(10),
                Padding = new Thickness(10)
            };

            
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });  
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });  

            
            var stack = new StackPanel { Spacing = 4 };

            stack.Children.Add(new TextBlock
            {
                Text = nombre,
                FontWeight = FontWeights.Bold,
                FontSize = 33,
                FontFamily = new FontFamily("/Assets/PokemonSolidNormal-xyWR.ttf#Pokemon Solid"),
                Foreground = new SolidColorBrush(Windows.UI.Colors.Black)
            });

            stack.Children.Add(new TextBlock { Text = $"🧪 Tipo: {pokemon.Tipo}", FontSize = 18 });
            stack.Children.Add(new TextBlock { Text = $"📚 Categoría: {pokemon.Categoría}", FontSize = 18 });  
            stack.Children.Add(new TextBlock { Text = $"📏 Altura: {pokemon.Altura} m | ⚖ Peso: {pokemon.Peso} kg", FontSize = 18 });
            stack.Children.Add(new TextBlock { Text = $"🔁 Evolución: {pokemon.Evolucion}", FontSize = 18 });
            stack.Children.Add(new TextBlock
            {
                Text = $"📝 Descripción: {pokemon.Descripcion}",
                TextWrapping = TextWrapping.Wrap,
                FontSize = 18
            });

            
            Grid.SetColumn(stack, 0);

            
            var sprite = pokemon as UserControl;
            pokemon.verFondo(false);
            pokemon.verFilaVida(false);
            pokemon.verFilaEnergia(false);
            pokemon.verNombre(false);

            
            var viewbox = new Viewbox
            {
                Stretch = Stretch.Uniform, 
                MaxHeight = 300, 
                MaxWidth = 300, 
                HorizontalAlignment = HorizontalAlignment.Right, 
            };
            viewbox.Child = sprite; 

            
            Grid.SetColumn(viewbox, 1);

            
            grid.Children.Add(stack);   
            grid.Children.Add(viewbox); 

            
            border.Child = grid;

            return border;
        }

        private void BuscadorTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var texto = BuscadorTextBox.Text.ToLower();

            var filtrados = pokemons
                .Where(p => p.nombre.ToLower().Contains(texto))
                .ToList();

            ContenedorTarjetas.Children.Clear();
            foreach (var (nombre, pokemon) in filtrados)
            {
                ContenedorTarjetas.Children.Add(CrearTarjeta(nombre, InstanciarPokemon(nombre)));
            }
        }
    }
}
