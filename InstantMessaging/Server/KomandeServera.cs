using System;
using System.Collections.Generic;
using Zajednicko;

namespace Server
{
    public class KomandeServera
    {
        private readonly UpravljanjeServerima upravljanje;
        private string unos = "";

        public KomandeServera(UpravljanjeServerima upravljanje)
        {
            this.upravljanje = upravljanje;
        }

        public void Obradi()
        {
            while (Console.KeyAvailable)
            {
                ConsoleKeyInfo taster = Console.ReadKey(true);
                if (taster.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    Izvrsi(unos.Split(','));
                    unos = "";
                }
                else if (taster.Key == ConsoleKey.Backspace && unos.Length > 0)
                {
                    unos = unos.Substring(0, unos.Length - 1);
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(taster.KeyChar))
                {
                    unos += taster.KeyChar;
                    Console.Write(taster.KeyChar);
                }
            }
        }

        public void IspisiPomoc()
        {
            Console.WriteLine("Komande: dodaj,server,kanal   prikazi,server,kanal");
        }

        private void Izvrsi(string[] delovi)
        {
            if (delovi.Length != 3)
            {
                IspisiPomoc();
                return;
            }

            string komanda = delovi[0].Trim();
            string server = delovi[1].Trim();
            string kanal = delovi[2].Trim();

            if (!upravljanje.Serveri.ContainsKey(server) || kanal == "")
            {
                Console.WriteLine("Server ne postoji ili kanal nije unet.");
            }
            else if (komanda == "dodaj")
            {
                bool dodat = upravljanje.DodajKanal(server, kanal);
                Console.WriteLine(dodat ? "Kanal je dodat." : "Taj kanal već postoji.");
            }
            else if (komanda == "prikazi")
            {
                PrikaziPoruke(server, kanal);
            }
            else
            {
                IspisiPomoc();
            }
        }

        private void PrikaziPoruke(string server, string kanal)
        {
            List<Kanal> kanali = upravljanje.Serveri[server];
            if (!kanali.Exists(k => k.Naziv == kanal))
            {
                Console.WriteLine("Taj kanal ne postoji.");
                return;
            }

            List<Poruka> poruke = kanali.Find(k => k.Naziv == kanal).Poruke;
            Console.WriteLine("Broj poruka u kanalu {0}: {1}", kanal, poruke.Count);
            foreach (Poruka poruka in poruke)
            {
                Console.WriteLine("[{0}]-[{1}]: [{2}]", poruka.VremenskiTrenutak, poruka.Posiljalac, poruka.Sadrzaj);
            }
        }
    }
}