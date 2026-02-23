

using Main;

// Computer pc = new Computer(16, 512, "Russian");

// pc.Shownfo();



var vehicles = new Transport[]
        {
            new PassengerCar("Toyota", "Camry", 2023, 1.6, "Бензин", 4, 203, 5, true),
            new Truck("Volvo", "FH16", 2021, 9.8, "Дизель", 10, 540, 25.5),
            new PassengerAirplane("Airbus", "A320neo", 2019, 78.0, "Авиакеросин", 12000, 35.8, 180),
            new CargoAirplane("Boeing", "747-8F", 2015, 220.0, "Авиакеросин", 13000, 68.4, 134),
            new Train("Siemens", "Velaro", 2018, 450.0, "Электричество", 8, 320)
        };

        foreach (var v in vehicles)
        {
            v.ShowInfo();
            v.SpecialInfo();
            Console.WriteLine("───────────────────────────────────────────");
        }
