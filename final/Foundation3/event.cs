class Event
{
    protected string _title;
    protected string _description;
    protected string _date;
    protected string _time;
    public void dispStandard()
    {
        Console.WriteLine("Standard Display");
    }
    public void dispFull()
    {
        Console.WriteLine("Full Display");
    }
    public void dispShort()
    {
        Console.WriteLine("Short Display");
    }
}