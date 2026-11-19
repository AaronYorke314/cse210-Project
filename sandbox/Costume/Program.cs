
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, Costume World!");

        List<Costume> myCostumes = new List<Costume>();
        Costume detective = new Costume();
        detective._headwear = "fedora";
        detective._upperGarment = "trenchcoat";
        detective._lowerGarment = "slacks";
        detective._footwear = "dress shoes";
        detective._accesories = "fingerprint kit";
        myCostumes.Add(detective);


        Costume nurse = new Costume();
        nurse._headwear = "plus hat";
        nurse._upperGarment = "scrubs";
        nurse._lowerGarment = "scrubs";
        nurse._footwear = "orthopedic shoes";
        nurse._accesories = "stethoscope";
        myCostumes.Add(nurse);

        foreach (Costume c in myCostumes)
        {
            c.Output();
        }
    }
}
