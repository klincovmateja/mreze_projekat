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

        public MainWindow()
        {
            InitializeComponent();
        }
        private void Prijava_Click(object sender, RoutedEventArgs e)
        {
            string nadimak = unosNadimka.Text.Trim();
            if (nadimak == "" || !IPAddress.TryParse(unosAdrese.Text, out IPAddress adresa))
            {
                status.Text = "Unesi nadimak i ispravnu IP adresu.";
                return;
            }

            try
            {
                IPEndPoint tcpAdresa = veza.Prijavi(adresa);
                status.Text = "Prijavljen. TCP utičnica servera: " + tcpAdresa;
            }
            catch (SocketException)
            {
                status.Text = "Server se ne javlja. Provjeri da li je pokrenut.";
            }
        }
    }
}

