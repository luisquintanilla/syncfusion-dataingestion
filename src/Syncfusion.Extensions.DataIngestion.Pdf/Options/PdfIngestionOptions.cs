namespace Syncfusion.Extensions.DataIngestion.Pdf.Options;

/// <summary>
/// Configuration options for PDF ingestion.
/// </summary>
public sealed class PdfIngestionOptions
{
    /// <summary>
    /// Gets or sets a value indicating whether to use layout-based text extraction.
    /// When true, preserves the spatial layout of text during extraction.
    /// Default is true.
    /// </summary>
    public bool UseLayoutExtraction { get; set; } = true;
}
