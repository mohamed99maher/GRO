using System.Text.Json.Serialization;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class MindMapNodeDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("children")]
        public List<MindMapNodeDto> Children { get; set; } = new();
    }
}
