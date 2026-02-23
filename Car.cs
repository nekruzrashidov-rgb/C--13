namespace Main;

public class Car : Transport
{
    public int Passageers { get; set; }
    public Car(decimal salary,string brand, string model, int year, int passageers) : base(salary, brand, model, year)
    {
        Passageers = 4;
    }
    public void ShowInfo()
    {
        base.ShowInfo();
        System.Console.WriteLine($"Pasageers :    {Passageers}");
    }
}
