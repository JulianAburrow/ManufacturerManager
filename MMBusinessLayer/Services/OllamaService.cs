namespace MMBusinessLayer.Services;

public class OllamaService : ILlmClient
{
    private readonly HttpClient _http;
    private readonly string _defaultmodel;

    public OllamaService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _defaultmodel = config["Ollama:Model"] ?? "qwen2.5:14B";
    }

    // NL→SQL offline mode uses this
    public Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken)
    {
        return GenerateAsync(prompt, cancellationToken, _defaultmodel, useStreaming: false);
    }

    // RAG offline mode uses this
    public async Task<string> GenerateAsync(string prompt, CancellationToken cancellationToken, string? model, bool useStreaming)
    {
        try
        {
            var chosenModel = string.IsNullOrWhiteSpace(model)
                ? _defaultmodel
                : model;

            var request = new
            {
                model = chosenModel,
                prompt,
                stream = useStreaming
            };

            var response = await _http.PostAsJsonAsync($"{SharedValues.ApiAddress}/generate", request, cancellationToken);
            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var reader = new StreamReader(stream);

            var outputBuilder = new StringBuilder();
            string? line;

            while ((line = await reader.ReadLineAsync(cancellationToken)) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                try
                {
                    var fragment = JsonSerializer.Deserialize<OllamaResponse>(line);
                    if (!string.IsNullOrWhiteSpace(fragment?.Response))
                    {
                        outputBuilder.Append(fragment.Response);
                    }
                }
                catch (JsonException)
                {
                    // log fragment if necessary
                }
            }

            return outputBuilder.Length > 0
                ? StripCodeFences(outputBuilder.ToString())
                : "REFUSAL :No response received.";
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (HttpRequestException)
        {
            return "REFUSAL: Unable to communicate with the Ollama server.";
        }
        catch (Exception)
        {
            return "REFUSAL: An unexpected error occurred while generating the response.";
        }
    }

    private static string StripCodeFences(string sql)
    {
        return sql
            .Replace("```sql", "")
            .Replace("```", "")
            .Trim();
    }
}
