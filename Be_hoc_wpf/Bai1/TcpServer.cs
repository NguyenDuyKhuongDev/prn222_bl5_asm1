using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Bai1
{
    public class TcpServer
    {
        static void Main()
        {
            TcpListener server = new TcpListener(IPAddress.Any, 2000);
            server.Start();
            Console.WriteLine("Server is listening on port 2000 ");

            TcpClient client = server.AcceptTcpClient();
            Console.WriteLine("Client connected");

            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[1024];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine("Message received from client: " + message);

            string response = "Server received message:" + message;
            byte[] responseBytes = Encoding.UTF8.GetBytes(response);
            stream.Write(responseBytes, 0, responseBytes.Length);

            client.Close();
            server.Stop();


        }
    }
}
