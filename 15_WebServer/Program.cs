using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Program
{
    static void Main()
    {
        int port = 8080;
        TcpListener listener = null;

        try
        {
            listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            Console.WriteLine($"Web server running on port {port}...");

            while (true)
            {
                // クライアント接続を待機
                using (TcpClient client = listener.AcceptTcpClient())
                using (NetworkStream stream = client.GetStream())
                {
                    // 最小構成なのでリクエストは読まない
                    string body = "Hello from persistent C# server\n";
                    string response = $"HTTP/1.1 200 OK\r\n" +
                                      $"Content-Type: text/plain\r\n" +
                                      $"Content-Length: {Encoding.UTF8.GetByteCount(body)}\r\n" +
                                      $"\r\n" +
                                      $"{body}";

                    byte[] responseBytes = Encoding.UTF8.GetBytes(response);
                    stream.Write(responseBytes, 0, responseBytes.Length);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            listener?.Stop();
        }
    }
}
