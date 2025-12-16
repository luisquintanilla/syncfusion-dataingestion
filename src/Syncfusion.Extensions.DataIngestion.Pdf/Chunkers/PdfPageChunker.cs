using Microsoft.Extensions.DataIngestion;

namespace Syncfusion.Extensions.DataIngestion.Pdf.Chunkers;

/// <summary>
/// A page-based chunker that produces one chunk per PDF page.
/// This is the MVP chunking strategy that preserves PDF's native page structure.
/// </summary>
public sealed class PdfPageChunker : IngestionChunker<string>
{
    /// <summary>
    /// Processes an ingestion document and produces chunks based on page boundaries.
    /// </summary>
    /// <param name="document">The document to chunk.</param>
    /// <param name="cancellationToken">A cancellation token to cancel the operation.</param>
    /// <returns>An async enumerable of chunks, one per page.</returns>
    public override async IAsyncEnumerable<IngestionChunk<string>> ProcessAsync(
        IngestionDocument document,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);

        foreach (var section in document.Sections)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var sectionText = section.GetMarkdown();
            
            // Skip empty pages
            if (string.IsNullOrWhiteSpace(sectionText))
            {
                continue;
            }
            
            var chunk = new IngestionChunk<string>(sectionText, document);

            yield return chunk;

            await Task.Yield(); // Allow async processing
        }
    }
}
