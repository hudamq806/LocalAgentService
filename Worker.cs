using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.SignalR.Client;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private HubConnection? _connection;
    private readonly IConfiguration _configuration;

    public Worker(ILogger<Worker> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        string machineName = Environment.MachineName;

        // قراءة الرابط من appsettings.json
        string serverBaseUrl = _configuration["Server:BaseUrl"];
        if (string.IsNullOrEmpty(serverBaseUrl))
            throw new Exception("Server base URL is not configured in appsettings.json");

        _connection = new HubConnectionBuilder()
            .WithUrl($"{serverBaseUrl.TrimEnd('/')}/hubs/localagent?machine={machineName}", options =>
            {
                options.HttpMessageHandlerFactory = (message) =>
                {
                    if (message is HttpClientHandler clientHandler)
                        clientHandler.ServerCertificateCustomValidationCallback +=
                            (sender, cert, chain, sslPolicyErrors) => true; // لتجاوز مشاكل SSL للتجارب
                    return message;
                };
            })
            .WithAutomaticReconnect()
            .Build();

        _connection.ServerTimeout = TimeSpan.FromMinutes(2);

        // استقبال الطلب من Cloud
        _connection.On<StartScanRequestDto>("PerformScan", async (request) =>
        {
            _logger.LogInformation($"Received scan command for RefId {request.RefId}");

            // تنفيذ المسح
            string base64Image = PerformScan();

            var scanResult = new ScanResultDto
            {
                MachineName = Environment.MachineName,
                Base64Image = base64Image,
                FileName = request.FileName,
                Description = request.Description,
                RefId = request.RefId,
                AttachmentType = request.AttachmentType,
                Token = request.Token // تمرير التوكن
            };


            // إرسال النتائج إلى Cloud مع التوكن
            await _connection.InvokeAsync("SendScanResult", scanResult);
            _logger.LogInformation("Scan result sent to cloud.");
        });


        _logger.LogInformation("Connecting to cloud...");
        await _connection.StartAsync(stoppingToken);
        _logger.LogInformation("Connected to cloud.");

        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    string PerformScan()
    {
        byte[] bytes = File.ReadAllBytes("test.jpg"); // ضع مسار الصورة الفعلي
        return Convert.ToBase64String(bytes);
    }
}
