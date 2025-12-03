using Eadministration.Areas.Identity.Data;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Eadministration.Models
{

    public enum LabRequestStatus
    {
        Pending,
        Approved,
        Rejected
    }

    public class LabRequest
    {
        [Key]
        public int RequestId { get; set; }

        public string UserId { get; set; } // ✅ Identity User ka ID (string)

        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; } // ✅ Navigation Property

        public int DepartmentId { get; set; } // ✅ Store DepartmentId
        public Department Department { get; set; } // ✅ Navigation Property


        public DateTime RequestedDateTime { get; set; } = DateTime.Now;

      
        public string Reason { get; set; }

      
    public string Status { get; set; } = LabRequestStatus.Pending.ToString();
    }


}
