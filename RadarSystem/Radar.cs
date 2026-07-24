using System;
using System.Collections.Generic;
using System.Linq;

namespace FawryQuantumRadar
{
    public class Radar
    {
        private readonly List<IRule> _rules = new List<IRule>();
        private readonly Dictionary<string, decimal> _finesPerPlate = new Dictionary<string, decimal>();
        private readonly Dictionary<string, int> _violatedRulesCount = new Dictionary<string, int>();

        public void AddRule(IRule rule)
        {
            _rules.Add(rule);
        }

        public void ProcessObservation(Observation obs)
        {
            var currentViolations = new List<Violation>();
            decimal totalAmount = 0;

            foreach (var rule in _rules)
            {
                var violation = rule.Evaluate(obs);
                if (violation != null)
                {
                    currentViolations.Add(violation);
                    totalAmount += violation.Fee;

                    if (!_violatedRulesCount.ContainsKey(rule.RuleCategory))
                        _violatedRulesCount[rule.RuleCategory] = 0;

                    _violatedRulesCount[rule.RuleCategory]++;
                }
            }

            if (currentViolations.Any())
            {
                if (!_finesPerPlate.ContainsKey(obs.PlateNumber))
                    _finesPerPlate[obs.PlateNumber] = 0;

                _finesPerPlate[obs.PlateNumber] += totalAmount;

                PrintTicket(obs.PlateNumber, totalAmount, currentViolations);
            }
        }

        private void PrintTicket(string plateNumber, decimal totalAmount, List<Violation> violations)
        {
            Console.WriteLine($"Traffic fine for car {plateNumber}");
            Console.WriteLine($"Total amount: {totalAmount} EGP");
            Console.WriteLine("Violations:");
            foreach (var v in violations)
            {
                Console.WriteLine($" - {v.Description} : {v.Fee} EGP");
            }
            Console.WriteLine();
        }

        public void PrintAllFines()
        {
            Console.WriteLine("--- All Fines ---");
            foreach (var fine in _finesPerPlate)
            {
                Console.WriteLine($"Plate: {fine.Key} | Total Fines: {fine.Value} EGP");
            }
            Console.WriteLine();
        }

        public void PrintViolatedRulesCount()
        {
            Console.WriteLine("--- Violated Rules Count ---");
            foreach (var rule in _violatedRulesCount)
            {
                Console.WriteLine($"Rule Category: {rule.Key} | Count: {rule.Value}");
            }
            Console.WriteLine();
        }
    }
}