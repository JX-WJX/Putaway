using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Putaway.Models
{
    public class Layout
    {
        [JsonPropertyName("fences")]
        public List<Fence> Fences { get; set; } = new();
    }

    public class Fence
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = System.Guid.NewGuid().ToString("N");
        [JsonPropertyName("title")]
        public string Title { get; set; } = "Fence";
        [JsonPropertyName("targetPath")]
        public string TargetPath { get; set; } = "";
    }
}