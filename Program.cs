using OpenTelemetry.Logs;
using OpenTelemetry.Resources;

var builder = WebApplication.CreateBuilder(args);

// For instructional purposes only, disable the default .NET logging providers.
// We remove the console logging provider in this demo to use the verbose
// OpenTelemetry console exporter instead. For most development and production
// scenarios the default console provider works well and there is no need to
// clear these providers.
builder.Logging.ClearProviders();

// Add OpenTelemetry logging provider by calling the WithLogging extension.
builder.Services.AddOpenTelemetry()
    .ConfigureResource(r => r.AddService(builder.Environment.ApplicationName))
    .WithLogging(logging => logging
        /* Note: ConsoleExporter is used for demo purpose only. In production
           environment, ConsoleExporter should be replaced with other exporters
           (for example, OTLP Exporter). */
        .AddConsoleExporter());
        

var app = builder.Build();

app.MapGet("/", (ILogger<Program> logger) =>
{

    // Log the complex object
    var foodRecallNotice = new FoodRecallNotice
    {
        BrandName = "Contoso",
        ProductDescription = null,
        ProductType = "Food & Beverages",
        RecallReasonDescription = "due to a possible health risk from Listeria monocytogenes",
        CompanyName = "Contoso Fresh Vegetables, Inc.",
    };
    
    logger.FoodRecallNotice(foodRecallNotice);

    double val = 9.99;

    logger.FoodPriceChanged("artichoke", val);

    logger.LogInformation("This is an informational message with a value: {Value}", val);

    logger.LogError($"An error occurred while processing the food recall notice. {val}");

    return "Hello from OpenTelemetry Logs!";
});

app.Logger.StartingApp();

app.Run();

internal static partial class LoggerExtensions
{
    [LoggerMessage(LogLevel.Information, "Starting the app...")]
    public static partial void StartingApp(this ILogger logger);

    [LoggerMessage(LogLevel.Information, "Food `{name}` price changed to `{price}`.")]
    public static partial void FoodPriceChanged(this ILogger logger, string name, double price);

    [LoggerMessage(LogLevel.Critical)]
    public static partial void FoodRecallNotice(
        this ILogger logger,
        [LogProperties(OmitReferenceName = true, SkipNullProperties = true)] in FoodRecallNotice foodRecallNotice);
}
