namespace MajorMate.Models;

// the table on the Compare page
public class CompareTable
{
    public List<string> Names { get; set; } = new List<string>();       // the top row
    public List<CompareRow> Rows { get; set; } = new List<CompareRow>();
}

// one row in the table, like "Fees" and the fees of every university
public class CompareRow
{
    public string Label { get; set; } = "";
    public List<string> Values { get; set; } = new List<string>();
}
