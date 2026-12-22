using Microsoft.EntityFrameworkCore;

namespace Assigment_2Mvc.Models
{
    public class Address
    {
        
        public string Street { get; set; } = default!;
        public string Building { get; set; } = default!;
        public string City { get; set; } = default!;

    }
}
