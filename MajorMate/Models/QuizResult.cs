namespace MajorMate.Models;

// one major in the quiz result
public class QuizResult
{
    public string Name { get; set; } = "";
    public int MajorId { get; set; }  // id of the major in the database (0 = not found)
    public int Points { get; set; }
    public int Percent { get; set; }
    public string Reason { get; set; } = "";
}
