#!/usr/bin/env dotnet run

#:project ../src/Syncfusion.Extensions.DataIngestion.Pdf
#:package Microsoft.Extensions.DataIngestion@10.1.1-preview.1.25612.2
#:package Syncfusion.Pdf.NET@32.1.19
#:package Microsoft.Extensions.AI.OpenAI@10.0.1-preview.1.25571.5
#:package Microsoft.SemanticKernel.Connectors.SqliteVec@1.68.0-preview
#:package Microsoft.Extensions.Logging.Console@10.0.0
#:package Microsoft.ML.Tokenizers.Data.Cl100kBase@2.0.0

// File-based C# program demonstrating full E2E Syncfusion PDF ingestion with embeddings and vector store

using System.ClientModel;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DataIngestion;
using Microsoft.Extensions.DataIngestion.Chunkers;
using Microsoft.Extensions.Logging;
using Microsoft.ML.Tokenizers;
using Microsoft.SemanticKernel.Connectors.SqliteVec;
using OpenAI;
using Syncfusion.Extensions.DataIngestion.Pdf.Readers;
using Syncfusion.Extensions.DataIngestion.Pdf.Options;

// Check if a PDF file path was provided
if (args.Length == 0)
{
    Console.WriteLine("Usage: dotnet run PdfIngestionDemo.cs -- <path-to-pdf-file>");
    Console.WriteLine("Example: dotnet run PdfIngestionDemo.cs -- sample.pdf");
    return 1;
}

string pdfPath = args[0];

if (!File.Exists(pdfPath))
{
    Console.Error.WriteLine($"Error: File '{pdfPath}' not found.");
    return 1;
}

// Get GitHub token for authentication
string? githubToken = Environment.GetEnvironmentVariable("GITHUB_TOKEN");
if (string.IsNullOrEmpty(githubToken))
{
    Console.Error.WriteLine("Error: GITHUB_TOKEN environment variable not set.");
    Console.WriteLine("Please set it with: export GITHUB_TOKEN=your_token_here");
    return 1;
}

Console.WriteLine($"Processing PDF: {pdfPath}");
Console.WriteLine(new string('=', 60));

try
{
    // Configure logging
    using ILoggerFactory loggerFactory = LoggerFactory.Create(builder => 
        builder.AddSimpleConsole().SetMinimumLevel(LogLevel.Information));

    // Configure OpenAI client for GitHub Models
    OpenAIClient openAIClient = new(
        new ApiKeyCredential(githubToken),
        new OpenAIClientOptions { Endpoint = new Uri("https://models.github.ai/inference") });

    // Configure chat client for enrichment
    IChatClient chatClient = openAIClient.GetChatClient("gpt-4o").AsIChatClient();

    // Configure embedding generator
    IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator = 
        openAIClient.GetEmbeddingClient("text-embedding-3-small").AsIEmbeddingGenerator();

    // Create the PDF reader with layout-based text extraction
    var pdfOptions = new PdfIngestionOptions
    {
        UseLayoutExtraction = true
    };
    IngestionDocumentReader reader = new PdfIngestionDocumentReader(pdfOptions);

    // Configure semantic chunker with tokenizer
    IngestionChunkerOptions chunkerOptions = new(TiktokenTokenizer.CreateForModel("gpt-4"))
    {
        MaxTokensPerChunk = 2000,
        OverlapTokens = 100
    };
    IngestionChunker<string> chunker = new SemanticSimilarityChunker(embeddingGenerator, chunkerOptions);

    // Configure enrichers
    EnricherOptions enricherOptions = new(chatClient)
    {
        LoggerFactory = loggerFactory
    };
    IngestionChunkProcessor<string> summaryEnricher = new SummaryEnricher(enricherOptions);

    // Configure SQLite Vector Store
    using SqliteVectorStore vectorStore = new(
        "Data Source=vectors.db;Pooling=false",
        new() { EmbeddingGenerator = embeddingGenerator });

    // Create vector store writer (text-embedding-3-small uses 1536 dimensions)
    using VectorStoreWriter<string> writer = new(
        vectorStore, 
        dimensionCount: 1536, 
        new VectorStoreWriterOptions { CollectionName = "pdf_data" });

    // Compose the full ingestion pipeline
    using IngestionPipeline<string> pipeline = new(
        reader, 
        chunker, 
        writer, 
        loggerFactory: loggerFactory)
    {
        ChunkProcessors = { summaryEnricher }
    };

    Console.WriteLine("Starting ingestion pipeline...");
    Console.WriteLine();

    // Process the PDF file
    var fileInfo = new FileInfo(pdfPath);
    await foreach (var result in pipeline.ProcessAsync(new[] { fileInfo }))
    {
        Console.WriteLine($"✓ Completed processing '{result.DocumentId}'. Succeeded: {result.Succeeded}");
    }

    Console.WriteLine();
    Console.WriteLine(new string('=', 60));
    Console.WriteLine("✓ Pipeline completed! Data ingested into vector store.");
    Console.WriteLine(new string('=', 60));
    Console.WriteLine();

    // Interactive search loop (only if ingestion succeeded)
    try
    {
        var collection = writer.VectorStoreCollection;
        Console.WriteLine("You can now search the ingested PDF content.");
        Console.WriteLine();

    while (true)
    {
        Console.Write("Enter your question (or 'exit' to quit): ");
        string? searchValue = Console.ReadLine();
        
        if (string.IsNullOrEmpty(searchValue) || searchValue.Equals("exit", StringComparison.OrdinalIgnoreCase))
        {
            break;
        }

        Console.WriteLine("Searching...\n");
        
        int resultCount = 0;
        await foreach (var result in collection.SearchAsync(searchValue, top: 3))
        {
            resultCount++;
            Console.WriteLine($"Result {resultCount}:");
            Console.WriteLine($"  Score: {result.Score:F4}");
            
            string content = result.Record["content"]?.ToString() ?? "";
            string preview = content.Length > 300 ? content.Substring(0, 300) + "..." : content;
            Console.WriteLine($"  Content: {preview}");
            Console.WriteLine();
        }

        if (resultCount == 0)
        {
            Console.WriteLine("No results found.\n");
        }
    }

    Console.WriteLine("\nThank you for using the PDF ingestion demo!");
    }
    catch (InvalidOperationException)
    {
        Console.WriteLine("Note: No data was successfully ingested, so search is not available.");
    }
    
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
    Console.Error.WriteLine(ex.StackTrace);
    return 1;
}
