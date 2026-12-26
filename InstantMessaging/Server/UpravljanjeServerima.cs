using System.Collections.Generic;
using Zajednicko;

namespace Server
{
    public class UpravljanjeServerima
    {
        public Dictionary<string, List<Kanal>> Serveri { get; } = new Dictionary<string, List<Kanal>>();

        public bool DodajServer(string naziv)
        {
            if(Serveri.ContainsKey(naziv))
            {
                return false;
            }
            Serveri.Add(naziv, new List<Kanal>());
            return true;
        }

        public bool DodajKanal(string server, string naziv)
        {
            if (Serveri[server].Exists(k => k.Naziv == naziv))
            {
                return false;
            }
            Serveri[server].Add(new Kanal(naziv));
            return true;
        }

        public void SacuvajPoruku(string server, string kanal, Poruka poruka)
        {
            Serveri[server].Find(k => k.Naziv == kanal).Poruke.Add(poruka);
        }
    }
}
 