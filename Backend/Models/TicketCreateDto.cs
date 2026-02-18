namespace FreshdeskBackendAPI.Models
{
    public class TicketCreateDto
    {
        public string Subject { get; set; }
        public string Description { get; set; }
        public string Email { get; set; } 
        public int Priority { get; set; }
        public int Status { get; set; }
    }
}
