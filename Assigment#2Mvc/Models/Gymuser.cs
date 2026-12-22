namespace Assigment_2Mvc.Models
{
    public class Gymuser
    {

        public int Id { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public Address aaddress { get; set; } 
        public DateOnly DateofBirth { get; set; } = default!;
        public Gender gender { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime updatedAt { get; set; }




    }
}
