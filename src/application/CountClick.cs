using Domain;

namespace Application;

public sealed class CountClick(ClickCounter counter)
{
    public int Execute()
    {
        counter.Increment();
        return counter.Count;
    }
}
