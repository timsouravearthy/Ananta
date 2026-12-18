using System;

namespace Ananta.Models
{
    public class MachineModel
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string MachineNo { get; set; }
        public string Make { get; set; }
        public string Model { get; set; }
        public string Description { get; set; }
        public Nullable<int> HospitalID { get; set; }
        public bool Active { get; set; }
        public string Address { get; set; }
    }
}