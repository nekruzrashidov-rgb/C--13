namespace Main;

public class Computer
{
    public int Ram { get; set; }
    public int Storage { get; set; }
    public string Keyboard { get; set; } = string.Empty;

    public Computer(int ram, int storage, string keyboard)
    {
        Ram = ram;
        Storage = storage;
        Keyboard = keyboard;     
    }

    public void AddRam(int gb)
    {
        if(gb > 0) Ram += gb;
    } 

    public void AddStorage(int gb)
    {
        if(gb > 0) Storage += gb;
    }

    public void Shownfo()
    {
        System.Console.WriteLine("Characteristics");
        System.Console.WriteLine($"Ram       : {Ram} Gb");
        System.Console.WriteLine($"Storage   : {Storage} Gb");
        System.Console.WriteLine($"Keyboard  : {Keyboard}");
    }
}
