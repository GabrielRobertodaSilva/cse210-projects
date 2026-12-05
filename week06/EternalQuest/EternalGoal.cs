using System;

namespace EternalQuest
{
    public class EternalGoal : Goal
    {
        public EternalGoal(string shortName, string description, int points)
            : base(shortName, description, points)
        {
        }

        public override void RecordEvent()
        {
            SetLastEarnedPoints(Points);
            Console.WriteLine($"Ótimo trabalho! Meta eterna registada: +{Points} pontos.");
        }

        public override bool IsComplete() => false;

        public override string GetStringRepresentation()
        {
            return $"EternalGoal|{Escape(ShortName)}|{Escape(Description)}|{Points}";
        }
    }
}