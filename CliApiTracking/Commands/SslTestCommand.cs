using System.Net.Http.Headers;
using System.Security.Authentication;

namespace CliApiTracking.Commands;

public class SslTestCommand : BaseCommand
{
    public SslTestCommand() : base("ssl-test", "Shipment Event command")
    {
        SetAction(_ => ExecuteAsync());
    }

    private static async Task<int> ExecuteAsync()
    {
        Console.WriteLine("Shipment Event command start");
        System.Net.ServicePointManager.ServerCertificateValidationCallback += (s, cert, chain, sslPolicyErrors) => true;

#pragma warning disable SYSLIB0039
        var handler = new SocketsHttpHandler
        {
            SslOptions = new System.Net.Security.SslClientAuthenticationOptions
            {
                RemoteCertificateValidationCallback = (_, _, _, _) => true,
                EnabledSslProtocols = SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12 | SslProtocols.Tls13
            }
        };
#pragma warning restore SYSLIB0039
        var httpClient = new HttpClient(handler);
        httpClient.DefaultRequestHeaders.Clear();
        httpClient.DefaultRequestHeaders.ConnectionClose = true;
        httpClient.DefaultRequestHeaders.CacheControl = CacheControlHeaderValue.Parse("no-cache");

        var response = await httpClient.GetAsync("https://esb-uat-ws.dhl.com/soap");

        var responseContent = await response.Content.ReadAsStringAsync();
        Console.WriteLine("response: {0}", responseContent);

        Console.WriteLine("Shipment Event command complete");
        return 0;
    }
}