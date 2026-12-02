namespace MMUserInterface.Endpoints;

public static class DocumentEndpoints
{
    public static IEndpointRouteBuilder MapDocumentEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/documents/{category}/{filename}", GetDocument);

        return endpoints;
    }

    private static IResult GetDocument(
        string category,
        string filename,
        HttpContext context,
        IWebHostEnvironment env)
    {
        var safeCategory = Path.GetFileName(category);
        var safeFilename = Path.GetFileName(Uri.UnescapeDataString(filename));

        var documentsRoot = Path.GetFullPath(Path.Combine(env.ContentRootPath, "Documents"));
        var fullPath = Path.GetFullPath(Path.Combine(documentsRoot, safeCategory, safeFilename));

        // Belt and braces: the resolved path must still be inside the Documents folder
        if (!fullPath.StartsWith(documentsRoot + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
            || !File.Exists(fullPath))
        {
            return Results.NotFound();
        }

        context.Response.Headers.Append("Content-Disposition", $"inline; filename=\"{safeFilename}\"");
        return Results.File(fullPath, "application/pdf");
    }
}