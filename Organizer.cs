using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_33_EFCore02
{
    public class Organizer
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string CompanyName { get; set; } = null!;

        public bool IsVerified { get; set; }

        public OrganizerProfile? Profile { get; set; }

        public List<Event> Events { get; set; } = new();

    }
}
