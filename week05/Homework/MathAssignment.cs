public class MathAssignment : Assignments
{
    private string _textBookSection;
    private string _problems;

    public MathAssignment (string studentName, string topic, string textBookSection, string problems) : base(studentName, topic)
    {
        _textBookSection = textBookSection;
        _problems = problems;
    }


    public string GetHomeWork ()
    {
        return $"Section {_textBookSection} Problems {_problems}";
    }
}