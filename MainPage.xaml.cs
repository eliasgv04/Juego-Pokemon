using System;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Navigation;
using IPOkemon_RHL_EGV.Paginas;
using Microsoft.Toolkit.Uwp.Notifications;
using Windows.UI.Notifications;

namespace IPOkemon_RHL_EGV
{
    public sealed partial class MainPage : Page
    {
        public static bool IsIdleAnimationActive { get; private set; }

        public MainPage()
        {
            this.InitializeComponent();

            
            ApplicationView.GetForCurrentView().SetPreferredMinSize(new Windows.Foundation.Size(320, 320));
            ApplicationView.GetForCurrentView().VisibleBoundsChanged += MainPage_VisibleBoundsChanged;

            
            MarcoPrincipal.Navigate(typeof(Paginas.InicioPage));

            
            var tileContent = new TileContent()
            {
                Visual = new TileVisual()
                {
                    TileMedium = new TileBinding()
                    {
                        Content = new TileBindingContentAdaptive()
                        {
                            Children =
                            {
                                new AdaptiveText() { Text = "IPOkemon 2025", HintStyle = AdaptiveTextStyle.Subtitle },
                                new AdaptiveText() { Text = "Haz evolucionar tu equipo", HintStyle = AdaptiveTextStyle.CaptionSubtle }
                            }
                        }
                    },
                    TileWide = new TileBinding()
                    {
                        Branding = TileBranding.NameAndLogo,
                        DisplayName = "Versión Final",
                        Content = new TileBindingContentAdaptive()
                        {
                            Children =
                            {
                                new AdaptiveText() { Text = "IPOkemon 2025", HintStyle = AdaptiveTextStyle.Subtitle },
                                new AdaptiveText() { Text = "Haz evolucionar tu equipo", HintStyle = AdaptiveTextStyle.CaptionSubtle },
                                new AdaptiveText() { Text = "Una app para entrenadores con estilo UWP", HintWrap = true }
                            }
                        }
                    }
                }
            };

            var tileNotif = new TileNotification(tileContent.GetXml());
            tileNotif.ExpirationTime = DateTimeOffset.UtcNow.AddMinutes(60);

            TileUpdateManager.CreateTileUpdaterForApplication().Update(tileNotif);
        }

        private void MainPage_VisibleBoundsChanged(ApplicationView sender, object args)
        {
            var width = sender.VisibleBounds.Width;

            if (width >= 720)
            {
                sView.DisplayMode = SplitViewDisplayMode.CompactInline;
                sView.IsPaneOpen = true;
            }
            else if (width >= 360)
            {
                sView.DisplayMode = SplitViewDisplayMode.CompactOverlay;
                sView.IsPaneOpen = false;
            }
            else
            {
                sView.DisplayMode = SplitViewDisplayMode.Overlay;
                sView.IsPaneOpen = false;
            }
        }

        private void IrAInicio_Click(object sender, RoutedEventArgs e)
        {
            MarcoPrincipal.Navigate(typeof(InicioPage));
        }

        private void IrAColeccion_Click(object sender, RoutedEventArgs e)
        {
            MarcoPrincipal.Navigate(typeof(ColeccionPage));
        }

        private void IrADatos_Click(object sender, RoutedEventArgs e)
        {
            MarcoPrincipal.Navigate(typeof(DatosPage));
        }

        private void IrADuelo_Click(object sender, RoutedEventArgs e)
        {
            MarcoPrincipal.Navigate(typeof(DueloPage));
        }

        private void IrAInfo_Click(object sender, RoutedEventArgs e)
        {
            MarcoPrincipal.Navigate(typeof(InfoPage));
        }
    }
}
