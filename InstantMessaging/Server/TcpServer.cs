using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Zajednicko;

namespace Server
{
    public class TcpServer
    {
        private const int CEKANJE = 3 * 1000 * 1000; 

        private readonly Socket serverSocket;
        private readonly UpravljanjeServerima upravljanje;

        public TcpServer(UpravljanjeServerima upravljanje)
        {
            this.upravljanje = upravljanje;
            serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            serverSocket.Bind(new IPEndPoint(IPAddress.Any, Mreza.TCP_PORT));
            serverSocket.Listen(10);
        }

        public void OpsluziKlijenta()
        {
            if (!serverSocket.Poll(CEKANJE, SelectMode.SelectRead))
            {
                return; 
            }

            PovezaniKlijent klijent = new PovezaniKlijent(serverSocket.Accept());
            try
            {
                while (true)
                {
                    ObradiPaket(klijent, Mreza.Primi(klijent.Socket));
                }
            }
            catch (SocketException)
            {
                Console.WriteLine("Klijent {0} se odjavio.", klijent.Nadimak);
            }
            klijent.Socket.Close();
        }

        private void ObradiPaket(PovezaniKlijent klijent, Paket paket)
        {
            switch (paket.Tip)
            {
                case TipPaketa.Nadimak:
                    klijent.Nadimak = paket.Tekst;
                    Console.WriteLine("Povezan klijent: {0}", klijent.Nadimak);
                    List<string> serveri = new List<string>(upravljanje.Serveri.Keys);
                    Mreza.Posalji(klijent.Socket, new Paket(TipPaketa.ListaServera, serveri));
                    break;
                case TipPaketa.IzborServera:
                    klijent.IzabraniServer = paket.Tekst;
                    List<string> kanali = upravljanje.Serveri[paket.Tekst].ConvertAll(k => k.Naziv);
                    Mreza.Posalji(klijent.Socket, new Paket(TipPaketa.ListaKanala, kanali));
                    break;

                case TipPaketa.IzborKanala:
                    klijent.IzabraniKanal = paket.Tekst;
                    Console.WriteLine("{0} je u kanalu {1}: {2}", klijent.Nadimak, klijent.IzabraniServer, klijent.IzabraniKanal);
                    break;

                case TipPaketa.NovaPoruka:
                    string vreme = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string tekst = Sifra.Desifruj(paket.Tekst, klijent.IzabraniKanal, klijent.Nadimak);
                    upravljanje.SacuvajPoruku(klijent.IzabraniServer, klijent.IzabraniKanal, new Poruka(klijent.Nadimak, vreme, tekst));
                    Console.WriteLine("[{0}]-[{1}]: [{2}]:[{3}]-[{4}]", vreme, klijent.IzabraniServer, klijent.IzabraniKanal, tekst, klijent.Nadimak);
                    break;
            }
        }
    }
}