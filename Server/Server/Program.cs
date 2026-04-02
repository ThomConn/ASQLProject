using Server;
using System.Configuration;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Threading.Tasks;
internal class Program
{
    private static async Task Main(string[] args)
    {
        Validation valid = new Validation();

        string ipAddress = valid.readAppSettings("IpAddr");
        string port = valid.readAppSettings("Port");

        if (ipAddress != "ERROR" && port != "ERROR")
        {

            TcpListener listener = new TcpListener(IPAddress.Parse(ipAddress),int.Parse(port));
            listener.Start();
            
            while (true)
            {
                TcpClient client = await listener.AcceptTcpClientAsync();
                
            }



        }
    } //END OF MAIN
}
/*
 * Psedo woodo
 * 
 * Load data into classes from db
 * 
 * listen for clients
 * parse client info
 * 
 * respond appropriately
 * 
 */