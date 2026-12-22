namespace Assigment_2Mvc.Models
{
    public class Member:Gymuser
    {
        public string ? Photo { get; set; }
        public ICollection<Reletionshipplaingmemberf> ReletionMember { get; set; } = new HashSet<Reletionshipplaingmemberf>();
    }
}
