using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class ServerGreeting
{
    static void Main()
    {
        // умтанавливаем IP и порт
        IPAddress ip = IPAddress.Parse("127.0.0.1");
        int port = 8888;

        // TCP сокет
        TcpListener server = new TcpListener(ip, port);

        try
        {
            // запускаем сервер
            server.Start();
            Console.WriteLine($"Сервер запущен. Ожидание подключений...");

            // принимаем клиента
            TcpClient client = server.AcceptTcpClient();
            NetworkStream stream = client.GetStream();

            // IP клиента
            string clientIP = ((IPEndPoint)client.Client.RemoteEndPoint).Address.ToString();

            // читаем сообщение от клиента
            byte[] buffer = new byte[256];
            int bytes = stream.Read(buffer, 0, buffer.Length);
            string message = Encoding.UTF8.GetString(buffer, 0, bytes);

            // выводим полученное сообщение
            Console.WriteLine($"{DateTime.Now.ToString("HH:mm")} от [{clientIP}] получена строка: {message}");

            // отправляем ответ
            string response = "Привет, клиент!";
            byte[] responseData = Encoding.UTF8.GetBytes(response);
            stream.Write(responseData, 0, responseData.Length);
            Console.WriteLine($"Ответ отправлен: {response}");

            // закрываем соединение
            stream.Close();
            client.Close();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        finally
        {
            server.Stop();
            Console.WriteLine("Сервер остановлен.");
        }
        Console.ReadKey();
    }
}