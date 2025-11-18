using System;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        // Встановлення кодування UTF-8 для консолі
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // 1. Створення контролера та пристроїв
        var controller = new SmartHomeController();

        var light = new Light { Name = "Лампа у вітальні" };
        var conditioner = new AirConditioner { Name = "Кондиціонер у спальні" };
        var coffeeMachine = new CoffeeMachine { Name = "Кавомашина на кухні" };
        var motionSensor = new MotionSensor { Name = "Датчик руху у коридорі" };

        // 2. Додавання пристроїв до контролера
        controller.AddDevice(light);
        controller.AddDevice(conditioner);
        controller.AddDevice(coffeeMachine);
        controller.AddDevice(motionSensor);

        controller.AddEnergyDevice(light);
        controller.AddEnergyDevice(conditioner);
        controller.AddEnergyDevice(coffeeMachine);

        // 3. Виклик методів
        controller.TurnAllOn();
        Console.WriteLine();

        light.PrintStatus();
        conditioner.PrintStatus();
        coffeeMachine.PrintStatus();
        motionSensor.PrintStatus();
        Console.WriteLine();

        controller.ShowEnergyReport(5);
        Console.WriteLine();

        controller.TurnAllOff();
    }
}