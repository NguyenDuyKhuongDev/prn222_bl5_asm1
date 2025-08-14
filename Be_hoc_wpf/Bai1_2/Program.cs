using ServerTcp;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Tcp Chat Server");
        Server server = new Server(2000);
        server.Connect();
    }
}