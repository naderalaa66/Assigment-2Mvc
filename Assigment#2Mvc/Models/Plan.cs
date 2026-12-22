namespace Assigment_2Mvc.Models
{
    public class Plan
    {
        public int Id { get; set; }
        public decimal price { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; } = default!;
        public bool IsActive { get; set; } = default!;
        public DateOnly createdDate { get; set; }
        public ICollection<Reletionshipplaingmemberf> Reletionplans { get; set; } = new HashSet<Reletionshipplaingmemberf>();

    }
}
