using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Eadministration.Areas.Identity.Data;

namespace Eadministration.Models
{
    public class Compleen
    {
        [Key]
        public int ComplaintId { get; set; }

        [Required]
        public string UserId { get; set; } 
        [ForeignKey("UserId")]

        public ApplicationUser User { get; set; } 

        [Required]
        public int EquipmentId { get; set; }
        [ForeignKey("EquipmentId")]

        public Equipment Equipment { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? ResolvedAt { get; set; }

        public string? AssignedTo { get; set; } 
        public DateTime? AssignedAt { get; set; } 
    }
}
