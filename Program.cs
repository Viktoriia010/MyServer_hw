using System.Text;

namespace Console_server_hw;

internal class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        MyServer socket = new MyServer();
        socket.Accept();
        Console.ReadLine();
    }
}
