using Microsoft.Extensions.Configuration;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using static Qdrant.Client.Grpc.Conditions;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class PineconeService : IPineconeService
    {
        private readonly QdrantClient _client;
        private readonly string _collectionName;
        private readonly int _dimension;
        private bool _collectionInitialized;

        public PineconeService(IConfiguration configuration)
        {
            var host = configuration["Qdrant:Host"] ?? "localhost";
            var port = int.Parse(configuration["Qdrant:Port"] ?? "6334");
            var https = bool.Parse(configuration["Qdrant:Https"] ?? "false");
            var apiKey = configuration["Qdrant:ApiKey"] ?? "";
            _collectionName = configuration["Qdrant:CollectionName"] ?? "lecture-embeddings";
            _dimension = int.Parse(configuration["Qdrant:Dimension"] ?? "768");

            _client = string.IsNullOrEmpty(apiKey)
                ? new QdrantClient(host, port, https)
                : new QdrantClient(host, port, https, apiKey);
        }

        private async Task EnsureCollectionAsync()
        {
            if (_collectionInitialized) return;

            var exists = await _client.CollectionExistsAsync(_collectionName);
            if (!exists)
            {
                await _client.CreateCollectionAsync(_collectionName,
                    new VectorParams { Size = (ulong)_dimension, Distance = Distance.Cosine });
            }

            await _client.CreatePayloadIndexAsync(_collectionName, "courseId", PayloadSchemaType.Integer);
            await _client.CreatePayloadIndexAsync(_collectionName, "lectureId", PayloadSchemaType.Integer);
            _collectionInitialized = true;
        }

        public async Task UpsertLectureVectorsAsync(int courseId, int lectureId, List<string> chunks, List<float[]> embeddings)
        {
            await EnsureCollectionAsync();

            var points = new List<PointStruct>();
            for (int i = 0; i < chunks.Count && i < embeddings.Count; i++)
            {
                if (embeddings[i].Length == 0) continue;

                var id = (ulong)(courseId * 1_000_000 + lectureId * 1_000 + i);
                points.Add(new PointStruct
                {
                    Id = id,
                    Vectors = embeddings[i],
                    Payload =
                    {
                        ["courseId"] = courseId,
                        ["lectureId"] = lectureId,
                        ["text"] = chunks[i],
                        ["chunkIndex"] = (uint)i
                    }
                });
            }

            if (points.Count == 0) return;
            await _client.UpsertAsync(_collectionName, points);
        }

        public async Task<List<(string Text, float Score)>> QueryCourseAsync(int courseId, float[] queryEmbedding, int topK = 5)
        {
            var results = new List<(string, float)>();
            if (queryEmbedding.Length == 0) return results;

            await EnsureCollectionAsync();

            var points = await _client.SearchAsync(
                _collectionName,
                queryEmbedding,
                filter: Match("courseId", courseId),
                limit: (ulong)topK);

            foreach (var point in points)
            {
                var text = point.Payload["text"]?.ToString() ?? "";
                results.Add((text, point.Score));
            }

            return results;
        }

        public async Task DeleteLectureVectorsAsync(int courseId, int lectureId)
        {
            await EnsureCollectionAsync();

            var filter = Match("lectureId", lectureId);
            await _client.DeleteAsync(_collectionName, filter);
        }

        public async Task DeleteCourseVectorsAsync(int courseId)
        {
            await EnsureCollectionAsync();

            var filter = Match("courseId", courseId);
            await _client.DeleteAsync(_collectionName, filter);
        }
    }
}
