class Order
{
    private List<string> _product;
    private List<string> _customer;
    public void GetTotal()
    {
        Console.WriteLine("Filler for total price operation");
        Console.WriteLine("Taxes may apply");
    }
    public void MakeLabel()
    {
        Console.WriteLine("Name and Product ID");
    }
    public void MakeShip()
    {
        Console.WriteLine("Name and Address");
    }
}