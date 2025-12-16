using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.DependencyInjection;
using Syncfusion.Extensions.DataIngestion.Pdf.Chunkers;
using Syncfusion.Extensions.DataIngestion.Pdf.Options;
using Syncfusion.Extensions.DataIngestion.Pdf.Readers;

namespace Syncfusion.Extensions.DataIngestion.Pdf;

/// <summary>
/// Extension methods for configuring Syncfusion PDF support in data ingestion pipelines.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds Syncfusion PDF document reading and chunking capabilities.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configureOptions">An optional action to configure PDF ingestion options.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddSyncfusionPdf(
        this IServiceCollection services,
        Action<PdfIngestionOptions>? configureOptions = null)
    {
        ArgumentNullException.ThrowIfNull(services);

        var options = new PdfIngestionOptions();
        configureOptions?.Invoke(options);

        services.AddSingleton(options);
        services.AddSingleton<IngestionDocumentReader, PdfIngestionDocumentReader>();
        services.AddSingleton<IngestionChunker<string>, PdfPageChunker>();

        return services;
    }
}
