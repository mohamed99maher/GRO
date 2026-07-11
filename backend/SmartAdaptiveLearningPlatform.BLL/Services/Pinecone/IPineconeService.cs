namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IPineconeService
    {
        Task UpsertLectureVectorsAsync(int courseId, int lectureId, List<string> chunks, List<float[]> embeddings);
        Task<List<(string Text, float Score)>> QueryCourseAsync(int courseId, float[] queryEmbedding, int topK = 5);
        Task DeleteLectureVectorsAsync(int courseId, int lectureId);
        Task DeleteCourseVectorsAsync(int courseId);
    }
}
