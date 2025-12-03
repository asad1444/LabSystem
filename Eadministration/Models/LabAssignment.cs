using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Eadministration.Models
{
    public class LabAssignment
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey("Lab")]
        public int LabId { get; set; }
        public virtual Lab Lab { get; set; }
        public DateTime AssignedDate { get; set; } = DateTime.Now;

        public string DayOfWeek { get; set; } = string.Empty; // Monday, Tuesday, etc.

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

    }

}
