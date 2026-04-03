using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace AsyncTCPClient
{

    class AsyncTcpClient
    {
        public static async Task Main()
        {
            using TcpClient client = new TcpClient();
            await client.ConnectAsync("127.0.0.1", 15000);

            // Create a NetworkStream
            using NetworkStream stream = client.GetStream();

            // Convert the output stream to a byte array so TCP/IP
            //   can use it
            string message = "127.0.0.1:14999:WORKSTATION:GETINFO|1";
            byte[] data = Encoding.UTF8.GetBytes(message);

            await stream.WriteAsync(data, 0, data.Length);
            Console.WriteLine("Message sent");

            // We need an input buffer.
            // Then we can read the data.
            byte[] buffer = new byte[1024];
            int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

            // The input data is in bytes so we must convert it to
            //    a string to use it.
            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Console.WriteLine($"Server replied: {response}");
        }
    }

}
