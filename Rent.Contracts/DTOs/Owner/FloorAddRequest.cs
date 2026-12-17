namespace Rent.Contracts.DTOs.Owner
{
    public class PropertyAddRequest
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? PinCode { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? Status { get; set; }
        public string? Description { get; set; }
    }
}
