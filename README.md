# Syncfusion.Pdf Integration for Microsoft.Extensions.DataIngestion

[![Open in GitHub Codespaces](https://github.com/codespaces/badge.svg)](https://codespaces.new/luisquintanilla/syncfusion-datagingestion)

[![Open in Dev Containers](https://img.shields.io/static/v1?style=for-the-badge&label=Dev%20Containers&message=Open&color=blue&logo=visualstudiocode)](https://vscode.dev/redirect?url=vscode://ms-vscode-remote.remote-containers/cloneInVolume?url=https://github.com/luisquintanilla/syncfusion-datagingestion)

A .NET 10 [file-based program](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/tutorials/file-based-programs) demonstrating an end-to-end Retrieval-Augmented Generation (RAG) pipeline that integrates Syncfusion.Pdf with Microsoft.Extensions.DataIngestion.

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

- **Document Reading**: PDF text extraction using Syncfusion.Pdf with layout-based extraction
- **Semantic Chunking**: Intelligently splits documents using embedding-based semantic similarity
- **AI-Powered Enrichment**: Generates AI summaries for each chunk using GPT-4o
- **Vector Storage**: SQLite-based vector database for efficient similarity search
- **Interactive Q&A**: Query the ingested PDF documents using natural language
- **Clean integration** with Microsoft.Extensions.DataIngestion pipeline

## Building the Class Library

```bash
cd src/Syncfusion.Extensions.DataIngestion.Pdf
dotnet build
```

## Setup

### Option 1: GitHub Codespaces (Recommended)

Click the "Open in GitHub Codespaces" badge above to open this project in a pre-configured development environment with all dependencies installed.

### Option 2: Local Setup

1. **Prerequisites**:
   - [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
   - GitHub Personal Access Token (for accessing GitHub Models)
   - Valid Syncfusion license (see [Syncfusion Licensing](https://help.syncfusion.com/common/essential-studio/licensing/overview))

2. **Set the GitHub Token Environment Variable**:
   ```bash
   export GITHUB_TOKEN="your_github_token_here"
   ```

3. **Add Your PDF Documents**:
   Place PDF files in the `samples/` directory or specify a path when running the demo.

## Running the Application

```bash
cd samples
dotnet run PdfIngestionDemo.cs -- Example_Emergency_Survival_Kit.pdf
```

> **Note**: As a [file-based program](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/tutorials/file-based-programs), this application doesn't require a project file. Dependencies are specified directly in the source file using `#:package` directives and are automatically resolved at runtime.

The application will:
1. Extract text from the PDF using Syncfusion.Pdf
2. Chunk content using semantic similarity
3. Generate AI summaries for each chunk
4. Store embeddings in SQLite vector database
5. Enter interactive mode for querying

### Example Output

```
Processing PDF: Example_Emergency_Survival_Kit.pdf
============================================================
Starting ingestion pipeline...

✓ Completed processing 'Example_Emergency_Survival_Kit.pdf'. Succeeded: True

============================================================
✓ Pipeline completed! Data ingested into vector store.
============================================================

You can now search the ingested PDF content.

Enter your question (or 'exit' to quit): What should I include in an emergency kit?
Searching...

Result 1:
  Score: 0.8542
  Content: Essential items for an emergency survival kit include...

Result 2:
  Score: 0.7891
  Content: Additional supplies recommended for preparedness...
```

## Architecture

### Pipeline Components

```
PDF Files → PDF Reader → Semantic Chunker → Summary Enricher → Vector Store
```

1. **PdfIngestionDocumentReader**: Extracts text from PDFs using Syncfusion.Pdf with layout preservation
2. **SemanticSimilarityChunker**: Splits text into token chunks using embedding-based semantic boundaries
3. **SummaryEnricher**: Generates AI-powered summaries for each chunk
4. **VectorStoreWriter**: Stores chunks with embeddings in SQLite

### AI Models Used

- **Chat Model**: `gpt-4o` (via GitHub Models)
- **Embedding Model**: `text-embedding-3-small` (1536 dimensions)
- **Tokenizer**: Tiktoken (GPT-4 encoding)

## Using in Your Own Projects

### 1. Add Package Reference

```xml
<ItemGroup>
  <ProjectReference Include="path/to/Syncfusion.Extensions.DataIngestion.Pdf.csproj" />
</ItemGroup>
```

### 2. Basic Usage with Full Pipeline

```csharp
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.DataIngestion.Chunkers;
using Microsoft.ML.Tokenizers;
using Microsoft.SemanticKernel.Connectors.SqliteVec;
using Syncfusion.Extensions.DataIngestion.Pdf.Readers;
using Syncfusion.Extensions.DataIngestion.Pdf.Options;

// Configure PDF reader
var pdfOptions = new PdfIngestionOptions { UseLayoutExtraction = true };
var reader = new PdfIngestionDocumentReader(pdfOptions);

// Configure semantic chunker
var chunkerOptions = new IngestionChunkerOptions(TiktokenTokenizer.CreateForModel("gpt-4"))
{
    MaxTokensPerChunk = 2000,
    OverlapTokens = 100
};
var chunker = new SemanticSimilarityChunker(embeddingGenerator, chunkerOptions);

// Configure enrichers
var summaryEnricher = new SummaryEnricher(new EnricherOptions(chatClient));

// Configure vector store
using var vectorStore = new SqliteVectorStore("Data Source=vectors.db;Pooling=false",
    new() { EmbeddingGenerator = embeddingGenerator });
using var writer = new VectorStoreWriter<string>(vectorStore, 1536, 
    new VectorStoreWriterOptions { CollectionName = "pdf_data" });

// Create and run pipeline
using var pipeline = new IngestionPipeline<string>(reader, chunker, writer)
{
    ChunkProcessors = { summaryEnricher }
};

await foreach (var result in pipeline.ProcessAsync(new[] { new FileInfo("document.pdf") }))
{
    Console.WriteLine($"Processed: {result.DocumentId}, Success: {result.Succeeded}");
}
```

### 3. Dependency Injection Setup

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

## Configuration

### PdfIngestionOptions

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `UseLayoutExtraction` | `bool` | `true` | When true, preserves the spatial layout of text during extraction |

### Chunking Options
- **MaxTokensPerChunk**: 2000 tokens
- **OverlapTokens**: 100 (overlap between chunks for better context)

### Search Results
- **Top K**: 3 (returns top 3 most relevant chunks)

### Vector Store
- **Database**: `vectors.db` (SQLite)
- **Collection**: `pdf_data`
- **Embedding Dimensions**: 1536

## Customization

### Adjust Chunk Size
```csharp
IngestionChunkerOptions chunkerOptions = new(TiktokenTokenizer.CreateForModel("gpt-4"))
{
    MaxTokensPerChunk = 1000,  // Smaller chunks
    OverlapTokens = 50         // Less overlap
};
```

### Change Search Results Count
```csharp
await foreach (var result in collection.SearchAsync(searchValue, top: 5))
{
    // Process top 5 results instead of 3
}
```

### Disable Summary Enrichment
```csharp
// Simply don't add the SummaryEnricher to ChunkProcessors
using var pipeline = new IngestionPipeline<string>(reader, chunker, writer);
// No ChunkProcessors assigned
```

## Syncfusion License

**Important**: This library uses Syncfusion.Pdf, which requires a valid Syncfusion license. See [Syncfusion Licensing](https://help.syncfusion.com/common/essential-studio/licensing/overview) for details.

## Project Structure

```
syncfusion-datagingestion/
├── .devcontainer/                    # Dev Container configuration
│   └── devcontainer.json
├── src/
│   └── Syncfusion.Extensions.DataIngestion.Pdf/
│       ├── Options/
│       │   └── PdfIngestionOptions.cs
│       ├── Readers/
│       │   └── PdfIngestionDocumentReader.cs
│       ├── Chunkers/
│       │   └── PdfPageChunker.cs
│       ├── ServiceCollectionExtensions.cs
│       └── Syncfusion.Extensions.DataIngestion.Pdf.csproj
├── samples/
│   ├── PdfIngestionDemo.cs          # File-based demo program
│   └── vectors.db                   # Generated SQLite vector database
└── docs/
    └── prd.org                      # Product requirements document
```

## Dependencies

Dependencies are declared using `#:package` directives in `PdfIngestionDemo.cs`:

- **Syncfusion.Pdf.NET** v32.1.19
- **Microsoft.Extensions.DataIngestion** v10.1.1-preview.1.25612.2
- **Microsoft.Extensions.AI.OpenAI** v10.0.1-preview.1.25571.5
- **Microsoft.SemanticKernel.Connectors.SqliteVec** v1.68.0-preview
- **Microsoft.Extensions.Logging.Console** v10.0.0
- **Microsoft.ML.Tokenizers.Data.Cl100kBase** v2.0.0

## Troubleshooting

**Issue**: `GITHUB_TOKEN` not found
- **Solution**: Ensure the environment variable is set: `export GITHUB_TOKEN=your_token_here`

**Issue**: Database locked errors
- **Solution**: The SQLite connection uses `Pooling=false` to prevent this. Ensure only one instance is running.

**Issue**: Model not found
- **Solution**: Verify your GitHub token has access to GitHub Models

**Issue**: Syncfusion license error
- **Solution**: Ensure you have a valid Syncfusion license configured. See [Syncfusion Licensing](https://help.syncfusion.com/common/essential-studio/licensing/overview)

## Future Enhancements (Post-MVP)

- OCR fallback for scanned PDFs
- Table and image extraction
- Advanced semantic chunking strategies
- Multi-modal embedding support

## License

This project follows the license terms of its dependencies. Ensure you have appropriate licenses for Syncfusion products.

## References

- [Microsoft.Extensions.DataIngestion Documentation](https://learn.microsoft.com/en-us/dotnet/ai/conceptual/data-ingestion)
- [Syncfusion.Pdf API Reference](https://help.syncfusion.com/cr/document-processing/Syncfusion.Pdf.html)
- [Syncfusion Text Extraction Documentation](https://help.syncfusion.com/document-processing/pdf/pdf-library/net/working-with-text-extraction)
