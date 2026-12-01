using System.Globalization;

namespace DI.Example.ConsoleApp;

// Завдання 2. Фіксація поточного часу під час створення сервісу.
public class TimeService : ITimeService
{
    private readonly DateTime creationTime;

    public TimeService()
    {
        creationTime = DateTime.Now;
    }

    public string GetTime()
    {
        return creationTime.ToString(
            "HH:mm:ss.fffffff", CultureInfo.InvariantCulture);
    }
}