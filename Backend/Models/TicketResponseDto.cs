using System.Text.Json.Serialization;

namespace FreshdeskBackendAPI.Models
{
    public class TicketResponseDto
    {
        public long Id { get; set; }
        public string Subject { get; set; }
        public string Description { get; set; }
        public int Status { get; set; }
        [JsonPropertyName("requester_id")]
        public long? RequesterId { get; set; }

        public string Email { get; set; }
    }
}
