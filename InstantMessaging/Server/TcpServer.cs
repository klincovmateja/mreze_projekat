using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using Zajednicko;

namespace Server
{
    public class TcpServer
    {
        private readonly Socket serverSocket;
        private readonly UpravljanjeServerima upravljanje;
        private readonly List<PovezaniKlijent> klijenti = new List<PovezaniKlijent>();

        public TcpServer(UpravljanjeServerima upravljanje)
        {
            this.upravljanje = upravljanje;
            serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            serverSocket.Bind(new IPEndPoint(IPAddress.Any, Mreza.TCP_PORT));
            serverSocket.Listen(10);
            serverSocket.Blocking = false;
        }

        public void PrihvatiKlijenta()
        {
            if (serverSocket.Poll(0, SelectMode.SelectRead))
            {
                Socket socket = serverSocket.Accept();
                socket.Blocking = false;
                klijenti.Add(new PovezaniKlijent(socket));
            }
        }

        public void ObradiKlijente()
        {
            foreach (PovezaniKlijent klijent in klijenti.ToArray())
            {
                try
                {
                    if (klijent.Socket.Poll(0, SelectMode.SelectRead))
                    {
                        ObradiPaket(klijent, Mreza.Primi(klijent.Socket));
                    }
                }
                catch (SocketException)
                {
                    Console.WriteLine("Klijent {0} se odjavio.", klijent.Nadimak);
                    klijent.Socket.Close();
                    klijenti.Remove(klijent);
                }
            }
        }

        private void ObradiPaket(PovezaniKlijent klijent, Paket paket)
        {
            switch (paket.Tip)
            {
                case TipPaketa.Nadimak:
                    klijent.Nadimak = paket.Tekst;
                    klijent.PoslednjiIzlaz = paket.Stavke[0];
                    Console.WriteLine("Povezan klijent: {0}", klijent.Nadimak);
                    List<string> serveri = new List<string>(upravljanje.Serveri.Keys);
                    Mreza.Posalji(klijent.Socket, new Paket(TipPaketa.ListaServera, serveri));
                    break;
                case TipPaketa.IzborServera:
                    klijent.IzabraniServer = paket.Tekst;
                    klijent.IzabraniKanal = "";
                    List<string> kanali = upravljanje.Serveri[paket.Tekst].ConvertAll(k => BrojNeprocitanih(klijent, k) + " " + k.Naziv);
                    Mreza.Posalji(klijent.Socket, new Paket(TipPaketa.ListaKanala, kanali));
                    break;

                case TipPaketa.IzborKanala:
                    klijent.IzabraniKanal = paket.Tekst;
                    Console.WriteLine("{0} je u kanalu {1}: {2}", klijent.Nadimak, klijent.IzabraniServer, klijent.IzabraniKanal);
                    Kanal kanal = upravljanje.Serveri[klijent.IzabraniServer].Find(k => k.Naziv == paket.Tekst);
                    klijent.ProcitaniKanali.Add(kanal);
                    Mreza.Posalji(klijent.Socket, new Paket(TipPaketa.PorukeKanala, kanal.Poruke.ConvertAll(p => p.ZaPrikaz())));
                    break;

                case TipPaketa.NovaPoruka:
                    string vreme = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    string tekst = Sifra.Desifruj(paket.Tekst, klijent.IzabraniKanal, klijent.Nadimak);
                    Poruka poruka = new Poruka(klijent.Nadimak, vreme, tekst);
                    upravljanje.SacuvajPoruku(klijent.IzabraniServer, klijent.IzabraniKanal, poruka);
                    Console.WriteLine("[{0}]-[{1}]: [{2}]:[{3}]-[{4}]", vreme, klijent.IzabraniServer, klijent.IzabraniKanal, tekst, klijent.Nadimak);
                    PosaljiKanalu(klijent.IzabraniServer, klijent.IzabraniKanal, poruka);
                    break;
            }
        }

        private static int BrojNeprocitanih(PovezaniKlijent klijent, Kanal kanal)
        {
            if (klijent.ProcitaniKanali.Contains(kanal))
            {
                return 0;
            }
            return kanal.Poruke.FindAll(p => p.Posiljalac != klijent.Nadimak
                && string.CompareOrdinal(p.VremenskiTrenutak, klijent.PoslednjiIzlaz) > 0).Count;
        }

        private void PosaljiKanalu(string server, string kanal, Poruka poruka)
        {
            foreach (PovezaniKlijent primalac in klijenti)
            {
                if (primalac.IzabraniServer != server || primalac.IzabraniKanal != kanal)
                {
                    continue;
                }

                try
                {
                    Mreza.Posalji(primalac.Socket, new Paket(TipPaketa.NovaPoruka, poruka.ZaPrikaz()));
                }
                catch (SocketException)
                {
                    Console.WriteLine("Poruka nije stigla do klijenta {0}.", primalac.Nadimak);
                }
            }
        }
    }
}