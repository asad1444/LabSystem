using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Eadministration.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;

namespace Eadministration.Models
{
    public enum EquipmentStatus
    {
        Working,
        Not_Working,
        Under_Repair
    }

    public class Equipment
    {
        [Key]
        public int EquipmentId { get; set; }
        public string EquipmentName { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime WarrantyExpiry { get; set; }
        public EquipmentStatus Status { get; set; } 
        public int LabId { get; set; }
        public virtual Lab Lab { get; set; }

        [ForeignKey("User")]
        public string? Assigned { get; set; }  
        public virtual ApplicationUser User { get; set; }

      
        public int? ComplaintId { get; set; }  
        public virtual Compleen Compleen { get; set; }  

    }
}
