namespace Main;

public class Smartphone : Computer
{
    public int NumberOfSelfies { get; private set; }

    public Smartphone() : base(4, 128, "Экранная") 
    {
        NumberOfSelfies = 0;
    }
    public void TakeSelfies()
    {
        NumberOfSelfies++;
        System.Console.WriteLine($"selfi     : {TakeSelfies}");
    }   
}
