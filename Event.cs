using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_33_EFCore02
{
    public class Event
    {
        public int Id { get; set; }

        public string? Title { get; set; }

        public string Description { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int MaxAttendees { get; set; }

        public int OrganizerId { get; set; }

        public Organizer Organizer { get; set; }

        public int? ParentEventId { get; set; }

        public Event ParentEvent { get; set; }

        public List<Event> Sessions { get; set; } = new();

        // Many-to-Many
        public List<Registration> Registrations { get; set; } = new();
    }
}
