using System;

namespace FawryQuantumRadar
{
    class Program
    {
        static void Main(string[] args)
        {
            Radar radar = new Radar();

            radar.AddRule(new SeatbeltRule());
            radar.AddRule(new PrivateCarSpeedRule());
            radar.AddRule(new TruckSpeedRule());

            Observation testCar = new Observation
            {
                PlateNumber = "ABC1234",
                Date = DateTime.Now,
                Type = CarType.Private,
                Speed = 94,
                IsSeatbeltFastened = false
            };

            radar.ProcessObservation(testCar);

            radar.PrintAllFines();
            radar.PrintViolatedRulesCount();

            Console.ReadLine();
        }
    }
}