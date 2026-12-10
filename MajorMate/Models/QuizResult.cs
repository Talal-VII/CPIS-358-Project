namespace MajorMate.Models;

// one major in the quiz result
public class QuizResult
{
    public string Name { get; set; } = "";
    public string Section { get; set; } = "";  // id of the major on the Major Details page
    public int Points { get; set; }
    public int Percent { get; set; }
    public string Reason { get; set; } = "";
}
