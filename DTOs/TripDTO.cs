namespace TravelManagementApp.DTOs
{
    public class TripDTO
    {
        public string Code { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
       
        public decimal Price { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
