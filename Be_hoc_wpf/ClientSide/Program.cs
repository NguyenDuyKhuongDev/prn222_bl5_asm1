using ClientTcp;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("TCP Chat Client");
        Client client = new Client("127.0.0.1", 2000);
        client.Connect();
    }
}