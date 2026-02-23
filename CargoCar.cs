namespace Main;

public class CargoCar : Car
{
    public string Fueltype { get; set; }

  public CargoCar(decimal salary, string brand, string model, int year, int passengers)
        : base(salary, brand, model, year, passengers)
    {
        Fueltype = "Benzin";

    }
    public void ShowInfo()
    {
        base.ShowInfo();
        System.Console.WriteLine(Fueltype);
    }
}
