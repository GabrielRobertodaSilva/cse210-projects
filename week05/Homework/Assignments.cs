public class Assignments
{
    private string _studentName;
    private string _topic;

    public Assignments (string name, string topic)
    {
        SetStudentName(name);
        SetTopic(topic);
    }

    public string GetStudentName()
    {
        return _studentName;
    }

     public void SetStudentName(string name)
    {
        _studentName = name;
    }

    public string GetTopic()
    {
        return _topic;
    }

    public void SetTopic(string topic)
    {
        _topic = topic;
    }

    public string GetSummary ()
    {
        return $"{_studentName} - {_topic}";
    }

}