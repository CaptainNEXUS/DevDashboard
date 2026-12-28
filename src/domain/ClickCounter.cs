namespace Domain;

public sealed class ClickCounter
{
    public int Count { get; private set; }

    public void Increment() => Count++;
}
