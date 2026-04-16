using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Console_server_hw;

internal class MyServer
{
    private const int _PORT = 49159;
    /*
        SOCKET – це логічне "гніздо", яке дозволяє двом програмам обмінюватися інформацією
        по мережі, не замислюючись про місцезнаходження.
        SOCKET – це комбінація IP-адреси та номера порту.

        Internet Protocol (IP) – широко використовуваний протокол у локальних і глобальних мережах.
        Цей протокол не гарантує доставку даних, тому для надійної передачі використовують TCP або UDP.

        Transmission Control Protocol (TCP) встановлює з’єднання та забезпечує
        безпомилкову передачу даних між комп’ютерами.

        User Datagram Protocol (UDP) працює без встановлення з’єднання,
        не гарантує надійності, але дозволяє передавати дані багатьом адресатам одночасно.
        TCP та UDP працюють поверх IP, тому кажуть TCP/IP або UDP/IP.
        */

    // Обслуговування чергового запиту будемо виконувати в окремому потоці
    private async void Receive(Socket handler)
    {
        await Task.Run(() =>
        {
            try
            {
                string client = null;
                string data = null;
                byte[] bytes = new byte[1024];

                // Отримаємо від клієнта DNS-ім’я хоста.
                // Метод Receive отримує дані з сокета та заповнює масив байтів
                int bytesRec = handler.Receive(bytes);// Повертає фактичну кількість отриманих байтів
                client = Encoding.Default.GetString(bytes, 0, bytesRec);// Конвертуємо масив байтів у рядок
                client += "(" + handler.RemoteEndPoint.ToString() + ")";

                Random rand = new Random();

                int num = rand.Next(1,51);

                while (true)
                {
                    bytesRec = handler.Receive(bytes);// Отримуємо дані від клієнта. Потік блокується, якщо даних немає
                    if (bytesRec == 0)
                    {
                        handler.Shutdown(SocketShutdown.Both);// Блокуємо передачу та отримання даних
                        handler.Close();// Закриваємо сокет
                        return;
                    }

                    data = Encoding.Default.GetString(bytes, 0, bytesRec);// Конвертуємо масив байтів у рядок


                    Console.WriteLine(client);
                    Console.WriteLine(data);
                    // Якщо клієнт надіслав команду <end>, закінчуємо обробку
                    if (data.IndexOf("<end>") > -1)
                        break;

                    int clientNum = int.Parse(data);

                    if (num == clientNum)
                    {
                        string reply = "Вірно!!!";
                        byte[] msgToClient = Encoding.Default.GetBytes(reply);// Конвертуємо рядок у масив байтів
                        handler.Send(msgToClient); // Відправляємо повідомлення клієнту
                        break;
                    }
                    else if (num > clientNum)
                    {
                        string reply = "Більше";
                        byte[] msgToClient = Encoding.Default.GetBytes(reply);// Конвертуємо рядок у масив байтів
                        handler.Send(msgToClient); // Відправляємо повідомлення клієнту
                    }
                    else if (num < clientNum)
                    {
                        string reply = "Менше";
                        byte[] msgToClient = Encoding.Default.GetBytes(reply);// Конвертуємо рядок у масив байтів
                        handler.Send(msgToClient); // Відправляємо повідомлення клієнту
                    }

                }

                string theReply = "Я завершу обробку повідомлень";
                byte[] msg = Encoding.Default.GetBytes(theReply);// Конвертуємо рядок у масив байтів
                handler.Send(msg); // Відправляємо повідомлення клієнту
                handler.Shutdown(SocketShutdown.Both);// Блокуємо передачу та отримання
                handler.Close();// Закриваємо сокет
            }
            catch (Exception ex)
            {
                Console.WriteLine("Сервер: " + ex.Message);
                handler.Shutdown(SocketShutdown.Both);
                handler.Close();
            }
        });
    }


    public async void Accept()
    {
        await Task.Run(() =>
        {
            try
            {
                IPEndPoint ipEndPoint = new IPEndPoint(
                    IPAddress.Any,
                    _PORT
                );

                Socket sListener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                sListener.Bind(ipEndPoint);

                sListener.Listen(10);


                while (true)
                {
                    Socket handler = sListener.Accept();

                    Receive(handler);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Сервер: " + ex.Message);
            }
        });
    }

}
