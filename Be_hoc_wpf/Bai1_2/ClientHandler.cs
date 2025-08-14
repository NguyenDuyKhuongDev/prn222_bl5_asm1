using Server.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ServerTcp
{
    public class ClientHandler
    {
        TcpClient _client;
        NetworkStream _stream;
        Server _server;

        public ClientHandler(TcpClient client, Server server)
        {
            _client = client;
            _stream = client.GetStream();
            _server = server;
        }

        public void HandlerClient()
        {
            try
            {
                byte[] buffer = new byte[1024];
                while (true)
                {
                    int bytesRead = _stream.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string msg = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    int number = int.Parse(msg);
                    if (number == 100)
                    {
                        for (int i = 1; i <= 100; i++)
                        {
                            msg = ResponseTypeNumber(i);
                        }

                    }
                    else
                    {
                        msg = ResponseTypeNumber(number);
                    }
                   
                    SendMessage("Msg from server: "+ msg);
                }

                //    _server.Broadcast(msg, this);

            }

            catch (Exception ex)
            {
                Console.WriteLine("Error when handling client: " + ex.Message);
            }
            finally
            {
                _server.RemoveClient(this);
                _client.Close();
            }
        }

        public void SendMessage(string msg)
        {
            byte[] data = Encoding.UTF8.GetBytes(msg);
            _stream.Write(data, 0, data.Length);
        }

        private String ResponseTypeNumber(int number)
        {
            String result = "";
            var isPerfect = CheckTypeUtil.IsPerfectNumber(number);
            var isSquare = CheckTypeUtil.IsSquareNumber(number);
            var isPrime = CheckTypeUtil.IsPrimeNumber(number);
            if (isPerfect) result += $"{number} is perfect number \n";
            if (isPrime) result += $"{number} is prime number\n";
            if (isSquare) result += $"{number} is Square number\n";
            if (!isSquare && !isPrime && !isPerfect) return $"{number}:is a common number \n";
            return result;
        }

    }
}
