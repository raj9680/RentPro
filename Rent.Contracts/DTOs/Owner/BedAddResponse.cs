namespace Rent.Contracts.DTOs.Owner
{
    public class BedAddResponse
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public int Capacity { get; set; }
        public decimal? RegularRent { get; set; }
        public int SecurityDeposit { get; set; }
        public string? Status { get; set; }
    }
}
