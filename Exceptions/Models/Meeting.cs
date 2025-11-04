namespace Exceptions.Models;

public class Meeting
{
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string FullName { get; set; }

    public Meeting(string fullname, DateTime fromdate, DateTime todate)
    {
        FullName = fullname;
        FromDate = fromdate;
        ToDate = todate;
    }
    public override string ToString()
    {
        return $"{FullName} {FromDate:dd-MM-yyyy-hh},{ToDate:dd-MM-yyyy-hh}";
    }

}
