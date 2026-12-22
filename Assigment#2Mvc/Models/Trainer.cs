namespace Assigment_2Mvc.Models
{
    public class Trainer:Gymuser
    {
        public DateOnly HireDate { get; set; } = default!;
        public Speciality speciality { get; set; } = default!;
        public ICollection<Session> Sessionconnect { get; set; } = new HashSet<Session>();

    }
}
