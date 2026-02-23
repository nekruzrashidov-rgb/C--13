namespace Main;

public class Transport
{
    public decimal Salary { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; } = string.Empty;
    public int Year { get; set; }

    public Transport(decimal salary,string brand, string model, int year)
    {
        Salary = salary;
        Model = model;
        Year = year;   
        Brand = brand; 
    }

    public void ShowInfo()
    {
        System.Console.WriteLine($" brand / model : {Brand}  {Model}");
        System.Console.WriteLine($" Year : {Year}");
        System.Console.WriteLine($" Salary : {Salary}");
    }


}
