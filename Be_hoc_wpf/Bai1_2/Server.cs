using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ServerTcp
{
    public class Server
    {
        private int _port;
        private TcpListener _listener;
        private List<ClientHandler> clients = new List<ClientHandler>();

        public Server(int port)
        {
            _port = port;
            _listener = new TcpListener(IPAddress.Any, _port);
        }

        public void Connect()
        {
            _listener.Start();
            Console.WriteLine($"Server is running in {_port}. . .");

            while (true)
            {
                TcpClient client = _listener.AcceptTcpClient();
                Console.WriteLine("Client connected from " + client.Client.RemoteEndPoint.ToString());

                ClientHandler handler = new ClientHandler(client, this);
                clients.Add(handler);
                Thread clientThread = new Thread(handler.HandlerClient);
                clientThread.Start();

            }

        }

        public void Broadcast(string message, ClientHandler sender)
        {
            foreach (var client in clients)
            {
                if (client != sender) client.SendMessage(message);
            }
        }

        public void RemoveClient(ClientHandler client)
        {
            clients.Remove(client);
        }


    }
}
