using System.Collections.Generic;
using System.IO;

namespace Klijent
{
    public class Datoteka
    {
        private readonly string putanja;
        private readonly List<string> serveri = new List<string>();

        public string PoslednjiServer
        {
            get { return serveri.Count == 0 ? "" : serveri[serveri.Count - 1]; }
        }

        public Datoteka(string nadimak)
        {
            putanja = "klijent_" + nadimak + ".txt";
            if (File.Exists(putanja))
            {
                serveri.AddRange(File.ReadAllLines(putanja));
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

        private void Sacuvaj()
        {
            File.WriteAllLines(putanja, serveri);
        }
    }
}