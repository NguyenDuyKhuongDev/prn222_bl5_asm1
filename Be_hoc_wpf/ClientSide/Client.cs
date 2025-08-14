using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ClientTcp
{
    public class Client
    {
        private TcpClient client;
        private NetworkStream stream;
        private string _server_ip;
        private int _port;
        public Client(String server_ip, int server_port)
        {
            _server_ip = server_ip;
            _port = server_port;
        }

        public void Connect()
        {
            try
            {
                client = new TcpClient(_server_ip, _port);
                stream = client.GetStream();
                Console.WriteLine("Server Connected");

                Thread receiveThread = new Thread(ReceiveMessage);
                receiveThread.Start();

                while (true)
                {
                    string message = Console.ReadLine();
                    if (String.IsNullOrEmpty(message)) continue;
                    if (!int.TryParse(message, out int number))
                    {
                        Console.WriteLine("You must enter a number: ");
                        continue;
                    }

                    if (number<= 0) { 
                    Console.WriteLine("You must enter a positive number: ");
                        continue;
                    }

                    byte[] messageBytes = Encoding.UTF8.GetBytes(message);
                    stream.Write(messageBytes, 0, messageBytes.Length);
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error connecting to server: " + ex.Message);
            }
        }

        private void ReceiveMessage()
        {
            try
            {
                byte[] buffer = new byte[1024];
                while (true)
                {
                    int bytesRead = stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    Console.WriteLine("Message received from server: " + message);



                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error receiving message: " + ex.Message);
            }
        }


    }
}
