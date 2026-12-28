using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Zajednicko;

namespace Server
{
    public class UdpPrijava
    {
        private const int CEKANJE = 10 * 1000;
        private readonly Socket udpSocket;

        public UdpPrijava()
        {
            udpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            udpSocket.Bind(new IPEndPoint(IPAddress.Any, Mreza.UDP_PORT));
            udpSocket.Blocking = false;
        }

        public void Obradi()
        {
            if (!udpSocket.Poll(CEKANJE, SelectMode.SelectRead))
            {
                return;
            }
            byte[] bafer = new byte[1024];
            EndPoint klijent = new IPEndPoint(IPAddress.Any, 0);
            try
            {
                int brojBajtova = udpSocket.ReceiveFrom(bafer, ref klijent);
                string poruka = Encoding.UTF8.GetString(bafer, 0, brojBajtova);
                if (poruka == "PRIJAVA")
                {
                    string odgovor = AdresaPrema(klijent) + ":" + Mreza.TCP_PORT;
                    udpSocket.SendTo(Encoding.UTF8.GetBytes(odgovor), klijent);
                    Console.WriteLine("Prijava sa {0}, poslato: {1}", klijent, odgovor);
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine("Greška pri prijavi: {0}", ex.Message);
            }
        }

        // IP adresa ovog računara preko koje ga klijent vidi
        private static IPAddress AdresaPrema(EndPoint klijent)
        {
            using (Socket s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp))
            {
                s.Connect(klijent);
                return ((IPEndPoint)s.LocalEndPoint).Address;
            }
        }
    }
}