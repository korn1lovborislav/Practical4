public class SmartHomeController
{
    private List<ISwitchable> allDevices = new List<ISwitchable>();
    private List<IEnergyConsumer> energyDevices = new List<IEnergyConsumer>();

    public void AddDevice(ISwitchable device)
    {
        allDevices.Add(device);
    }

    public void AddEnergyDevice(IEnergyConsumer device)
    {
        energyDevices.Add(device);
    }

    public void TurnAllOn()
    {
        foreach (var device in allDevices)
        {
            device.TurnOn();
        }
    }

    public void TurnAllOff()
    {
        foreach (var device in allDevices)
        {
            device.TurnOff();
        }
    }

    public void ShowEnergyReport(int hours)
    {
        Console.WriteLine($"Звіт про споживання енергії за {hours} год:");

        double totalEnergy = 0;

        foreach (var device in energyDevices)
        {
            double energy = device.GetEnergyUsage(hours);
            totalEnergy += energy;
            Console.WriteLine($"{device.DeviceName}: {energy:F2} кВт·год (потужність: {device.PowerConsumption} Вт)");
        }

        Console.WriteLine($"Загальне споживання: {totalEnergy:F2} кВт·год");
        Console.WriteLine($"Вартість (~4 грн/кВт·год): {totalEnergy * 4:F2} грн");
    }
}