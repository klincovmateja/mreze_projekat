using System.Collections.Generic;
using Zajednicko;
using System.Net.Sockets;

namespace Server
{
    public class PovezaniKlijent
    {
        public Socket Socket { get; }
        public string Nadimak { get; set; } = "";
        public string IzabraniServer { get; set; } = "";
        public string IzabraniKanal { get; set; } = "";
        public string PoslednjiIzlaz { get; set; } = "";
        public List<Kanal> ProcitaniKanali { get; } = new List<Kanal>();

        public PovezaniKlijent(Socket socket)
        {
            Socket = socket;
        }
    }
}