using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Eadministration.Models
{
    public class Software
    {
        public int Id { get; set; }
        public string SoftwareName { get; set; }

        [ForeignKey("Lab")]
        public int LabId { get; set; }
        public virtual Lab Lab { get; set; }
        public DateTime InstallationDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string DownloadLink { get; set; }
        public string GuideLink { get; set; }
    }

}
