using System;

namespace FawryQuantumRadar
{
    public interface IRule
    {
        Violation Evaluate(Observation obs);
        string RuleCategory { get; }
    }

    public class SeatbeltRule : IRule
    {
        public string RuleCategory => "Seatbelt Violation";

        public Violation Evaluate(Observation obs)
        {
            if (!obs.IsSeatbeltFastened)
            {
                return new Violation { Description = "Seatbelt not fastned ", Fee = 100 };
            }
            return null;
        }
    }

    public class PrivateCarSpeedRule : IRule
    {
        public string RuleCategory => "Speed Violation";

        public Violation Evaluate(Observation obs)
        {
            if (obs.Type == CarType.Private && obs.Speed > 80)
            {
                return new Violation
                {
                    Description = $"speed of {obs.Speed} exceeded max allowed 80",
                    Fee = 300
                };
            }
            return null;
        }
    }

    public class TruckSpeedRule : IRule
    {
        public string RuleCategory => "Speed Violation";

        public Violation Evaluate(Observation obs)
        {
            if (obs.Type == CarType.Truck && obs.Speed > 60)
            {
                return new Violation
                {
                    Description = $"speed of {obs.Speed} exceeded max allowed 60",
                    Fee = 400
                };
            }
            return null;
        }
    }
}