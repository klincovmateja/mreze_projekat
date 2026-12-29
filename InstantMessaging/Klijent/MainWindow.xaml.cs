using System;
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
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly KlijentVeza veza = new KlijentVeza();
        private string nadimak = "";
        private Datoteka datoteka;

        public MainWindow()
        {
            InitializeComponent();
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
                listaServera.ItemsSource = veza.PoveziSe(tcpAdresa, nadimak);
                panelPrijava.Visibility = Visibility.Collapsed;
                panelGlavni.Visibility = Visibility.Visible;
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
                string kanal = (string)listaKanala.SelectedItem;
                veza.IzaberiKanal(kanal);
                listaPoruka.Items.Clear();
                naslovKanala.Text = "# " + kanal;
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
                veza.PosaljiPoruku(tekst, (string)listaKanala.SelectedItem, nadimak);
                string vreme = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                listaPoruka.Items.Add("[" + vreme + "]-[" + nadimak + "]: " + tekst);
                unosPoruke.Clear();
            }
            catch (SocketException)
            {
                VratiNaPrijavu();
            }
        }

        private void VratiNaPrijavu()
        {
            panelGlavni.Visibility = Visibility.Collapsed;
            panelPrijava.Visibility = Visibility.Visible;
            status.Text = "Veza sa serverom je prekinuta.";
        }
    }
}

