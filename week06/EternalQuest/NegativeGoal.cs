using System;

namespace EternalQuest
{
    public class NegativeGoal : Goal
    {
        private int _timesSlipped;

        public NegativeGoal(string shortName, string description, int penaltyPoints, int timesSlipped = 0)
            : base(shortName, description, Math.Abs(penaltyPoints))
        {
            _timesSlipped = timesSlipped;
        }

        public override void RecordEvent()
        {
            _timesSlipped++;
            SetLastEarnedPoints(-Points);
            Console.WriteLine($"Deslize registado ({_timesSlipped}x). Perdeu {Points} pontos. Foco na próxima!");
        }

        public override bool IsComplete() => false;

        public override string GetDetailsString()
        {
            return $"[!] {ShortName} ({Description}) -- Slips recorded: {_timesSlipped} (-{Points} pts each)";
        }

        public override string GetStringRepresentation()
        {
            return $"NegativeGoal|{Escape(ShortName)}|{Escape(Description)}|{Points}|{_timesSlipped}";
        }
    }
}