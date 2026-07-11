namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IEmbeddingService
    {
        Task<float[]> GenerateEmbeddingAsync(string text);
        Task<List<float[]>> GenerateEmbeddingsAsync(List<string> texts);
        List<string> ChunkText(string text, int chunkWordCount = 375, int overlapWordCount = 38);
    }
}
