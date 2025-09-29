using IPOkemon_RHL_EGV;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Media.Core;
using Windows.Media.Playback;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Animation;
using Windows.UI.Xaml.Navigation;


// La plantilla de elemento Control de usuario está documentada en https://go.microsoft.com/fwlink/?LinkId=234236

namespace ProyectoUWPenBlanco
{
    public sealed partial class PsyduckERP : UserControl, iPokemon
    {
        private MediaPlayer mpSonidos;
        public PsyduckERP()
        {
            this.InitializeComponent();
            mpSonidos = new MediaPlayer();
        }


        public double Vida { get; set; } = 100;  // Puedes poner el valor inicial de Vida
        public double Energia { get; set; } = 100;  // Puedes poner el valor inicial de Energía
        public string Nombre { get; set; } = "Psyduck";  // Nombre del Pokémon
        public string Categoría { get; set; } = "Pato";  // Categoría de Psyduck
        public string Tipo { get; set; } = "Agua";  // Tipo de Psyduck
        public double Altura { get; set; } = 0.8;  // Altura de Psyduck (en metros)
        public double Peso { get; set; } = 19.6;  // Peso de Psyduck (en kilogramos)
        public string Evolucion { get; set; } = "Golduck";  // Evolución de Psyduck
        public string Descripcion { get; set; } = "Psyduck es un Pokémon que sufre constantes dolores de cabeza y, cuando la presión es demasiado alta, libera una gran energía psíquica.";


        private void PlaySound(string fileName)
        {
            mpSonidos.Source = MediaSource.CreateFromUri(new Uri($"ms-appx:///AssetsPsyduckERP/{fileName}"));
            mpSonidos.Play();
        }

        public void activarAniIdle(bool activar)
        {
            if(activar == true)
            {
                estatica.Begin();
            }
            else
            {
                estatica.Stop();
            }
            
        }

        public void animacionAtaqueFlojo()
        {
           PlaySound("debil1.wav");
           AtaqueDebil.Begin();

        }

        public void animacionAtaqueFuerte()
        {
            PlaySound("cascada1.wav");
            AtaqueFuerte.Begin();
            
        }
        

        public void animacionCansado()
        {
            cansancio.Begin();
        }

        public void animacionDefensa()
        {
            PlaySound("barrera.wav");
            EstadoDefensa.Begin();

        }

        public void animacionDerrota()
        {
            
                muerto.Begin();
            

        }

        public void animacionDescasar()
        {
            recuperación.Begin();

        }

        public void animacionHerido()
        {
            herido.Begin();
        }

        public void animacionNoCansado()
        {
            cansancio.Stop();
        }

        public void animacionNoHerido()
        {
            herido.Stop();
        }

        public void verEscudo(bool ver)
        {
            if (ver == true)
            {
                Escudo.Visibility = Visibility.Visible;
            }
            else
            {
                Escudo.Visibility = Visibility.Collapsed;
            }   
        }

        public void verFilaEnergia(bool ver)
        {
            if (ver == true)
            {
                BarraEnergia.Visibility = Visibility.Visible;
            }
            else
            {
                BarraEnergia.Visibility = Visibility.Collapsed;
            }   
        }

        public void verFilaVida(bool ver)
        {
            if (ver == true)
            {
                BarraVida.Visibility = Visibility.Visible;
            }
            else
            {
                BarraVida.Visibility = Visibility.Collapsed;
            }
        }

        public void verFondo(bool ver)
        {
            if (ver == true)
            {
                imFondo.Visibility = Visibility.Visible;
            }
            else
            {
                imFondo.Visibility = Visibility.Collapsed;
            }   
        }

        public void verNombre(bool ver)
        {
            if (ver == true)
            {
                NombrePoke.Visibility = Visibility.Visible;
            }
            else
            {
                NombrePoke.Visibility = Visibility.Collapsed;
            }
        }

        public void verPocionEnergia(bool ver)
        {
            if (ver == true)
            {
                ImgEnergia.Visibility = Visibility.Visible;
            }
            else
            {
                ImgEnergia.Visibility = Visibility.Collapsed;
            }
        }

        public void verPocionVida(bool ver)
        {
            if (ver == true)
            {
                ImgCura.Visibility = Visibility.Visible;
            }
            else
            {
                ImgCura.Visibility = Visibility.Collapsed;
            }
        }

        
    }
}
