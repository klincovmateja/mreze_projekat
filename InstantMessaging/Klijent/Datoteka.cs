using System;
using System.Collections.Generic;
using System.IO;

namespace Klijent
{
    public class Datoteka
    {
        private const string IZLAZ = "Izlaz: ";
        private readonly string putanja;
        private readonly List<string> serveri = new List<string>();
        public string PoslednjiIzlaz { get; private set; } = "";

        public string PoslednjiServer
        {
            get { return serveri.Count == 0 ? "" : serveri[serveri.Count - 1]; }
        }

        public Datoteka(string nadimak)
        {
            putanja = "klijent_" + nadimak + ".txt";
            if (File.Exists(putanja))
            {
                foreach (string red in File.ReadAllLines(putanja))
                {
                    if (red.StartsWith(IZLAZ))
                    {
                        PoslednjiIzlaz = red.Substring(IZLAZ.Length);
                    }
                    else
                    {
                        serveri.Add(red);
                    }
                }
            }
        }

        public static bool IspravanNadimak(string nadimak)
        {
            return nadimak != "" && nadimak.IndexOfAny(Path.GetInvalidFileNameChars()) < 0;
        }

        public void DodajServer(string server)
        {
            serveri.Remove(server);
            serveri.Add(server);
            Sacuvaj();
        }

        public void SacuvajIzlaz()
        {
            PoslednjiIzlaz = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            Sacuvaj();
        }

        private void Sacuvaj()
        {
            List<string> redovi = new List<string>(serveri);
            redovi.Add(IZLAZ + PoslednjiIzlaz);
            File.WriteAllLines(putanja, redovi);
        }
    }
}