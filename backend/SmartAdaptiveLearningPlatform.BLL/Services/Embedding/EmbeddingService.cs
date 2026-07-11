using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class EmbeddingService : IEmbeddingService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public EmbeddingService(HttpClient httpClient, IOptions<GeminiSettings> geminiSettings)
        {
            _httpClient = httpClient;
            _apiKey = geminiSettings.Value.ApiKey;
        }

        public async Task<float[]> GenerateEmbeddingAsync(string text)
        {
            var embeddings = await GenerateEmbeddingsAsync(new List<string> { text });
            return embeddings.FirstOrDefault() ?? Array.Empty<float>();
        }

        public async Task<List<float[]>> GenerateEmbeddingsAsync(List<string> texts)
        {
            var results = new List<float[]>();
            foreach (var text in texts)
            {
                try
                {
                    string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-embedding-001:embedContent?key={_apiKey}";
                    var requestBody = new
                    {
                        model = "models/gemini-embedding-001",
                        content = new { parts = new[] { new { text } } },
                        outputDimensionality = 768
                    };
                    var jsonPayload = JsonSerializer.Serialize(requestBody);
                    var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
                    var response = await _httpClient.PostAsync(url, content);

                    if (!response.IsSuccessStatusCode)
                    {
                        Console.WriteLine($"Gemini embedding error: {response.StatusCode}");
                        results.Add(Array.Empty<float>());
                        continue;
                    }

                    var responseString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseString);
                    var values = doc.RootElement
                        .GetProperty("embedding")
                        .GetProperty("values")
                        .EnumerateArray()
                        .Select(v => v.GetSingle())
                        .ToArray();

                    results.Add(values);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Embedding failed: {ex.Message}");
                    results.Add(Array.Empty<float>());
                }
            }
            return results;
        }

        public List<string> ChunkText(string text, int chunkWordCount = 375, int overlapWordCount = 38)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();

            var sentences = text.Split(new[] { '.', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            var chunks = new List<string>();
            var currentChunk = new List<string>();
            int currentWordCount = 0;

            foreach (var sentence in sentences)
            {
                var trimmed = sentence.Trim();
                if (string.IsNullOrWhiteSpace(trimmed)) continue;

                var words = trimmed.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                int sentenceWordCount = words.Length;

                if (currentWordCount + sentenceWordCount > chunkWordCount && currentChunk.Count > 0)
                {
                    chunks.Add(string.Join(". ", currentChunk) + ".");

                    var overlap = new List<string>();
                    int overlapWords = 0;
                    for (int i = currentChunk.Count - 1; i >= 0 && overlapWords < overlapWordCount; i--)
                    {
                        var prevWords = currentChunk[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                        overlap.Insert(0, currentChunk[i]);
                        overlapWords += prevWords.Length;
                    }

                    currentChunk = new List<string>(overlap);
                    currentWordCount = overlapWords;
                }

                currentChunk.Add(trimmed);
                currentWordCount += sentenceWordCount;
            }

            if (currentChunk.Count > 0)
                chunks.Add(string.Join(". ", currentChunk) + ".");

            return chunks;
        }
    }
}
