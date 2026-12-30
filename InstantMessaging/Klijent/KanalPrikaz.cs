namespace Klijent
{
    public class KanalPrikaz
    {
        public string Naziv { get; }
        public int Neprocitano { get; set; }

        public KanalPrikaz(string stavka)
        {
            int razmak = stavka.IndexOf(' ');
            Neprocitano = int.Parse(stavka.Substring(0, razmak));
            Naziv = stavka.Substring(razmak + 1);
        }

        public override string ToString()
        {
            return Neprocitano == 0 ? Naziv : Naziv + " (" + Neprocitano + ")";
        }
    }
}