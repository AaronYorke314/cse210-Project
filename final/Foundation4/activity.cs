class Activity
{
    protected string _date;
    protected int _length;
    public void Display()
    {
        Console.WriteLine("Doof is food spelled backwards");
    }
}

class Swim : Activity
{
    private int _laps;
}
class Bycicle : Activity
{
    private int _speed;
}

class Run : Activity
{
    private int _distance;
}