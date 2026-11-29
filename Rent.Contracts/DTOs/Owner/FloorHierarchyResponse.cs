namespace Rent.Contracts.DTOs.Owner
{
    public class FloorHierarchyResponse
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public int Capacity { get; set; }
        public int MonthlyRent { get; set; }
        public int SecurityDeposit { get; set; }
        public string? Status { get; set; }
        public List<FlatResponse>? Flats { get; set; }
    }
}
