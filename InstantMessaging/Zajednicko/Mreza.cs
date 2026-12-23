using System;
using System.IO;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;

namespace Zajednicko
{
    public static class Mreza
    {
        public const int UDP_PORT = 15000;
        public const int TCP_PORT = 15001;

        private const int CEKANJE = 100 * 1000; 

        public static void Posalji(Socket socket, Paket paket)
        {
            byte[] podaci;
            using (MemoryStream ms = new MemoryStream())
            {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(ms, paket);
                podaci = ms.ToArray();
            }

            PosaljiSve(socket, BitConverter.GetBytes(podaci.Length));
            PosaljiSve(socket, podaci);
        }

        public static Paket Primi(Socket socket)
        {
            int duzina = BitConverter.ToInt32(PrimiSve(socket, 4), 0);
            byte[] podaci = PrimiSve(socket, duzina);

            using (MemoryStream ms = new MemoryStream(podaci))
            {
                BinaryFormatter bf = new BinaryFormatter();
                return (Paket)bf.Deserialize(ms);
            }
        }

        private static void PosaljiSve(Socket socket, byte[] podaci)
        {
            int poslato = 0;
            while (poslato < podaci.Length)
            {
                try
                {
                    poslato += socket.Send(podaci, poslato, podaci.Length - poslato, SocketFlags.None);
                }
                catch (SocketException ex) when (ex.SocketErrorCode == SocketError.WouldBlock)
                {
                    socket.Poll(CEKANJE, SelectMode.SelectWrite);
                }
            }
        }

        private static byte[] PrimiSve(Socket socket, int duzina)
        {
            byte[] podaci = new byte[duzina];
            int primljeno = 0;
            while (primljeno < duzina)
            {
                try
                {
                    int brojBajtova = socket.Receive(podaci, primljeno, duzina - primljeno, SocketFlags.None);
                    if (brojBajtova == 0)
                    {
                        // druga strana je zatvorila vezu
                        throw new SocketException((int)SocketError.ConnectionReset);
                    }
                    primljeno += brojBajtova;
                }
                catch (SocketException ex) when (ex.SocketErrorCode == SocketError.WouldBlock)
                {
                    socket.Poll(CEKANJE, SelectMode.SelectRead);
                }
            }
            return podaci;
        }
    }
}