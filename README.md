# Syncfusion.Pdf Integration for Microsoft.Extensions.DataIngestion

This project provides an MVP implementation that integrates the Syncfusion.Pdf library as a concrete document reader and chunking provider for Microsoft.Extensions.DataIngestion.

## Project Structure

```
├── src/
│   └── Syncfusion.Extensions.DataIngestion.Pdf/
│       ├── Options/
│       │   └── PdfIngestionOptions.cs
│       ├── Readers/
│       │   └── PdfIngestionDocumentReader.cs
│       ├── Chunkers/
│       │   └── PdfPageChunker.cs
│       └── ServiceCollectionExtensions.cs
├── samples/
│   └── PdfIngestionDemo.cs
└── docs/
    └── prd.org
```

## Features

- **Page-by-page text extraction** from PDF documents using Syncfusion.Pdf
- **Layout-based extraction** to preserve spatial text layout
- **Page-based chunking** - one chunk per PDF page
- **Clean integration** with Microsoft.Extensions.DataIngestion pipeline

## Building the Class Library

```bash
cd src/Syncfusion.Extensions.DataIngestion.Pdf
dotnet build
```

## Running the File-Based Demo

The `samples/PdfIngestionDemo.cs` is a file-based C# program that demonstrates PDF ingestion. It uses top-level statements and can be run directly without a project file.

### Prerequisites

- .NET 10 SDK
- A PDF file to test with

### Running the Demo

```bash
# Navigate to the samples directory
cd samples

# Run the demo with a PDF file
dotnet run PdfIngestionDemo.cs -- /path/to/your/document.pdf
```

### Example Output

```
Processing PDF: sample.pdf
============================================================
Document: sample.pdf
Sections: 5

Generated 5 chunks (one per page)

--- Chunk 1 ---
Page: 1
Content: Introduction

This document demonstrates PDF text extraction...

--- Chunk 2 ---
Page: 2
Content: Chapter 1

The following sections describe...

--- Chunk 3 ---
Page: 3
Content: Chapter 2

Additional content continues here...

... and 2 more chunks
============================================================
✓ PDF processing completed successfully!
```

## Using in Your Own Projects

### 1. Add Package Reference

```xml
<ItemGroup>
  <ProjectReference Include="path/to/Syncfusion.Extensions.DataIngestion.Pdf.csproj" />
</ItemGroup>
```

### 2. Basic Usage

```csharp
using Microsoft.Extensions.DataIngestion;
using Syncfusion.Extensions.DataIngestion.Pdf.Readers;
using Syncfusion.Extensions.DataIngestion.Pdf.Chunkers;
using Syncfusion.Extensions.DataIngestion.Pdf.Options;

// Create reader with options
var options = new PdfIngestionOptions
{
    UseLayoutExtraction = true
};
var reader = new PdfIngestionDocumentReader(options);

// Read PDF
using var stream = File.OpenRead("document.pdf");
var document = await reader.ReadAsync(stream, "document.pdf", "application/pdf");

// Create chunker
var chunker = new PdfPageChunker();

// Process into chunks
await foreach (var chunk in chunker.ProcessAsync(document))
{
    Console.WriteLine($"Page content: {chunk.Content}");
}
```

### 3. Using with IngestionPipeline

```csharp
using Microsoft.Extensions.DataIngestion;
using Syncfusion.Extensions.DataIngestion.Pdf.Readers;
using Syncfusion.Extensions.DataIngestion.Pdf.Chunkers;

var reader = new PdfIngestionDocumentReader();
var chunker = new PdfPageChunker();
var writer = /* your chunk writer */;

using var pipeline = new IngestionPipeline<string>(reader, chunker, writer);

await foreach (var result in pipeline.ProcessAsync(new DirectoryInfo("./pdfs"), "*.pdf"))
{
    Console.WriteLine($"Processed: {result.DocumentId}, Success: {result.Succeeded}");
}
```

### 4. Dependency Injection Setup

```csharp
using Microsoft.Extensions.DependencyInjection;
using Syncfusion.Extensions.DataIngestion.Pdf;

var services = new ServiceCollection();

services.AddSyncfusionPdf(options =>
{
    options.UseLayoutExtraction = true;
});

var serviceProvider = services.BuildServiceProvider();
```

## Configuration Options

### PdfIngestionOptions

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `UseLayoutExtraction` | `bool` | `true` | When true, preserves the spatial layout of text during extraction |

## Syncfusion License

**Important**: This library uses Syncfusion.Pdf, which requires a valid Syncfusion license. See [Syncfusion Licensing](https://help.syncfusion.com/common/essential-studio/licensing/overview) for details.

## Dependencies

- **Syncfusion.Pdf.NET** v32.1.19
- **Microsoft.Extensions.DataIngestion** v10.1.1-preview.1.25612.2
- **Microsoft.Extensions.DependencyInjection.Abstractions** v10.0.1

## Future Enhancements (Post-MVP)

- Paragraph or token-based chunkers
- OCR fallback for scanned PDFs
- Table and image extraction
- Semantic chunking strategies

## License

This project follows the license terms of its dependencies. Ensure you have appropriate licenses for Syncfusion products.

## References

- [Microsoft.Extensions.DataIngestion Documentation](https://learn.microsoft.com/en-us/dotnet/ai/conceptual/data-ingestion)
- [Syncfusion.Pdf API Reference](https://help.syncfusion.com/cr/document-processing/Syncfusion.Pdf.html)
- [Syncfusion Text Extraction Documentation](https://help.syncfusion.com/document-processing/pdf/pdf-library/net/working-with-text-extraction)
