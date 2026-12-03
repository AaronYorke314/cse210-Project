class Event
{
    protected string _title;
    protected string _description;
    protected string _date;
    protected string _time;
    protected string _address;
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