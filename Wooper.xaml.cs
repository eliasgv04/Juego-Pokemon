using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Animation;
using Windows.UI.Xaml.Media.Imaging;
using Windows.UI.Xaml.Navigation;
using WooperEGV;
using IPOkemon_RHL_EGV;


// La plantilla de elemento Control de usuario está documentada en https://go.microsoft.com/fwlink/?LinkId=234236

namespace WooperEGV
{
    public sealed partial class Wooper : UserControl, iPokemon
    {
        public Wooper()
        {
            this.InitializeComponent();
        }

        // Propiedades básicas
        public double Vida { get; set; } = 50;
        public double Energia { get; set; } = 70;
        public string Nombre { get; set; } = "Wooper";
        public string Categoría { get; set; } = "Pez";
        public string Tipo { get; set; } = "Agua/Tierra";
        public double Altura { get; set; } = 0.4;
        public double Peso { get; set; } = 8.5;
        public string Evolucion { get; set; } = "Quagsire";
        public string Descripcion { get; set; } = "Wooper vive tanto en agua como en tierra. Siempre mantiene su cuerpo mojado.";

        // Métodos de visibilidad
        public void verFondo(bool ver) { }
        public void verFilaVida(bool ver) { } // No implementado visualmente
        public void verFilaEnergia(bool ver) { }
        public void verPocionVida(bool ver) { }
        public void verPocionEnergia(bool ver) { }
        public void verEscudo(bool ver) { }

        public void verNombre(bool mostrar)
        {
            nombreTextBlock.Visibility = mostrar ? Visibility.Visible : Visibility.Collapsed;
        }
        public void animacionNoCansado()
        {
            var sb = new Storyboard();

            // Animación para restaurar la opacidad a 1 (cuando no está cansado)
            var anim = new DoubleAnimation()
            {
                From = 0.3,
                To = 1.0,
                Duration = TimeSpan.FromMilliseconds(200),
                EasingFunction = new ExponentialEase { EasingMode = EasingMode.EaseInOut }
            };
            Storyboard.SetTarget(anim, CuerpoCompleto);
            Storyboard.SetTargetProperty(anim, "Opacity");
            sb.Children.Add(anim);

            sb.Begin();
        }

        public void animacionNoHerido()
        {
            var sb = new Storyboard();

            // Animación para restaurar el desplazamiento de la vibración a su estado original
            var anim = new DoubleAnimation()
            {
                From = -10,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(150),
                EasingFunction = new BounceEase { Bounces = 2, EasingMode = EasingMode.EaseOut }
            };
            Storyboard.SetTarget(anim, CuerpoCompleto);
            Storyboard.SetTargetProperty(anim, "(UIElement.RenderTransform).(TransformGroup.Children)[0].(TranslateTransform.X)");

            sb.Children.Add(anim);
            sb.Begin();
        }


        public void activarAniIdle(bool activar)
        {
            if (activar)
            {
                var sb = new Storyboard();

                var easing = new SineEase { EasingMode = EasingMode.EaseInOut };

                // Obtener los valores actuales del escalado
                var transformGroup = (TransformGroup)CuerpoCompleto.RenderTransform;
                var scale = (ScaleTransform)transformGroup.Children[1];
                double actualX = scale.ScaleX;
                double actualY = scale.ScaleY;

                // Animación en X
                var animX = new DoubleAnimation()
                {
                    From = actualX,
                    To = actualX * 1.05,
                    Duration = TimeSpan.FromMilliseconds(250),
                    AutoReverse = true,
                    RepeatBehavior = new RepeatBehavior(10),
                    EasingFunction = easing
                };
                Storyboard.SetTarget(animX, CuerpoCompleto);
                Storyboard.SetTargetProperty(animX, "(UIElement.RenderTransform).(TransformGroup.Children)[1].(ScaleTransform.ScaleX)");
                sb.Children.Add(animX);

                // Animación en Y
                var animY = new DoubleAnimation()
                {
                    From = actualY,
                    To = actualY * 1.05,
                    Duration = TimeSpan.FromMilliseconds(250),
                    AutoReverse = true,
                    RepeatBehavior = new RepeatBehavior(10),
                    EasingFunction = easing
                };
                Storyboard.SetTarget(animY, CuerpoCompleto);
                Storyboard.SetTargetProperty(animY, "(UIElement.RenderTransform).(TransformGroup.Children)[1].(ScaleTransform.ScaleY)");
                sb.Children.Add(animY);

                sb.Completed += (s, e) =>
                {
                    scale.ScaleX = actualX;
                    scale.ScaleY = actualY;
                };

                sb.Begin();
            }
        }





        public void animacionAtaqueFlojo()
        {
            var sb = new Storyboard();

            // Movimiento general del cuerpo
            var mover = new DoubleAnimation()
            {
                To = 20,
                Duration = TimeSpan.FromMilliseconds(100),
                AutoReverse = true
            };
            Storyboard.SetTarget(mover, CuerpoCompleto);
            Storyboard.SetTargetProperty(mover, "(UIElement.RenderTransform).(TransformGroup.Children)[0].(TranslateTransform.X)");
            sb.Children.Add(mover);

            // Asegura que las partes tienen los transform necesarios
            EnsureRotateTransform(OrejaIzq);
            EnsureRotateTransform(OrejaDer);
            EnsureTranslateTransform(PiernaIzq);
            EnsureTranslateTransform(PiernaDer);
            EnsureScaleTransform(Boca);

            // Orejas vibrando
            var orejaIzq = new DoubleAnimation()
            {
                From = 0,
                To = -15,
                Duration = TimeSpan.FromMilliseconds(70),
                AutoReverse = true,
                RepeatBehavior = new RepeatBehavior(3)
            };
            Storyboard.SetTarget(orejaIzq, OrejaIzq);
            Storyboard.SetTargetProperty(orejaIzq, "(UIElement.RenderTransform).(RotateTransform.Angle)");
            sb.Children.Add(orejaIzq);

            var orejaDer = new DoubleAnimation()
            {
                From = 0,
                To = 15,
                Duration = TimeSpan.FromMilliseconds(70),
                AutoReverse = true,
                RepeatBehavior = new RepeatBehavior(3)
            };
            Storyboard.SetTarget(orejaDer, OrejaDer);
            Storyboard.SetTargetProperty(orejaDer, "(UIElement.RenderTransform).(RotateTransform.Angle)");
            sb.Children.Add(orejaDer);

            // Piernas rebotando
            var piernaIzq = new DoubleAnimation()
            {
                From = 0,
                To = -10,
                Duration = TimeSpan.FromMilliseconds(100),
                AutoReverse = true
            };
            Storyboard.SetTarget(piernaIzq, PiernaIzq);
            Storyboard.SetTargetProperty(piernaIzq, "(UIElement.RenderTransform).(TranslateTransform.Y)");
            sb.Children.Add(piernaIzq);

            var piernaDer = new DoubleAnimation()
            {
                From = 0,
                To = -10,
                Duration = TimeSpan.FromMilliseconds(100),
                AutoReverse = true
            };
            Storyboard.SetTarget(piernaDer, PiernaDer);
            Storyboard.SetTargetProperty(piernaDer, "(UIElement.RenderTransform).(TranslateTransform.Y)");
            sb.Children.Add(piernaDer);

            // Boca se abre
            var boca = new DoubleAnimation()
            {
                From = 1,
                To = 1.6,
                Duration = TimeSpan.FromMilliseconds(100),
                AutoReverse = true
            };
            Storyboard.SetTarget(boca, Boca);
            Storyboard.SetTargetProperty(boca, "(UIElement.RenderTransform).(ScaleTransform.ScaleY)");
            sb.Children.Add(boca);

            sb.Begin();
        }



        public void animacionAtaqueFuerte()
        {
            var sb = new Storyboard();

            // Crear imagen del proyectil
            Image proyectil = new Image()
            {
                Source = new BitmapImage(new Uri("ms-appx:///Assets/burbuja.png")),
                Width = 60,  // más grande
                Height = 60,
                RenderTransform = new TranslateTransform()
            };

            // Posición inicial: delante de la boca
            Canvas.SetLeft(proyectil, Canvas.GetLeft(Boca) + 10);
            Canvas.SetTop(proyectil, Canvas.GetTop(Boca));

            // Añadir al canvas si no está
            if (!CuerpoCompleto.Children.Contains(proyectil))
                CuerpoCompleto.Children.Add(proyectil);

            // Animación de desplazamiento horizontal (burbuja)
            var disparo = new DoubleAnimation()
            {
                From = 0,
                To = 300,
                Duration = TimeSpan.FromMilliseconds(500),
                EasingFunction = new ExponentialEase { EasingMode = EasingMode.EaseOut }
            };
            Storyboard.SetTarget(disparo, proyectil);
            Storyboard.SetTargetProperty(disparo, "(UIElement.RenderTransform).(TranslateTransform.X)");
            sb.Children.Add(disparo);

            // Animación de la boca (ligera apertura hacia abajo)
            var bocaAnim = new DoubleAnimation()
            {
                From = Canvas.GetTop(Boca),
                To = Canvas.GetTop(Boca) + 8,
                Duration = TimeSpan.FromMilliseconds(150),
                AutoReverse = true
            };
            Storyboard.SetTarget(bocaAnim, Boca);
            Storyboard.SetTargetProperty(bocaAnim, "(Canvas.Top)");
            sb.Children.Add(bocaAnim);

            // Quitar proyectil al terminar
            sb.Completed += (s, e) => CuerpoCompleto.Children.Remove(proyectil);

            sb.Begin();
        }


        public void animacionDefensa()
        {
            var sb = new Storyboard();

            EnsureScaleTransform(Boca);
            EnsureRotateTransform(Cola);

            // Cuerpo cambia a verde
            var original = Cuerpo.Fill;
            Cuerpo.Fill = new SolidColorBrush(Windows.UI.Colors.LightGreen);
            var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
            timer.Tick += (s, args) =>
            {
                Cuerpo.Fill = original;
                timer.Stop();
            };
            timer.Start();

            // Cola se enrolla (rotación)
            var cola = new DoubleAnimation()
            {
                From = 0,
                To = -30,
                Duration = TimeSpan.FromMilliseconds(200),
                AutoReverse = true
            };
            Storyboard.SetTarget(cola, Cola);
            Storyboard.SetTargetProperty(cola, "(UIElement.RenderTransform).(RotateTransform.Angle)");
            sb.Children.Add(cola);

            // Boca se cierra (se encoge)
            var boca = new DoubleAnimation()
            {
                From = 1,
                To = 0.5,
                Duration = TimeSpan.FromMilliseconds(150),
                AutoReverse = true
            };
            Storyboard.SetTarget(boca, Boca);
            Storyboard.SetTargetProperty(boca, "(UIElement.RenderTransform).(ScaleTransform.ScaleY)");
            sb.Children.Add(boca);

            sb.Begin();
        }


        public void animacionDescasar()
        {
            var sb = new Storyboard();

            EnsureTranslateTransform(Cola);
            EnsureScaleTransform(OjoIzqui);
            EnsureScaleTransform(OjoDere);

            // Cuerpo se desvanece
            var opacidad = new DoubleAnimation()
            {
                To = 0.5,
                Duration = TimeSpan.FromMilliseconds(500),
                AutoReverse = true
            };
            Storyboard.SetTarget(opacidad, CuerpoCompleto);
            Storyboard.SetTargetProperty(opacidad, "Opacity");
            sb.Children.Add(opacidad);

            // Ojos se cierran (escalar vertical)
            var ojoI = new DoubleAnimation()
            {
                To = 0.1,
                Duration = TimeSpan.FromMilliseconds(500),
                AutoReverse = true
            };
            Storyboard.SetTarget(ojoI, OjoIzqui);
            Storyboard.SetTargetProperty(ojoI, "(UIElement.RenderTransform).(ScaleTransform.ScaleY)");
            sb.Children.Add(ojoI);

            var ojoD = new DoubleAnimation()
            {
                To = 0.1,
                Duration = TimeSpan.FromMilliseconds(500),
                AutoReverse = true
            };
            Storyboard.SetTarget(ojoD, OjoDere);
            Storyboard.SetTargetProperty(ojoD, "(UIElement.RenderTransform).(ScaleTransform.ScaleY)");
            sb.Children.Add(ojoD);

            // Cola baja
            var cola = new DoubleAnimation()
            {
                To = 15,
                Duration = TimeSpan.FromMilliseconds(500),
                AutoReverse = true
            };
            Storyboard.SetTarget(cola, Cola);
            Storyboard.SetTargetProperty(cola, "(UIElement.RenderTransform).(TranslateTransform.Y)");
            sb.Children.Add(cola);

            sb.Begin();
        }


        public void animacionCansado()
        {
            var sb = new Storyboard();
            var anim = new DoubleAnimation()
            {
                From = 1,
                To = 0.3,
                Duration = TimeSpan.FromMilliseconds(100),
                AutoReverse = true,
                RepeatBehavior = new RepeatBehavior(3)
            };
            Storyboard.SetTarget(anim, CuerpoCompleto);
            Storyboard.SetTargetProperty(anim, "Opacity");
            sb.Children.Add(anim);
            sb.Begin();
        }



        public async void animacionDerrota()
        {
            var sb = new Storyboard();

            // Caída
            var caida = new DoubleAnimation()
            {
                To = 200,
                Duration = TimeSpan.FromMilliseconds(500)
            };
            Storyboard.SetTarget(caida, CuerpoCompleto);
            Storyboard.SetTargetProperty(caida, "(UIElement.RenderTransform).(TransformGroup.Children)[0].(TranslateTransform.Y)");

            // Desvanecimiento
            var fadeOut = new DoubleAnimation()
            {
                To = 0,
                Duration = TimeSpan.FromMilliseconds(500)
            };
            Storyboard.SetTarget(fadeOut, CuerpoCompleto);
            Storyboard.SetTargetProperty(fadeOut, "Opacity");

            sb.Children.Add(caida);
            sb.Children.Add(fadeOut);
            sb.Begin();

            await Task.Delay(4000);

            var volver = new Storyboard();

            var subir = new DoubleAnimation()
            {
                To = 0,
                Duration = TimeSpan.FromMilliseconds(400)
            };
            Storyboard.SetTarget(subir, CuerpoCompleto);
            Storyboard.SetTargetProperty(subir, "(UIElement.RenderTransform).(TransformGroup.Children)[0].(TranslateTransform.Y)");

            var fadeIn = new DoubleAnimation()
            {
                To = 1,
                Duration = TimeSpan.FromMilliseconds(400)
            };
            Storyboard.SetTarget(fadeIn, CuerpoCompleto);
            Storyboard.SetTargetProperty(fadeIn, "Opacity");

            volver.Children.Add(subir);
            volver.Children.Add(fadeIn);
            volver.Begin();
        }

        public void animacionHerido()
        {
            var sb = new Storyboard();

            var vibrar = new DoubleAnimation()
            {
                From = -10,
                To = 10,
                Duration = TimeSpan.FromMilliseconds(50),
                AutoReverse = true,
                RepeatBehavior = new RepeatBehavior(6)
            };

            Storyboard.SetTarget(vibrar, CuerpoCompleto);
            Storyboard.SetTargetProperty(vibrar, "(UIElement.RenderTransform).(TransformGroup.Children)[0].(TranslateTransform.X)");

            sb.Children.Add(vibrar);
            sb.Begin();
        }

        public void animacionEscudo()
        {
            var sb = new Storyboard();

            // Crear imagen del escudo
            Image escudo = new Image()
            {
                Source = new BitmapImage(new Uri("ms-appx:///Assets/escudo.png")),
                Width = 800, 
                Height = 800,
                Opacity = 0,
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = new TranslateTransform()
            };

            // Centrar el escudo respecto al cuerpo
            double escudoLeft = Canvas.GetLeft(Cuerpo) + (Cuerpo.Width / 2) - (escudo.Width / 2);
            double escudoTop = Canvas.GetTop(Cuerpo) + (Cuerpo.Height / 2) - (escudo.Height / 2);
            Canvas.SetLeft(escudo, escudoLeft);
            Canvas.SetTop(escudo, escudoTop);

            // Añadir al fondo si no está ya
            if (!CuerpoCompleto.Children.Contains(escudo))
                CuerpoCompleto.Children.Insert(0, escudo); // insertarlo detrás del cuerpo

            // Animar opacidad para aparecer y desaparecer
            var fade = new DoubleAnimation()
            {
                From = 0,
                To = 1,
                Duration = TimeSpan.FromMilliseconds(100),
                AutoReverse = true,
                RepeatBehavior = new RepeatBehavior(1)
            };
            Storyboard.SetTarget(fade, escudo);
            Storyboard.SetTargetProperty(fade, "Opacity");
            sb.Children.Add(fade);

            // Movimiento leve hacia arriba (efecto mágico)
            var subir = new DoubleAnimation()
            {
                From = 0,
                To = -20,
                Duration = TimeSpan.FromMilliseconds(300),
                AutoReverse = true
            };
            Storyboard.SetTarget(subir, escudo);
            Storyboard.SetTargetProperty(subir, "(UIElement.RenderTransform).(TranslateTransform.Y)");
            sb.Children.Add(subir);

            // Reacción en orejas
            var orejaIzq = new DoubleAnimation()
            {
                From = Canvas.GetTop(OrejaIzq),
                To = Canvas.GetTop(OrejaIzq) - 5,
                Duration = TimeSpan.FromMilliseconds(100),
                AutoReverse = true
            };
            Storyboard.SetTarget(orejaIzq, OrejaIzq);
            Storyboard.SetTargetProperty(orejaIzq, "(Canvas.Top)");
            sb.Children.Add(orejaIzq);

            var orejaDer = new DoubleAnimation()
            {
                From = Canvas.GetTop(OrejaDer),
                To = Canvas.GetTop(OrejaDer) - 5,
                Duration = TimeSpan.FromMilliseconds(100),
                AutoReverse = true
            };
            Storyboard.SetTarget(orejaDer, OrejaDer);
            Storyboard.SetTargetProperty(orejaDer, "(Canvas.Top)");
            sb.Children.Add(orejaDer);

            // Limpiar la imagen al finalizar
            sb.Completed += (s, e2) => CuerpoCompleto.Children.Remove(escudo);

            sb.Begin();
        }



        private void EnsureRotateTransform(UIElement element)
        {
            if (element.RenderTransform == null || !(element.RenderTransform is RotateTransform))
                element.RenderTransform = new RotateTransform();
        }

        private void EnsureTranslateTransform(UIElement element)
        {
            if (element.RenderTransform == null || !(element.RenderTransform is TranslateTransform))
                element.RenderTransform = new TranslateTransform();
        }

        private void EnsureScaleTransform(UIElement element)
        {
            if (element.RenderTransform == null || !(element.RenderTransform is ScaleTransform))
                element.RenderTransform = new ScaleTransform();
        }


    }
}