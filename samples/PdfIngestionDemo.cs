#!/usr/bin/env dotnet run

#:project ../src/Syncfusion.Extensions.DataIngestion.Pdf
#:package Microsoft.Extensions.DataIngestion@10.1.1-preview.1.25612.2
#:package Syncfusion.Pdf.NET@32.1.19

// File-based C# program demonstrating Syncfusion PDF ingestion with Microsoft.Extensions.DataIngestion

using Microsoft.Extensions.DataIngestion;
using Syncfusion.Extensions.DataIngestion.Pdf.Readers;
using Syncfusion.Extensions.DataIngestion.Pdf.Chunkers;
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

Console.WriteLine($"Processing PDF: {pdfPath}");
Console.WriteLine(new string('=', 60));

try
{
    // Create the PDF reader with layout-based text extraction
    var options = new PdfIngestionOptions
    {
        UseLayoutExtraction = true
    };
    var reader = new PdfIngestionDocumentReader(options);

    // Read the PDF document
    using var fileStream = File.OpenRead(pdfPath);
    var document = await reader.ReadAsync(fileStream, Path.GetFileName(pdfPath), "application/pdf");

    Console.WriteLine($"Document: {document.Identifier}");
    Console.WriteLine($"Sections: {document.Sections.Count}");
    Console.WriteLine();

    // Create the page-based chunker
    var chunker = new PdfPageChunker();

    // Process the document into chunks
    var chunks = new List<IngestionChunk<string>>();
    await foreach (var chunk in chunker.ProcessAsync(document))
    {
        chunks.Add(chunk);
    }

    Console.WriteLine($"Generated {chunks.Count} chunks (one per page)");
    Console.WriteLine();

    // Display the first 3 chunks as examples
    int displayCount = Math.Min(3, chunks.Count);
    for (int i = 0; i < displayCount; i++)
    {
        var chunk = chunks[i];
        Console.WriteLine($"--- Chunk {i + 1} ---");
        
        // Get page number from the document section
        if (document.Sections.Count > i)
        {
            var section = document.Sections[i];
            if (section.PageNumber.HasValue)
            {
                Console.WriteLine($"Page: {section.PageNumber}");
            }
        }
        
        // Display first 200 characters of content
        string preview = chunk.Content.Length > 200 
            ? chunk.Content.Substring(0, 200) + "..." 
            : chunk.Content;
        Console.WriteLine($"Content: {preview}");
        Console.WriteLine();
    }

    if (chunks.Count > displayCount)
    {
        Console.WriteLine($"... and {chunks.Count - displayCount} more chunks");
    }

    Console.WriteLine(new string('=', 60));
    Console.WriteLine("✓ PDF processing completed successfully!");
    
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Error processing PDF: {ex.Message}");
    Console.Error.WriteLine(ex.StackTrace);
    return 1;
}
