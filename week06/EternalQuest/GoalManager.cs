using System;
using System.Collections.Generic;
using System.IO;

namespace EternalQuest
{
    public class GoalManager
    {
        private List<Goal> _goals = new List<Goal>();
        private int _score;

        public GoalManager()
        {
            _score = 0;
        }

        public int GetLevel() => (_score / 500) + 1;

        public string GetRankTitle()
        {
            int level = GetLevel();
            if (level >= 10) return "Eternal Legend";
            if (level >= 6) return "Quest Champion";
            if (level >= 3) return "Pathfinder";
            return "Seeker";
        }

        public void Start()
        {
            bool running = true;

            while (running)
            {
                DisplayPlayerInfo();
                Console.WriteLine("Menu Options:");
                Console.WriteLine("  1. Create New Goal");
                Console.WriteLine("  2. List Goals");
                Console.WriteLine("  3. Save Goals");
                Console.WriteLine("  4. Load Goals");
                Console.WriteLine("  5. Record Event");
                Console.WriteLine("  6. Quit");
                Console.Write("Select a choice from the menu: ");

                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1":
                        CreateGoal();
                        break;
                    case "2":
                        ListGoalDetails();
                        break;
                    case "3":
                        Console.Write("Nome do ficheiro para guardar (ex: goals.txt): ");
                        string saveFile = Console.ReadLine() ?? "goals.txt";
                        SaveGoals(saveFile);
                        break;
                    case "4":
                        Console.Write("Nome do ficheiro para carregar (ex: goals.txt): ");
                        string loadFile = Console.ReadLine() ?? "goals.txt";
                        LoadGoals(loadFile);
                        break;
                    case "5":
                        RecordEvent();
                        break;
                    case "6":
                        running = false;
                        Console.WriteLine("Até breve! Continue a avançar na sua Eternal Quest.");
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Tente novamente.");
                        break;
                }
            }
        }

        public void DisplayPlayerInfo()
        {
            Console.WriteLine();
            Console.WriteLine($"Score: {_score} | Level: {GetLevel()} ({GetRankTitle()})");
            Console.WriteLine();
        }

        public void ListGoalNames()
        {
            if (_goals.Count == 0)
            {
                Console.WriteLine("Nenhuma meta registada ainda.");
                return;
            }

            Console.WriteLine("As suas metas:");
            for (int i = 0; i < _goals.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_goals[i].ShortName}");
            }
        }

        public void ListGoalDetails()
        {
            if (_goals.Count == 0)
            {
                Console.WriteLine("Nenhuma meta registada ainda.");
                return;
            }

            Console.WriteLine("Lista de metas:");
            for (int i = 0; i < _goals.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
            }
        }

        public void CreateGoal()
        {
            Console.WriteLine("\nTipos de meta:");
            Console.WriteLine("  1. Simple Goal (meta única)");
            Console.WriteLine("  2. Eternal Goal (meta contínua/eterna)");
            Console.WriteLine("  3. Checklist Goal (meta com repetição e bónus)");
            Console.WriteLine("  4. Negative Goal (hábito a evitar - perde pontos)");
            Console.Write("Escolha o tipo de meta: ");
            string choice = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Qual o nome curto da meta? ");
            string shortName = Console.ReadLine() ?? "";

            Console.Write("Digite uma curta descrição: ");
            string description = Console.ReadLine() ?? "";

            int points = ReadInt("Quantos pontos essa meta vale? ");

            switch (choice)
            {
                case "1":
                    _goals.Add(new SimpleGoal(shortName, description, points));
                    Console.WriteLine("Simple Goal criada com sucesso!");
                    break;

                case "2":
                    _goals.Add(new EternalGoal(shortName, description, points));
                    Console.WriteLine("Eternal Goal criada com sucesso!");
                    break;

                case "3":
                    int target = ReadInt("Quantas vezes precisa de ser concluída para ganhar o bónus? ");
                    int bonus = ReadInt("Qual o valor do bónus ao concluir todas as vezes? ");
                    _goals.Add(new ChecklistGoal(shortName, description, points, target, bonus));
                    Console.WriteLine("Checklist Goal criada com sucesso!");
                    break;

                case "4":
                    _goals.Add(new NegativeGoal(shortName, description, points));
                    Console.WriteLine("Negative Goal criada com sucesso!");
                    break;

                default:
                    Console.WriteLine("Opção inválida. Meta não criada.");
                    break;
            }
        }

        public void RecordEvent()
        {
            if (_goals.Count == 0)
            {
                Console.WriteLine("Nenhuma meta disponível para registar.");
                return;
            }

            ListGoalNames();
            int index = ReadInt("Qual meta pretende registar? ") - 1;

            if (index < 0 || index >= _goals.Count)
            {
                Console.WriteLine("Seleção inválida.");
                return;
            }

            int previousLevel = GetLevel();
            Goal selectedGoal = _goals[index];
            selectedGoal.RecordEvent();

            _score += selectedGoal.LastEarnedPoints;
            if (_score < 0)
            {
                _score = 0;
            }

            int currentLevel = GetLevel();
            if (currentLevel > previousLevel)
            {
                Console.WriteLine($"*** LEVEL UP! Alcançou o Nível {currentLevel}: {GetRankTitle()}! ***");
            }

            Console.WriteLine($"Pontuação atual: {_score}");
        }

        public void SaveGoals(string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine(_score);
                foreach (Goal goal in _goals)
                {
                    writer.WriteLine(goal.GetStringRepresentation());
                }
            }
            Console.WriteLine($"Progresso guardado em '{filePath}'.");
        }

        public void LoadGoals(string filePath)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Ficheiro '{filePath}' não encontrado.");
                return;
            }

            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length == 0 || !int.TryParse(lines[0], out int loadedScore))
            {
                Console.WriteLine("Formato de ficheiro inválido.");
                return;
            }

            _goals.Clear();
            _score = loadedScore;

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                string[] parts = lines[i].Split('|');
                string type = parts[0];

                switch (type)
                {
                    case "SimpleGoal" when parts.Length >= 5
                        && int.TryParse(parts[3], out int simplePoints)
                        && bool.TryParse(parts[4], out bool isComplete):
                        _goals.Add(new SimpleGoal(
                            Unescape(parts[1]),
                            Unescape(parts[2]),
                            simplePoints,
                            isComplete
                        ));
                        break;

                    case "EternalGoal" when parts.Length >= 4
                        && int.TryParse(parts[3], out int eternalPoints):
                        _goals.Add(new EternalGoal(
                            Unescape(parts[1]),
                            Unescape(parts[2]),
                            eternalPoints
                        ));
                        break;

                    case "ChecklistGoal" when parts.Length >= 7
                        && int.TryParse(parts[3], out int checklistPoints)
                        && int.TryParse(parts[4], out int bonus)
                        && int.TryParse(parts[5], out int target)
                        && int.TryParse(parts[6], out int amountCompleted):
                        _goals.Add(new ChecklistGoal(
                            Unescape(parts[1]),
                            Unescape(parts[2]),
                            checklistPoints,
                            bonus,
                            target,
                            amountCompleted
                        ));
                        break;

                    case "NegativeGoal" when parts.Length >= 5
                        && int.TryParse(parts[3], out int penaltyPoints)
                        && int.TryParse(parts[4], out int timesSlipped):
                        _goals.Add(new NegativeGoal(
                            Unescape(parts[1]),
                            Unescape(parts[2]),
                            penaltyPoints,
                            timesSlipped
                        ));
                        break;

                    default:
                        Console.WriteLine($"Linha {i + 1} ignorada por formato inválido.");
                        break;
                }
            }

            Console.WriteLine($"Progresso carregado de '{filePath}'.");
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine() ?? "";
                if (int.TryParse(input, out int value))
                {
                    return value;
                }
                Console.WriteLine("Digite um número inteiro válido.");
            }
        }

        private static string Unescape(string value)
        {
            return (value ?? string.Empty).Replace("\\|", "|").Replace("\\\\", "\\");
        }
    }
}