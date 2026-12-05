using System;

namespace EternalQuest
{
    public class SimpleGoal : Goal
    {
        private bool _isComplete;

        public SimpleGoal(string shortName, string description, int points, bool isComplete = false)
            : base(shortName, description, points)
        {
            _isComplete = isComplete;
        }

        public override void RecordEvent()
        {
            if (_isComplete)
            {
                SetLastEarnedPoints(0);
                Console.WriteLine("Esta meta já foi concluída anteriormente. Nenhum ponto extra adicionado.");
                return;
            }

            _isComplete = true;
            SetLastEarnedPoints(Points);
            Console.WriteLine($"Parabéns! Meta concluída! Ganhou {Points} pontos.");
        }

        public override bool IsComplete() => _isComplete;

        public override string GetStringRepresentation()
        {
            return $"SimpleGoal|{Escape(ShortName)}|{Escape(Description)}|{Points}|{_isComplete}";
        }
    }
}