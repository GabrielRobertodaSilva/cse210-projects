namespace EternalQuest
{
    public abstract class Goal
    {
        private string _shortName;
        private string _description;
        private int _points;
        private int _lastEarnedPoints;

        protected Goal(string shortName, string description, int points)
        {
            _shortName = shortName;
            _description = description;
            _points = points;
            _lastEarnedPoints = 0;
        }

        public string ShortName => _shortName;
        public string Description => _description;
        public int Points => _points;
        public int LastEarnedPoints => _lastEarnedPoints;

        protected void SetLastEarnedPoints(int value)
        {
            _lastEarnedPoints = value;
        }

        public abstract void RecordEvent();

        public abstract bool IsComplete();

        public virtual string GetDetailsString()
        {
            string status = IsComplete() ? "[X]" : "[ ]";
            return $"{status} {_shortName} ({_description})";
        }

        public abstract string GetStringRepresentation();

        protected static string Escape(string value)
        {
            return (value ?? string.Empty).Replace("\\", "\\\\").Replace("|", "/");
        }

        protected static string Unescape(string value)
        {
            return (value ?? string.Empty).Replace("\\|", "|").Replace("\\\\", "\\");
        }
    }
}