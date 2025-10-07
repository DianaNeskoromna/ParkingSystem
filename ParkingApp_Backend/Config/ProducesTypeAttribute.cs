namespace ParkingApp.Config;

[AttributeUsage(AttributeTargets.Method)]
public class ProducesTypeAttribute : Attribute
{
    public Type Type { get; }

    public ProducesTypeAttribute(Type type)
    {
        Type = type;
    }
}