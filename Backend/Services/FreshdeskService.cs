using FreshdeskBackendAPI.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace FreshdeskBackendAPI.Services
{
    public class FreshdeskService
    {
        private readonly HttpClient _httpClient;

        public FreshdeskService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;

            var apiKey = config["Freshdesk:ApiKey"];
            var baseUrl = config["Freshdesk:BaseUrl"];

            if (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(baseUrl))
                throw new ArgumentException("Freshdesk API key or BaseUrl is missing in configuration.");

            _httpClient.BaseAddress = new Uri(baseUrl);

            var byteArray = Encoding.ASCII.GetBytes($"{apiKey}:X");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", Convert.ToBase64String(byteArray));
        }

        public async Task<List<TicketResponseDto>> GetTickets()
        {
            try
            {
                var response = await _httpClient.GetAsync("tickets");
                response.EnsureSuccessStatusCode();

                var json = await response.Content.ReadAsStringAsync();
                var tickets = JsonSerializer.Deserialize<List<TicketResponseDto>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new List<TicketResponseDto>();

                // Fetch details and requester emails in parallel
                var tasks = tickets.Select(async ticket =>
                {
                    try
                    {
                        var fullResponse = await _httpClient.GetAsync($"tickets/{ticket.Id}");
                        fullResponse.EnsureSuccessStatusCode();

                        var fullJson = await fullResponse.Content.ReadAsStringAsync();
                        var fullTicket = JsonSerializer.Deserialize<TicketResponseDto>(fullJson,
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                        ticket.Description = fullTicket?.Description ?? "";
                        ticket.RequesterId = fullTicket?.RequesterId ?? 0;

                        if (ticket.RequesterId > 0)
                        {
                            var contactResponse = await _httpClient.GetAsync($"contacts/{ticket.RequesterId}");
                            contactResponse.EnsureSuccessStatusCode();

                            var contactJson = await contactResponse.Content.ReadAsStringAsync();
                            var contact = JsonSerializer.Deserialize<ContactDto>(contactJson,
                                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                            ticket.Email = contact?.Email;
                        }
                    }
                    catch
                    {
                        // Ignore individual ticket errors
                    }
                });

                await Task.WhenAll(tasks);

                return tickets;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching tickets: {ex.Message}", ex);
            }
        }

        public async Task<HttpResponseMessage> CreateTicket(TicketCreateDto ticket)
        {
            var json = JsonSerializer.Serialize(ticket, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("tickets", content);
            //response.EnsureSuccessStatusCode();
            return response;
        }

        public async Task<HttpResponseMessage> GetTicketById(long id)
        {
            var response = await _httpClient.GetAsync($"tickets/{id}");
            //response.EnsureSuccessStatusCode();
            return response;
        }

        public async Task<HttpResponseMessage> GetTicketsByEmail(string email)
        {
            // Step 1: Get contact by email
            var contactResponse = await _httpClient.GetAsync($"contacts?email={email}");

            if (!contactResponse.IsSuccessStatusCode)
                return contactResponse;

            var contactJson = await contactResponse.Content.ReadAsStringAsync();
            var contacts = JsonSerializer.Deserialize<List<ContactDto>>(contactJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            var contact = contacts?.FirstOrDefault();

            if (contact == null)
                return new HttpResponseMessage(System.Net.HttpStatusCode.NotFound)
                {
                    Content = new StringContent("No contact found for this email")
                };

            // Step 2: Get tickets by requester_id
            return await _httpClient.GetAsync($"tickets?requester_id={contact.Id}");
        }


        public async Task<HttpResponseMessage> UpdateTicket(long id, TicketUpdateDto ticket)
        {
            // Only include fields Freshdesk allows
            var payload = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(ticket.Subject))
                payload["subject"] = ticket.Subject;

            if (!string.IsNullOrWhiteSpace(ticket.Description))
                payload["description"] = ticket.Description;

            if (ticket.Priority > 0)
                payload["priority"] = ticket.Priority;

            if (ticket.Status > 0)
                payload["status"] = ticket.Status;

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            return await _httpClient.PutAsync($"tickets/{id}", content);


            // Do not throw exception, return the response to controller
        }



        public async Task<HttpResponseMessage> DeleteTicket(long id)
        {
            var response = await _httpClient.DeleteAsync($"tickets/{id}");
            //response.EnsureSuccessStatusCode();
            return response;
        }
    }
}



















//public async Task<string> CreateTicket(TicketCreateDto ticket)
//{
//    var json = JsonSerializer.Serialize(ticket);
//    var content = new StringContent(json, Encoding.UTF8, "application/json");

//    var response = await _httpClient.PostAsync("tickets", content);
//    return await response.Content.ReadAsStringAsync();
//}