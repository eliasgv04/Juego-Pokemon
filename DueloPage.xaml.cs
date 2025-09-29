using ConfUsuario;
using ControlDeUsuarioPokemon;
using IPOkemon_RHL_EGV;
using ProyectoUWPenBlanco;
using Prueba;
using System;
using System.Threading.Tasks;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Media;
using WooperEGV;

namespace IPOkemon_RHL_EGV.Paginas
{
    public sealed partial class DueloPage : Page
    {
        private iPokemon miPokemon;
        private iPokemon enemigo;

        private bool miDefiende = false;
        private bool enemigoDefiende = false;

        private bool modoContraMaquina = true;
        private Random rnd = new Random();

        public DueloPage()
        {
            this.InitializeComponent();
            CargarPokemons();
        }

        private void CargarPokemons()
        {
            MiPokemonCombo.Items.Add("Dunsparce");
            MiPokemonCombo.Items.Add("Mimikyu");
            MiPokemonCombo.Items.Add("Corphish");
            MiPokemonCombo.Items.Add("Gengar");
            MiPokemonCombo.Items.Add("Oshawott");
            MiPokemonCombo.Items.Add("Azumarill");
            MiPokemonCombo.Items.Add("Psyduck");
            MiPokemonCombo.Items.Add("Porygon");
            MiPokemonCombo.Items.Add("Wooper");
            MiPokemonCombo.Items.Add("SphealRHL");

            EnemigoCombo.ItemsSource = MiPokemonCombo.Items;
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
                "SphealRHL" => new SphealRHL(),
                _ => null
            };
        }

        private void IniciarCombate_Click(object sender, RoutedEventArgs e)
        {
            string nombre1 = MiPokemonCombo.SelectedItem?.ToString();
            string nombre2 = EnemigoCombo.SelectedItem?.ToString();

            if (nombre1 == null || nombre2 == null || nombre1 == nombre2)
            {
                MostrarDialogo("Selecciona dos Pokémon diferentes para iniciar el combate.");
                return;
            }

            miPokemon = InstanciarPokemon(nombre1);
            enemigo = InstanciarPokemon(nombre2);

            miPokemon.verFondo(false);
            enemigo.verFondo(false);
            miPokemon.verFilaVida(false);
            enemigo.verFilaVida(false);
            miPokemon.verFilaEnergia(false);
            enemigo.verFilaEnergia(false);
            miPokemon.verNombre(false);
            enemigo.verNombre(false);

            VistaMiPokemon.Content = miPokemon;
            VistaEnemigo.Content = enemigo;

            ZonaCombate.Visibility = Visibility.Visible;
            BtnAbandonar.Visibility = Visibility.Visible;

            miPokemon.Vida = enemigo.Vida = 100;
            miPokemon.Energia = enemigo.Energia = 100;

            modoContraMaquina = ModoVsMaquinaSwitch.IsOn;
            PanelBotonesEnemigo.Visibility = modoContraMaquina ? Visibility.Collapsed : Visibility.Visible;

            ActualizarBarras();
        }

        private void ActualizarBarras()
        {
            BarraVida1.Value = miPokemon.Vida;
            BarraEnergia1.Value = miPokemon.Energia;
            BarraVida2.Value = enemigo.Vida;
            BarraEnergia2.Value = enemigo.Energia;

            if (miPokemon.Vida <= 0)
                FinalizarCombate(false);
            else if (enemigo.Vida <= 0)
                FinalizarCombate(true);
        }

        private void FinalizarCombate(bool ganaJugador)
        {
            if (ganaJugador)
            {
                enemigo.animacionDerrota();
                miPokemon.activarAniIdle(true);
                VistaEnemigo.Visibility = Visibility.Collapsed;
                MostrarMensajeVictoria("¡Has ganado el combate!");
            }
            else
            {
                miPokemon.animacionDerrota();
                enemigo.activarAniIdle(true);
                VistaMiPokemon.Visibility = Visibility.Collapsed;
                MostrarMensajeVictoria("¡Tu Pokémon ha sido derrotado!");
            }

            OcultarBotonesCombate();
        }

        private void MostrarMensajeVictoria(string mensaje)
        {
            TextoResultado.Text = mensaje;
            TextoResultado.Visibility = Visibility.Visible;
        }

        private void OcultarBotonesCombate()
        {
            PanelBotonesMiPokemon.Visibility = Visibility.Collapsed;
            PanelBotonesEnemigo.Visibility = Visibility.Collapsed;
        }

        private async void MostrarDialogo(string mensaje)
        {
            var dialogo = new ContentDialog
            {
                Title = "Aviso",
                Content = mensaje,
                CloseButtonText = "Aceptar"
            };
            await dialogo.ShowAsync();
        }

        
        private void MiAtaqueFlojo_Click(object sender, RoutedEventArgs e)
        {
            if (!enemigoDefiende) enemigo.Vida -= 10;
            miPokemon.Energia -= 5;

            miPokemon.animacionAtaqueFlojo();
            enemigo.animacionHerido();
            enemigoDefiende = false;

            ActualizarBarras();
            if (modoContraMaquina) EjecutarTurnoIA();
        }

        private void MiAtaqueFuerte_Click(object sender, RoutedEventArgs e)
        {
            if (!enemigoDefiende) enemigo.Vida -= 20;
            miPokemon.Energia -= 10;

            miPokemon.animacionAtaqueFuerte();
            enemigo.animacionHerido();
            enemigoDefiende = false;

            ActualizarBarras();
            if (modoContraMaquina) EjecutarTurnoIA();
        }

        private void MiDefensa_Click(object sender, RoutedEventArgs e)
        {
            miDefiende = true;
            miPokemon.animacionDefensa();
            if (modoContraMaquina) EjecutarTurnoIA();
        }

        private void MiDescansar_Click(object sender, RoutedEventArgs e)
        {
            miPokemon.Energia = Math.Min(100, miPokemon.Energia + 15);
            miPokemon.animacionDescasar();
            miDefiende = false;

            ActualizarBarras();
            if (modoContraMaquina) EjecutarTurnoIA();
        }

        
        private void EnemigoAtaqueFlojo_Click(object sender, RoutedEventArgs e)
        {
            if (!miDefiende) miPokemon.Vida -= 10;
            enemigo.Energia -= 5;

            enemigo.animacionAtaqueFlojo();
            miPokemon.animacionHerido();
            miDefiende = false;

            ActualizarBarras();
        }

        private void EnemigoAtaqueFuerte_Click(object sender, RoutedEventArgs e)
        {
            if (!miDefiende) miPokemon.Vida -= 20;
            enemigo.Energia -= 10;

            enemigo.animacionAtaqueFuerte();
            miPokemon.animacionHerido();
            miDefiende = false;

            ActualizarBarras();
        }

        private void EnemigoDefensa_Click(object sender, RoutedEventArgs e)
        {
            enemigoDefiende = true;
            enemigo.animacionDefensa();
        }

        private void EnemigoDescansar_Click(object sender, RoutedEventArgs e)
        {
            enemigo.Energia = Math.Min(100, enemigo.Energia + 15);
            enemigo.animacionDescasar();
            enemigoDefiende = false;

            ActualizarBarras();
        }

        private void BtnAbandonar_Click(object sender, RoutedEventArgs e)
        {
            VistaMiPokemon.Content = null;
            VistaEnemigo.Content = null;
            ZonaCombate.Visibility = Visibility.Collapsed;
            BtnAbandonar.Visibility = Visibility.Collapsed;
            TextoResultado.Visibility = Visibility.Collapsed;
            PanelBotonesMiPokemon.Visibility = Visibility.Visible;
            PanelBotonesEnemigo.Visibility = Visibility.Visible;
            VistaMiPokemon.Visibility = Visibility.Visible;
            VistaEnemigo.Visibility = Visibility.Visible;
            MiPokemonCombo.SelectedIndex = -1;
            EnemigoCombo.SelectedIndex = -1;
        }

        private async void EjecutarTurnoIA()
        {
            await Task.Delay(800);

            if (enemigo.Energia < 10)
            {
                EnemigoDescansar_Click(null, null);
                return;
            }

            int accion = rnd.Next(0, 4);

            switch (accion)
            {
                case 0:
                    EnemigoAtaqueFlojo_Click(null, null);
                    break;
                case 1:
                    if (enemigo.Energia >= 10)
                        EnemigoAtaqueFuerte_Click(null, null);
                    else
                        EnemigoDescansar_Click(null, null);
                    break;
                case 2:
                    EnemigoDefensa_Click(null, null);
                    break;
                case 3:
                    EnemigoDescansar_Click(null, null);
                    break;
            }
        }
    }
}
