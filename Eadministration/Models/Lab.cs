namespace Eadministration.Models
{
    public class Lab
    {
        public int LabId { get; set; }
        public string LabName { get; set; }
        public string Location { get; set; }

        public virtual ICollection<Equipment> Equipments { get; set; } = new List<Equipment>();
    }
}
