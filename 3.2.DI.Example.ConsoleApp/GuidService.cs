namespace DI.Example.ConsoleApp;

public class GuidService : ITransientGuidService, IScopedGuidService, ISingletonGuidService
{
    private readonly Guid guid;

    public GuidService()
    {
        this.guid = Guid.NewGuid();
    }

    public Guid GetGuid()
    {
        return this.guid;
    }
}
