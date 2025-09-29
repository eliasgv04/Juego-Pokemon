using System;
using System.Threading.Tasks;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media.Animation;
using ProyectoUWPenBlanco;
using IPOkemon_RHL_EGV;
using Windows.UI.Xaml.Media;

namespace ProyectoUWPenBlanco
{
    public sealed partial class SphealRHL : UserControl, iPokemon
    {
        private DispatcherTimer timerPocionVida;
        private DispatcherTimer timerPocionEnergia;

        public SphealRHL()
        {
            this.InitializeComponent();

            timerPocionVida = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            timerPocionVida.Tick += TimerPocionVida_Tick;

            timerPocionEnergia = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            timerPocionEnergia.Tick += TimerPocionEnergia_Tick;

            Vida = 60;
            Energia = 40;

            PocionVida.Tapped += PocionVida_Tapped;
            PocionEnergia.Tapped += PocionEnergia_Tapped;
        }

        private double vida;
        public double Vida
        {
            get => vida;
            set
            {
                vida = Math.Min(100, value);
                pbVida.Value = vida;
            }
        }

        private double energia;
        public double Energia
        {
            get => energia;
            set
            {
                energia = Math.Min(100, value);
                pbEnergia.Value = energia;
            }
        }

        public string Nombre { get; set; } = "Spheal";
        public string Categoría { get; set; } = "Bola";
        public string Tipo { get; set; } = "Agua/Hielo";
        public double Altura { get; set; } = 0.8;
        public double Peso { get; set; } = 39.5;
        public string Evolucion { get; set; } = "Sealeo → Walrein";
        public string Descripcion { get; set; } = "Spheal es un Pokémon redondo de tipo Agua/Hielo que se desliza por el hielo y lanza poderosas bolas de agua. Aunque parece torpe, es muy resistente. Evoluciona en Sealeo y luego en Walrein.";

        public void verFondo(bool ver) => Fondo.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        public void verFilaVida(bool ver) => pbVida.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        public void verFilaEnergia(bool ver) => pbEnergia.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        public void verPocionVida(bool ver) => PocionVida.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        public void verPocionEnergia(bool ver) => PocionEnergia.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        public void verNombre(bool ver) => txtNombre.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;
        public void verEscudo(bool ver) => Escudo.Visibility = ver ? Visibility.Visible : Visibility.Collapsed;

        public void UsarPocionVida()
        {
            if (!timerPocionVida.IsEnabled)
            {
                PocionVida.Visibility = Visibility.Visible;
                timerPocionVida.Start();
            }
        }

        private void TimerPocionVida_Tick(object sender, object e)
        {
            if (Vida >= 100)
            {
                timerPocionVida.Stop();
                Vida = 100;
            }
            else
            {
                Vida += 0.5;
            }
        }

        public void UsarPocionEnergia()
        {
            if (!timerPocionEnergia.IsEnabled)
            {
                PocionEnergia.Visibility = Visibility.Visible;
                timerPocionEnergia.Start();
            }
        }

        private void TimerPocionEnergia_Tick(object sender, object e)
        {
            if (Energia >= 100)
            {
                timerPocionEnergia.Stop();
                Energia = 100;
            }
            else
            {
                Energia += 0.5;
            }
        }

        private void PocionVida_Tapped(object sender, TappedRoutedEventArgs e) => UsarPocionVida();
        private void PocionEnergia_Tapped(object sender, TappedRoutedEventArgs e) => UsarPocionEnergia();

        public void activarAniIdle(bool activar)
        {
            if (activar && AnimIdle.GetCurrentState() != ClockState.Active)
                AnimIdle.Begin();
            else if (!activar && AnimIdle.GetCurrentState() == ClockState.Active)
                AnimIdle.Stop();
        }

        public void animacionAtaqueFlojo() => IniciarAtaqueDebil();
        public void animacionAtaqueFuerte() => IniciarAtaqueFuerte();
        public void animacionDefensa() => IniciarEscudo();
        public void animacionDescasar() => IniciarDescanso();
        public void animacionCansado() => IniciarEstadoCansado();
        public void animacionNoCansado() => PararEstadoCansado();
        public void animacionHerido() => IniciarEstadoHerido();
        public void animacionNoHerido() => PararEstadoHerido();
        public void animacionDerrota() => IniciarEstadoDerrotado();
        public void animacionDefensiva() => IniciarEscudo();

        private void PararTodasAnimaciones()
        {
            AnimIdle.Stop();
            AnimAtaqueDebil.Stop();
            AnimAtaqueFuerte.Stop();
            AnimEscudoMostrar.Stop();
            AnimEscudoOcultar.Stop();
            AnimDescanso.Stop();
            AnimHerido.Stop();
            AnimCansado.Stop();
            AnimDerrotado.Stop();

            BolaAgua.Visibility = Visibility.Collapsed;
            Escudo.Visibility = Visibility.Collapsed;

            PokemonTransform.TranslateX = 0;
            PokemonTransform.TranslateY = 0;
            PokemonTransform.ScaleX = 1;
            PokemonTransform.ScaleY = 1;

            var bolaT = (CompositeTransform)BolaAgua.RenderTransform;
            bolaT.TranslateX = 0;
            bolaT.ScaleX = 1;
            bolaT.ScaleY = 1;

            PokemonEntero.Opacity = 1;
        }

        private void IniciarAtaqueDebil()
        {
            PararTodasAnimaciones();
            AnimAtaqueDebil.Begin();
        }

        private void IniciarAtaqueFuerte()
        {
            PararTodasAnimaciones();
            BolaAgua.Visibility = Visibility.Visible;

            var t = PokemonTransform;
            t.TranslateX = 0;
            t.ScaleX = 1;
            t.ScaleY = 1;

            AnimAtaqueFuerte.Begin();
        }

        private void IniciarEstadoHerido()
        {
            PararTodasAnimaciones();
            AnimHerido.Begin();
        }

        private void PararEstadoHerido()
        {
            AnimHerido.Stop();
            PokemonTransform.TranslateX = 0;
            PokemonEntero.Opacity = 1;
        }

        private void IniciarEstadoCansado()
        {
            PararTodasAnimaciones();
            AnimCansado.Begin();
        }

        private void PararEstadoCansado()
        {
            AnimCansado.Stop();
            Canvas.SetTop(PokemonEntero, 64);
            PokemonEntero.Opacity = 1;
        }

        private async void IniciarEstadoDerrotado()
        {
            PararTodasAnimaciones();
            AnimDerrotado.Begin();
            await Task.Delay(1000);
            RestaurarEstadoNormal();
        }

        private void RestaurarEstadoNormal()
        {
            PokemonTransform.ScaleX = 1;
            PokemonTransform.ScaleY = 1;
            PokemonEntero.Opacity = 1;
        }

        private async void IniciarEscudo()
        {
            PararTodasAnimaciones();
            System.Diagnostics.Debug.WriteLine("ESCUDO ACTIVADO");

            AnimEscudoMostrar.Begin();
            await Task.Delay(1500);
            AnimEscudoOcultar.Begin();
        }

        private void IniciarDescanso()
        {
            PararTodasAnimaciones();
            AnimDescanso.Begin();
        }

        private void BtnAtaqueDebil_Click(object sender, RoutedEventArgs e) => IniciarAtaqueDebil();
        private void BtnAtaqueFuerte_Click(object sender, RoutedEventArgs e) => IniciarAtaqueFuerte();
        private void BtnEscudo_Click(object sender, RoutedEventArgs e) => IniciarEscudo();
        private void BtnDescanso_Click(object sender, RoutedEventArgs e) => IniciarDescanso();
        private void BtnEstadoHerido_Click(object sender, RoutedEventArgs e) => IniciarEstadoHerido();
        private void BtnEstadoCansado_Click(object sender, RoutedEventArgs e) => IniciarEstadoCansado();
        private void BtnEstadoEscudo_Click(object sender, RoutedEventArgs e) => IniciarEscudo();
        private void BtnEstadoDerrotado_Click(object sender, RoutedEventArgs e) => IniciarEstadoDerrotado();
    }
}
