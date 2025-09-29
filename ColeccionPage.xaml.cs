using System;
using System.Collections.Generic;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;
using ProyectoUWPenBlanco;
using IPOkemon_RHL_EGV.Paginas;
using WooperEGV;
using Microsoft.Toolkit.Uwp.Notifications;
using Windows.UI.Notifications;

namespace IPOkemon_RHL_EGV
{
    public sealed partial class ColeccionPage : Page
    {
        private List<(string nombre, iPokemon pokemon)> pokemons;

        public ColeccionPage()
        {
            this.InitializeComponent();

            pokemons = new List<(string nombre, iPokemon pokemon)>
            {
                ("Wooper", new Wooper()),
                ("Spheal", new SphealRHL())
            };

            MostrarPokemons(pokemons);
            ActualizarLiveTile();
        }

        private void MostrarPokemons(List<(string nombre, iPokemon pokemon)> lista)
        {
            ColeccionGrid.Items.Clear();

            foreach (var (nombre, pokemon) in lista)
            {
                pokemon.verFondo(false);
                pokemon.verFilaVida(false);
                pokemon.verFilaEnergia(false);
                pokemon.verNombre(false);

                var userControl = pokemon as UserControl;
                userControl.IsHitTestVisible = false;

                var scaleTransform = new ScaleTransform { ScaleX = 1, ScaleY = 1 };
                var border = new Border
                {
                    Background = new SolidColorBrush(Windows.UI.Colors.White),
                    BorderBrush = new SolidColorBrush(Windows.UI.Colors.Black),
                    BorderThickness = new Thickness(4),
                    CornerRadius = new CornerRadius(20),
                    Padding = new Thickness(20),
                    Width = 420,
                    Height = 520,
                    Tag = pokemon,
                    RenderTransformOrigin = new Windows.Foundation.Point(0.5, 0.5),
                    RenderTransform = scaleTransform
                };

                border.PointerEntered += (s, e) =>
                {
                    scaleTransform.ScaleX = 1.08;
                    scaleTransform.ScaleY = 1.08;
                };
                border.PointerExited += (s, e) =>
                {
                    scaleTransform.ScaleX = 1;
                    scaleTransform.ScaleY = 1;
                };

                var stack = new StackPanel
                {
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = HorizontalAlignment.Center
                };

                var viewbox = new Viewbox
                {
                    MaxHeight = 340,
                    Child = userControl
                };

                var nombreText = new TextBlock
                {
                    Text = pokemon.Nombre,
                    FontSize = 28,
                    FontWeight = Windows.UI.Text.FontWeights.Bold,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 20, 0, 6)
                };

                var tipoText = new TextBlock
                {
                    Text = pokemon.Tipo,
                    FontSize = 22,
                    Foreground = new SolidColorBrush(Windows.UI.Colors.DimGray),
                    HorizontalAlignment = HorizontalAlignment.Center
                };

                stack.Children.Add(viewbox);
                stack.Children.Add(nombreText);
                stack.Children.Add(tipoText);
                border.Child = stack;

                border.Tapped += Border_Tapped;

                ColeccionGrid.Items.Add(border);
            }
        }


        private void Border_Tapped(object sender, Windows.UI.Xaml.Input.TappedRoutedEventArgs e)
        {
            if (sender is Border border && border.Tag is iPokemon poke)
            {
                string mensaje =
                    $"🧪 Tipo: {poke.Tipo}\n" +
                    $"📚 Categoría: {poke.Categoría}\n" +
                    $"📏 Altura: {poke.Altura} m\n" +
                    $"⚖ Peso: {poke.Peso} kg\n" +
                    $"🔁 Evolución: {poke.Evolucion}\n\n" +
                    $"📝 Descripción:\n{poke.Descripcion}";

                ContentDialog dialog = new ContentDialog
                {
                    Title = poke.Nombre,
                    Content = mensaje,
                    CloseButtonText = "Cerrar"
                };

                _ = dialog.ShowAsync();

                new ToastContentBuilder()
                    .AddText($"{poke.Nombre} seleccionado")
                    .AddText("Consulta sus datos en la Pokédex")
                    .Show();
            }
        }

        private void ActualizarLiveTile()
        {
            TileContent content = new TileContent()
            {
                Visual = new TileVisual()
                {
                    TileMedium = new TileBinding()
                    {
                        Content = new TileBindingContentAdaptive()
                        {
                            Children =
                            {
                                new AdaptiveText() { Text = "IPOkemon", HintStyle = AdaptiveTextStyle.Subtitle },
                                new AdaptiveText() { Text = "Consulta tu Pokédex", HintStyle = AdaptiveTextStyle.CaptionSubtle }
                            }
                        }
                    },
                    TileWide = new TileBinding()
                    {
                        Branding = TileBranding.NameAndLogo,
                        DisplayName = "Versión 1.0",
                        Content = new TileBindingContentAdaptive()
                        {
                            Children =
                            {
                                new AdaptiveText() { Text = "IPOkemon" },
                                new AdaptiveText() { Text = "Explora tus Pokémon favoritos" },
                                new AdaptiveText() { Text = "Desarrollado con UWP" }
                            }
                        }
                    },
                    TileLarge = new TileBinding()
                    {
                        Content = new TileBindingContentAdaptive()
                        {
                            Children =
                            {
                                new AdaptiveText() { Text = "IPOkemon" },
                                new AdaptiveText() { Text = "Proyecto de IPO2" },
                                new AdaptiveText() { Text = "Gestión visual de Pokémon con funcionalidades Windows" }
                            }
                        }
                    }
                }
            };

            var noti = new TileNotification(content.GetXml());
            noti.ExpirationTime = DateTimeOffset.UtcNow.AddMinutes(1);
            TileUpdateManager.CreateTileUpdaterForApplication().Update(noti);
        }
    }
}
