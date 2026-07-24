using System;

namespace FawryQuantumRadar
{
    public enum CarType
    {
        Private,
        Truck,
        Bus
    }

    public class Observation
    {
        public string PlateNumber { get; set; }
        public DateTime Date { get; set; }
        public CarType Type { get; set; }
        public int Speed { get; set; }
        public bool IsSeatbeltFastened { get; set; }
    }

    public class Violation
    {
        public string Description { get; set; }
        public decimal Fee { get; set; }
    }
}