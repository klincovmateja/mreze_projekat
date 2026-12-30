using System;
using System.Windows.Threading;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Net;
using System.Net.Sockets;

namespace Klijent
{
    
    public partial class MainWindow : Window
    {
        private readonly KlijentVeza veza = new KlijentVeza();
        private string nadimak = "";
        private Datoteka datoteka;
        private readonly DispatcherTimer tajmer = new DispatcherTimer();

        public MainWindow()
        {
            InitializeComponent();
            tajmer.Interval = TimeSpan.FromMilliseconds(200);
            tajmer.Tick += Tajmer_Tick;
        }
        private void Prijava_Click(object sender, RoutedEventArgs e)
        {
             nadimak = unosNadimka.Text.Trim();
            if (!Datoteka.IspravanNadimak(nadimak) || !IPAddress.TryParse(unosAdrese.Text, out IPAddress adresa))
            {
                status.Text = "Unesi nadimak i ispravnu IP adresu.";
                return;
            }

            try
            {
                datoteka = new Datoteka(nadimak);
                IPEndPoint tcpAdresa = veza.Prijavi(adresa);
                listaServera.ItemsSource = veza.PoveziSe(tcpAdresa, nadimak, datoteka.PoslednjiIzlaz);
                panelPrijava.Visibility = Visibility.Collapsed;
                panelGlavni.Visibility = Visibility.Visible;
                tajmer.Start();
                listaServera.SelectedItem = datoteka.PoslednjiServer;
            }
            catch (SocketException)
            {
                status.Text = "Server se ne javlja. Provjeri da li je pokrenut.";
            }
        }

        private void ListaServera_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (listaServera.SelectedIndex < 0)
            {
                return;
            }

            try
            {
                string server = (string)listaServera.SelectedItem;
                listaKanala.ItemsSource = veza.IzaberiServer(server);
                datoteka.DodajServer(server);
                listaPoruka.Items.Clear();
                naslovKanala.Text = "Izaberi kanal";
            }
            catch (SocketException)
            {
                VratiNaPrijavu();
            }
        }

        private void ListaKanala_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (listaKanala.SelectedIndex < 0)
            {
                return;
            }

            try
            {
                KanalPrikaz kanal = (KanalPrikaz)listaKanala.SelectedItem;
                List<string> poruke = veza.IzaberiKanal(kanal.Naziv);
                listaPoruka.Items.Clear();
                poruke.ForEach(PrikaziPoruku);
                naslovKanala.Text = "# " + kanal.Naziv;
                kanal.Neprocitano = 0;
                listaKanala.Items.Refresh();
            }
            catch (SocketException)
            {
                VratiNaPrijavu();
            }
        }

        private void Posalji_Click(object sender, RoutedEventArgs e)
        {
            string tekst = unosPoruke.Text.Trim();
            if (tekst == "" || listaKanala.SelectedIndex < 0)
            {
                return;
            }

            try
            {
                veza.PosaljiPoruku(tekst, ((KanalPrikaz)listaKanala.SelectedItem).Naziv, nadimak);
                unosPoruke.Clear();
            }
            catch (SocketException)
            {
                VratiNaPrijavu();
            }
        }
        private void Tajmer_Tick(object sender, EventArgs e)
        {
            try
            {
                while (veza.ImaNovuPoruku())
                {
                    PrikaziPoruku(veza.PrimiPoruku());
                }
            }
            catch (SocketException)
            {
                VratiNaPrijavu();
            }
        }

        private void PrikaziPoruku(string poruka)
        {
            listaPoruka.Items.Add(poruka);
            listaPoruka.ScrollIntoView(poruka);
        }

        protected override void OnClosed(EventArgs e)
        {
            if (panelGlavni.Visibility == Visibility.Visible)
            {
                datoteka.SacuvajIzlaz();
            }
            base.OnClosed(e);
        }

        private void VratiNaPrijavu()
        {
            tajmer.Stop();
            datoteka.SacuvajIzlaz();
            listaKanala.ItemsSource = new List<string>();
            listaPoruka.Items.Clear();
            panelGlavni.Visibility = Visibility.Collapsed;
            panelPrijava.Visibility = Visibility.Visible;
            status.Text = "Veza sa serverom je prekinuta.";
        }
    }
}

