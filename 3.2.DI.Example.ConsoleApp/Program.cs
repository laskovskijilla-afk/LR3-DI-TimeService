using DI.Example.ConsoleApp;
using Microsoft.Extensions.DependencyInjection;

// Завдання 3. Створення та налаштування DI-контейнера.
ServiceCollection services = new();
ConfigureServices(services);

using ServiceProvider provider = services.BuildServiceProvider(
    new ServiceProviderOptions
    {
        ValidateScopes = true,
        ValidateOnBuild = true
    });

// Завдання 1. Повторний запуск початкового досліду --guid.
if (args.Contains("--guid"))
{
    using (var scope = provider.CreateScope())
        ShowGuidScope(scope, "Scope 1");
    using (var scope = provider.CreateScope())
        ShowGuidScope(scope, "Scope 2");
    return;
}

// Завдання 4. Два отримання сервісу в кожному з двох scope.
var lifetime = services.Single(x =>
    x.ServiceType == typeof(ITimeService)).Lifetime;
Console.WriteLine($"TimeService lifetime: {lifetime}");
Console.WriteLine("Time format: HH:mm:ss.fffffff");

using var scope1 = provider.CreateScope();
var pair1 = ShowTimeScope(scope1, "Scope 1");

Thread.Sleep(200);

using var scope2 = provider.CreateScope();
var pair2 = ShowTimeScope(scope2, "Scope 2");

// Завдання 5. Порівняння об'єктів між областями.
Console.WriteLine();
Console.WriteLine("Same instance across scopes: " +
    ReferenceEquals(pair1.First, pair2.First));

static void ConfigureServices(IServiceCollection services)
{
    // Завдання 1. Реєстрації з прикладу викладача.
    services.AddSingleton<ISingletonGuidService, GuidService>();
    services.AddScoped<IScopedGuidService, GuidService>();
    services.AddTransient<ITransientGuidService, GuidService>();

    // Завдання 3-4. Активною має бути лише одна реєстрація.
    //services.AddSingleton<ITimeService, TimeService>();
    services.AddScoped<ITimeService, TimeService>();
    //services.AddTransient<ITimeService, TimeService>();
}

static (ITimeService First, ITimeService Second) ShowTimeScope(
    IServiceScope scope, string scopeName)
{
    // Завдання 4. Отримання двох сервісів з одного scope
    var service1 = scope.ServiceProvider.GetRequiredService<ITimeService>();
    string firstTime = service1.GetTime();

    Thread.Sleep(200);

    var service2 = scope.ServiceProvider.GetRequiredService<ITimeService>();

    Console.WriteLine($"\n--- {scopeName} ---");
    Console.WriteLine($"service1: {firstTime}");
    Console.WriteLine($"service2: {service2.GetTime()}");
    Console.WriteLine("Same instance within scope: " +
        ReferenceEquals(service1, service2));
    Console.WriteLine("Repeated call unchanged: " +
        (firstTime == service1.GetTime()));

    return (service1, service2);
}

static void ShowGuidScope(IServiceScope scope, string scopeName)
{
    // Завдання 1. Дослід із GUID на основі початкового прикладу.
    var singleton1 = scope.ServiceProvider.GetRequiredService<ISingletonGuidService>();
    var singleton2 = scope.ServiceProvider.GetRequiredService<ISingletonGuidService>();

    var scoped1 = scope.ServiceProvider.GetRequiredService<IScopedGuidService>();
    var scoped2 = scope.ServiceProvider.GetRequiredService<IScopedGuidService>();

    var transient1 = scope.ServiceProvider.GetRequiredService<ITransientGuidService>();
    var transient2 = scope.ServiceProvider.GetRequiredService<ITransientGuidService>();

    Console.WriteLine($"\n--- {scopeName} ---");
    Console.WriteLine($"Singleton1: {singleton1.GetGuid()}");
    Console.WriteLine($"Singleton2: {singleton2.GetGuid()}");
    Console.WriteLine($"Scoped1:    {scoped1.GetGuid()}");
    Console.WriteLine($"Scoped2:    {scoped2.GetGuid()}");
    Console.WriteLine($"Transient1: {transient1.GetGuid()}");
    Console.WriteLine($"Transient2: {transient2.GetGuid()}");
}