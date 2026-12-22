using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Assigment_2Mvc.Models
{
    
    public class Reletionshipplaingmemberf
    {
        [Key]
        public  int id { get; set; }
        public Member member { get; set; }
        public int MemberId { get; set; }
        public int PlanId { get; set; }
        public Plan plan { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }

    }
}
