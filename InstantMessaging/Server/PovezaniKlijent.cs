using System.Net.Sockets;

namespace Server
{
    public class PovezaniKlijent
    {
        public Socket Socket { get; }
        public string Nadimak { get; set; } = "";

        public PovezaniKlijent(Socket socket)
        {
            Socket = socket;
        }
    }
}