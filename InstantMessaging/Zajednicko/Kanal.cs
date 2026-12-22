using System;
using System.Collections.Generic;

namespace Zajednicko
{
    [Serializable]
    public class Kanal
    {
        public string Naziv {  get; set; }
        public List<Poruka> Poruke { get; set; }

        public Kanal(string naziv)
        {
            Naziv = naziv;
            Poruke = new List<Poruka>();
        }
    }
}
