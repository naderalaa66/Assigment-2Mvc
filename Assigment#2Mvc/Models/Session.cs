namespace Assigment_2Mvc.Models
{
    public class Session
    {
        public int Id { get; set; }
        public string Description { get; set; } = default!;
        public int Capacity { get; set; } = default!;
        public int TrainerId { get; set; }
        public Trainer trainer { get; set; } = default!;
        public DateOnly StartDate { get; set; } = default!;
        public DateOnly EndDate { get; set; } = default!;
    }
}
