namespace Rent.Contracts.DTOs.Owner
{
    public class TenantsResponse
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? PropertyName { get; set; }
        public string? Space { get; set; }
        public string? RentedAs { get; set; }
        public int? PeopleStaying { get; set; }
        public DateTime? MoveIn { get; set; }
        public string? ExitedOn { get; set; }
        public string? Status { get; set; }
        public string? PaymentMade { get; set; }
    }
}