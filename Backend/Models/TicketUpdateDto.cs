namespace FreshdeskBackendAPI.Models
{
    public class TicketUpdateDto
    {
        public string? Subject { get; set; }
        public string? Description { get; set; }
        public int? Status { get; set; }
        public int? Priority { get; set; }
    }
}
