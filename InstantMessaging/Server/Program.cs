using System;

namespace Server
{
    public class Program
    {
        static void Main(string[] args)
        {
            UpravljanjeServerima upravljanje = new UpravljanjeServerima();
            UnesiServere(upravljanje);
            UdpPrijava prijava = new UdpPrijava();
            TcpServer tcpServer = new TcpServer(upravljanje);
            Console.WriteLine("Server čeka prijave...");
            KomandeServera komande = new KomandeServera(upravljanje);
            komande.IspisiPomoc();
            while (true)
            {
                prijava.Obradi();
                tcpServer.PrihvatiKlijenta();
                tcpServer.ObradiKlijente();
                komande.Obradi();
            }
        }

        static void UnesiServere(UpravljanjeServerima upravljanje)
        {
            string server = Unos("Naziv servera (prazno za kraj): ");
            while (server != "")
            {
                if (upravljanje.DodajServer(server))
                {
                    UnesiKanale(upravljanje, server);
                }
                else
                {
                    Console.WriteLine("Taj server već postoji.");
                }
                server = Unos("Naziv servera (prazno za kraj): ");
            }
        }

        static void UnesiKanale(UpravljanjeServerima upravljanje, string server)
        {
            string kanal = Unos("  Naziv kanala (prazno za kraj): ");
            while (kanal != "")
            {
                if (!upravljanje.DodajKanal(server, kanal))
                {
                    Console.WriteLine("  Taj kanal već postoji.");
                }
                kanal = Unos("  Naziv kanala (prazno za kraj): ");
            }
        }

        static string Unos(string tekst)
        {
            Console.Write(tekst);
            return Console.ReadLine().Trim();
        }
    }
}

