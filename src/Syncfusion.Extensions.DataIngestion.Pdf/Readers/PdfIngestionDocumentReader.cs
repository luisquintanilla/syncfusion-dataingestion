using Microsoft.Extensions.DataIngestion;
using Syncfusion.Extensions.DataIngestion.Pdf.Options;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Parsing;

namespace Syncfusion.Extensions.DataIngestion.Pdf.Readers;

/// <summary>
/// An <see cref="IngestionDocumentReader"/> that reads PDF documents using Syncfusion.Pdf.
/// </summary>
public sealed class PdfIngestionDocumentReader : IngestionDocumentReader
{
    private readonly PdfIngestionOptions _options;

    /// <summary>
    /// Initializes a new instance of the <see cref="PdfIngestionDocumentReader"/> class.
    /// </summary>
    /// <param name="options">The PDF ingestion options.</param>
    public PdfIngestionDocumentReader(PdfIngestionOptions? options = null)
    {
        _options = options ?? new PdfIngestionOptions();
    }

    /// <summary>
    /// Reads a PDF document from a stream and converts it to an <see cref="IngestionDocument"/>.
    /// </summary>
    /// <param name="stream">The stream containing the PDF data.</param>
    /// <param name="name">The name of the document.</param>
    /// <param name="mediaType">The media type of the document.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>An <see cref="IngestionDocument"/> containing the extracted text and metadata.</returns>
    public override Task<IngestionDocument> ReadAsync(
        Stream stream,
        string name,
        string? mediaType,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        return Task.Run(() =>
        {
            using var pdfDocument = new PdfLoadedDocument(stream);
            
            var document = new IngestionDocument(name);

            // Extract text page by page
            for (int i = 0; i < pdfDocument.Pages.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var page = pdfDocument.Pages[i] as PdfLoadedPage;
                if (page is null)
                {
                    continue;
                }

                // Extract text with layout preservation if enabled
                var pageText = page.ExtractText(_options.UseLayoutExtraction);

                var section = new IngestionDocumentSection
                {
                    PageNumber = i + 1
                };

                // Add page text as a paragraph element
                if (!string.IsNullOrWhiteSpace(pageText))
                {
                    section.Elements.Add(new IngestionDocumentParagraph(pageText));
                }

                document.Sections.Add(section);
            }

            return document;
        }, cancellationToken);
    }
}
