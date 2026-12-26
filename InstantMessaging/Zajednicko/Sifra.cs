using System.Text;

namespace Zajednicko
{
    public static class Sifra
    {
        private const string ALFABET = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        public static string Sifruj(string tekst, string kanal, string nadimak)
        {
            return Zameni(tekst, ALFABET, NapraviAlfabet(kanal + nadimak));
        }

        public static string Desifruj(string tekst, string kanal, string nadimak)
        {
            return Zameni(tekst, NapraviAlfabet(kanal + nadimak), ALFABET);
        }

        private static string NapraviAlfabet(string kljuc)
        {
            string noviAlfabet = "";
            foreach (char slovo in kljuc.ToUpperInvariant() + ALFABET)
            {
                if (ALFABET.IndexOf(slovo) >= 0 && noviAlfabet.IndexOf(slovo) < 0)
                {
                    noviAlfabet += slovo;
                }
            }
            return noviAlfabet;
        }

        private static string Zameni(string tekst, string izAlfabeta, string uAlfabet)
        {
            StringBuilder rezultat = new StringBuilder();
            foreach (char znak in tekst)
            {
                int pozicija = izAlfabeta.IndexOf(char.ToUpperInvariant(znak));
                if (pozicija < 0)
                {
                    rezultat.Append(znak); 
                }
                else if (char.IsLower(znak))
                {
                    rezultat.Append(char.ToLowerInvariant(uAlfabet[pozicija]));
                }
                else
                {
                    rezultat.Append(uAlfabet[pozicija]);
                }
            }
            return rezultat.ToString();
        }
    }
}