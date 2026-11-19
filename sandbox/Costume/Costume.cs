class Costume
{
    //Attributes
    public string _headwear;
    public string _upperGarment;
    public string _lowerGarment;
    public string _footwear;
    public string _accesories;
    //Behaviors
    public void Output()
    {
        Console.WriteLine("Costume Pieces: ");
        Console.WriteLine($"head: {_headwear}");
        Console.WriteLine($"torso: {_upperGarment}");
        Console.WriteLine($"legs: {_lowerGarment}");
        Console.WriteLine($"feet: {_footwear}");
        Console.WriteLine($"other: {_accesories}");
    }
}