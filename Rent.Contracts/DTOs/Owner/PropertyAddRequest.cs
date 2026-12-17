namespace Rent.Contracts.DTOs.Owner
{
    public class FloorAddRequest
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public List<int>? AmenityIds { get; set; } = new();
    }
}
