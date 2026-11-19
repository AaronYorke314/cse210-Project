class activity
{
    private string _name;
    private string _description;
    private int _duration;
    public void showPrologue()
    {
        Console.WriteLine("Hi");
    }
    public void showEpilogue()
    {
        Console.WriteLine("NO");
    }
    public void showSpinner(int _duration)
    {
        Console.WriteLine("-");
        Console.WriteLine("/");
        Console.WriteLine("|");
        Console.WriteLine("\\");
        Console.WriteLine("-");
        Console.WriteLine("/");
        Console.WriteLine("|");
        Console.WriteLine("\\");
        Console.WriteLine("-");
    }
}

class reflect
{
    private List<string> _prompt;
    private string _response;
}

class listing
{
    private List<string> _resp;
    private List<string> _question;
    private string _answer;
    public void newLine()
    {
        Console.WriteLine("I am a line");
    }
    public void count()
    {
        Console.WriteLine("Count the list");
    }
    public void clearList()
    {
        Console.WriteLine("All Your Hard Work went down the drain...");
    }
}

class breathe
{
    private string _intro;
    private string _epilogue;
    public void breatheIn()
    {
        Console.WriteLine("take a deep breath in");
    }
    public void breatheOut()
    {
        Console.WriteLine("Breathe out all the carbon dioxide you can");
    }
}