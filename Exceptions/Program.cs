using Exceptions.Models;
using Exceptions.Models.Exceptions;

MeetingSchedule schedule = new MeetingSchedule();
restart:
try
{
    Console.WriteLine("Enter your Fullname:");
    string fullname = Console.ReadLine();
    Console.WriteLine("Enter fromdate please:");
    string input = Console.ReadLine();
    DateTime fromdate = DateTime.Parse(input);
    Console.WriteLine("Enter todate please:");
    string input1 = Console.ReadLine();
    DateTime todate = DateTime.Parse(input1);
    schedule.SetMeeting(fullname, fromdate, todate);
}
catch (ReservedDateIntervalException ex)
{
    Console.WriteLine(ex.Message);
    goto restart;
}
catch(WrongDateIntervalException ex)
{
    Console.WriteLine(ex.Message);
    goto restart;
}
Console.WriteLine("Do you want add meeting again? y/n");
string yesorno = Console.ReadLine();
if (yesorno.ToLower()=="y")goto restart;

schedule.GetAllMeetings();