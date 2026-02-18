namespace FreshdeskBackendAPI.Models
{
    public class Ticket
    {
        public int Id { get; set; }

        public string Subject { get; set; }

        public string Description { get; set; }  

        public string Email { get; set; }        

        public int Status { get; set; }

        public int Priority { get; set; }
    }
}
