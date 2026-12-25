using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Zajednicko;

namespace Klijent
{
    public class KlijentVeza
    {
        private Socket tcpSocket;
        public IPEndPoint Prijavi(IPAddress adresaServera)
        {
            using (Socket udpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp))
            {
                udpSocket.ReceiveTimeout = 3000; 
                udpSocket.SendTo(Encoding.UTF8.GetBytes("PRIJAVA"), new IPEndPoint(adresaServera, Mreza.UDP_PORT));

                byte[] bafer = new byte[1024];
                EndPoint posiljalac = new IPEndPoint(IPAddress.Any, 0);
                int brojBajtova = udpSocket.ReceiveFrom(bafer, ref posiljalac);

                string[] delovi = Encoding.UTF8.GetString(bafer, 0, brojBajtova).Split(':');
                return new IPEndPoint(IPAddress.Parse(delovi[0]), int.Parse(delovi[1]));
            }
        }

        public List<string> PoveziSe(IPEndPoint tcpAdresa, string nadimak)
        {
            tcpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            tcpSocket.Connect(tcpAdresa);

            Mreza.Posalji(tcpSocket, new Paket(TipPaketa.Nadimak, nadimak));
            return Mreza.Primi(tcpSocket).Stavke;
        }

        public List<string> IzaberiServer(string server)
        {
            Mreza.Posalji(tcpSocket, new Paket(TipPaketa.IzborServera, server));
            return Mreza.Primi(tcpSocket).Stavke;
        }

        public void IzaberiKanal(string kanal)
        {
            Mreza.Posalji(tcpSocket, new Paket(TipPaketa.IzborKanala, kanal));
        }

        public void PosaljiPoruku(string tekst, string kanal, string nadimak)
        {
            string sifrovano = Sifra.Sifruj(tekst, kanal, nadimak);
            Mreza.Posalji(tcpSocket, new Paket(TipPaketa.NovaPoruka, sifrovano));
        }
    }
}