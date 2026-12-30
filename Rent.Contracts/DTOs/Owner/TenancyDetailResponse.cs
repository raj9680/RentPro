namespace Rent.Contracts.DTOs.Owner
{
    public class TenancyDetailResponse
    {
        public string? RentorName { get; set; }
        public string? RentorEmail { get; set; }
        public string? RentorPhone { get; set; }

        public SpaceName? SpaceName { get; set; }
        public DateTime? MoveIn { get; set; }
        public Overview? Overview { get; set; }
        public List<Bills>? Bills { get; set; }
    }

    public class Overview
    {
        public string? Space { get; set; }
        public string? Location { get; set; }
        public decimal? MonthlyRent { get; set; }
        public string? SecurityDeposit { get; set; }
        public string? Notice { get; set; }

        public PaymentPeriod? PaymentPeriod { get; set; }

        public DateOnly? BillsDueOn { get; set; }
        public List<PeopleStaying>? PeopleStaying { get; set; }
    }


    public class PaymentPeriod
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class PeopleStaying
    {
        public string? Name { get; set; }
        public string? Phone { get; set; }
        public string? Relation { get; set; }
        public string? Role { get; set; }
    }

    public class Bills
    {
        public string? InvoiceName { get; set; }
        public string? Period { get; set; }
        public DateOnly DueDate { get; set; }
        public decimal? Amount { get; set; }
        public decimal? Paid { get; set; }
        public bool? Status { get; set; }
    }

    public class SpaceName
    {
        public string? PropertyName { get; set; }
        public string? FloorName { get; set; }
        public string? FlatName { get; set; }
        public string? RoomName { get; set; }
        public string? BedName { get; set; }
    }
}
