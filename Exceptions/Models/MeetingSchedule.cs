using Exceptions.Models.Exceptions;

namespace Exceptions.Models;

public class MeetingSchedule
{
     public Meeting[] meetings = new Meeting[0];
    public void SetMeeting(string fullname,DateTime fromdate,DateTime todate)
    {
        foreach(Meeting meeting in meetings)
        {
            if (fromdate<meeting.ToDate && todate > meeting.FromDate)
            {
                throw new ReservedDateIntervalException();
            }
        }
        if (fromdate >= todate)
        {
            throw new WrongDateIntervalException();
        }
        Meeting newMeeting = new Meeting(fullname, fromdate, todate);
        Meeting[] newMeetings = new Meeting[meetings.Length+1];
        for (int i = 0; i < meetings.Length; i++)
        {
            newMeetings[i] = meetings[i];
        }
        newMeetings[newMeetings.Length - 1] = newMeeting;
        meetings = newMeetings;
        Console.WriteLine($"Meeting added {fromdate} - {todate}");
    }
    public void GetAllMeetings()
    {
        if(meetings.Length == 0)
        {
            Console.WriteLine("No meetings");
            return;
        }
        Console.WriteLine("All meetings:");
        foreach(var meeting in meetings)
        {
            Console.WriteLine(meeting);
        }
    }
}
