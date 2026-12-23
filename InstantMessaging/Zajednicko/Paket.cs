using System;
using System.Collections.Generic;

namespace Zajednicko
{
    [Serializable]
    public class Paket
    {
        public TipPaketa Tip { get; set; }
        public string Tekst { get; set; }
        public List<string> Stavke { get; set; }

        public Paket(TipPaketa tip, string tekst)
        {
            Tip = tip;
            Tekst = tekst;
            Stavke = new List<string>();
        }

        public Paket(TipPaketa tip, List<string> stavke)
        {
            Tip = tip;
            Tekst = "";
            Stavke = stavke;
        }
    }
}