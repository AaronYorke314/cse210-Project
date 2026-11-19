
class Journal
{
    //Attributes
    public string _date;
    public string _prompt;
    public string _response;
    //Behavior

    public void DisplayEntries()
    {
        Console.WriteLine($"Date: {_date}");
        Console.WriteLine($"Prompt: {_prompt}");
        Console.WriteLine($"Response: {_response}");
    }
}