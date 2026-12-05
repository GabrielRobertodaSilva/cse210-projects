using System;

namespace EternalQuest
{
    public class ChecklistGoal : Goal
    {
        private int _amountCompleted;
        private int _target;
        private int _bonus;

        public ChecklistGoal(
            string shortName,
            string description,
            int points,
            int target,
            int bonus,
            int amountCompleted = 0)
            : base(shortName, description, points)
        {
            _target = target;
            _bonus = bonus;
            _amountCompleted = amountCompleted;
        }

        public int AmountCompleted => _amountCompleted;
        public int Target => _target;
        public int Bonus => _bonus;

        public override void RecordEvent()
        {
            if (IsComplete())
            {
                SetLastEarnedPoints(0);
                Console.WriteLine("Já completou todas as etapas desta meta de checklist!");
                return;
            }

            _amountCompleted++;
            int totalEarned = Points;

            if (_amountCompleted == _target)
            {
                totalEarned += _bonus;
                Console.WriteLine($"Meta concluída! Ganhou {Points} pontos + bónus de {_bonus} pontos ({totalEarned} pts no total)!");
            }
            else
            {
                Console.WriteLine($"Progresso registado ({_amountCompleted}/{_target})! Ganhou {Points} pontos.");
            }

            SetLastEarnedPoints(totalEarned);
        }

        public override bool IsComplete() => _amountCompleted >= _target;

        public override string GetDetailsString()
        {
            string status = IsComplete() ? "[X]" : "[ ]";
            return $"{status} {ShortName} ({Description}) -- Completed {_amountCompleted}/{_target} times";
        }

        public override string GetStringRepresentation()
        {
            return $"ChecklistGoal|{Escape(ShortName)}|{Escape(Description)}|{Points}|{_bonus}|{_target}|{_amountCompleted}";
        }
    }
}