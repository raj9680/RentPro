namespace Rent.Contracts.DTOs.Owner
{
    public class BedAddRequest
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal? RegularRent { get; set; }
    }
}
