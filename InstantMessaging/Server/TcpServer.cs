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
            }
        }
    }
}