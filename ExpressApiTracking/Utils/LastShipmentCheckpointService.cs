using System.Net.Http.Headers;
using System.Reflection;
using ExpressApiTracking.Data;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Text;
using System.Xml.Linq;

namespace ExpressApiTracking.Utils;

public sealed class LastShipmentCheckpointService(
    IHttpClientFactory httpClientFactory,
    IParameterService parameterService)
    : ILastShipmentCheckpointService
{
    private bool _disposed;
    private string? _url;
    private string? _user;
    private string? _password;
    private readonly string _xmlRequest = GetXmlContent();
    private List<string> _activeCheckpoints = [];

    public async Task Initialize(ApplicationDbContext? dbContext = null)
    {
        ObjectDisposedException.ThrowIf(_disposed, nameof(LastShipmentCheckpointService));

        var parameters = await parameterService.GetEsbConfig();
        _url = parameters["url"] + "/soap";
        _user = parameters["user"];
        _password = parameters["password"];

        Log.Information("Esb url: {url}", _url);

        if (dbContext == null) return;

        var checkpointStatuses = await dbContext.CheckpointStatuses
            .AsNoTracking().ToListAsync();

        foreach (var checkpointStatus in checkpointStatuses)
            _activeCheckpoints.AddRange(checkpointStatus.Checkpoints);
    }

    public async Task<LastCheckpointResponse> GetLastShipmentStatus(string shipmentTrackingNumber)
    {
        ObjectDisposedException.ThrowIf(_disposed, nameof(LastShipmentCheckpointService));

        var response = new LastCheckpointResponse();
        HttpClient? httpClient = null;
        try
        {
            var auth = $"{_user}:{_password}";
            var base64EncodedAuth = Convert.ToBase64String(Encoding.ASCII.GetBytes(auth));

            httpClient = httpClientFactory.CreateClient("EsbClient");
            httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", base64EncodedAuth);

            using var request = new HttpRequestMessage(HttpMethod.Post, _url);
            var xmlRequest = _xmlRequest.Replace("{{ShpId}}", shipmentTrackingNumber);
            request.Content = new StringContent(xmlRequest, Encoding.UTF8, "text/xml");

            var count = 0;
            HttpResponseMessage? esbResponse = null;
            string? responseContent;

            do
            {
                try
                {
                    esbResponse = await httpClient.SendAsync(request);
                    responseContent = await esbResponse.Content.ReadAsStringAsync();
                    response.Response = responseContent;

                    if (!esbResponse.IsSuccessStatusCode || responseContent.Contains("429-Too Many Requests"))
                    {
                        await Task.Delay(250);
                    }
                    else
                        break;
                }
                finally
                {
                    esbResponse?.Dispose();
                }

                count++;
            } while (count < 10);

            Log.Information("Shipment {shipmentTrackingNumber} response: {response}",
                shipmentTrackingNumber, responseContent);

            XDocument xmlResponse;
            try
            {
                xmlResponse = XDocument.Parse(responseContent);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error while parsing response");
                response.Message = "Error while parsing response";
                return response;
            }

            XNamespace soapEnv = "http://schemas.xmlsoap.org/soap/envelope/";
            XNamespace eve = "EventService.SOAP.EventRead";
            XNamespace ns18 = "http://www.dhl.com/Express/CM/GenericEventRspMsg/v1";

            var evtNodes = xmlResponse
                .Element(soapEnv + "Envelope")
                ?.Element(soapEnv + "Body")
                ?.Element(eve + "eventReadResp")
                ?.Element(ns18 + "EvtRspMsg")
                ?.Element("Bd")
                ?.Elements("BOEvt")
                .Elements("Evt")
                .ToList();

            var lastCheckpoint = DateTime.Now.AddDays(-100);

            foreach (var evtNode in evtNodes ?? [])
            {
                var checkpoint = evtNode.Element("TyCd")?.Value ?? "";
                if (_activeCheckpoints.Count > 0 && !_activeCheckpoints.Contains(checkpoint)) continue;

                var datetime = evtNode.Element("SDtm")?.Value;
                DateTime.TryParse(datetime, out var date);

                if (date <= lastCheckpoint) continue;
                lastCheckpoint = date;
                response.Checkpoint = checkpoint;
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Error while getting last shipment status");
            response.Message = ex.Message;
        }
        finally
        {
            httpClient?.Dispose();
        }

        return response;
    }

    private static string GetXmlContent()
    {
        var assembly = Assembly.GetExecutingAssembly();
        const string resourceName = "ExpressApiTracking.Resources.EsbEventRead.xml";

        using var stream = assembly.GetManifestResourceStream(resourceName);
        if (stream == null) throw new Exception("Resource not found");
        using var reader = new StreamReader(stream);

        var xml = reader.ReadToEnd();
        return xml;
    }

    private void Dispose(bool disposing)
    {
        if (_disposed) return;

        if (disposing)
        {
            _activeCheckpoints.Clear();
            _url = null;
            _user = null;
            _password = null;
        }

        _disposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~LastShipmentCheckpointService()
    {
        Dispose(false);
    }
}