using Domain;
using Xunit;

namespace DomainTests;

public sealed class ClickCounterTests
{
    [Fact]
    public void StartsAtZeroAndGoesUpByOne()
    {
        ClickCounter counter = new();
        Assert.Equal(0, counter.Count);

        counter.Increment();

        Assert.Equal(1, counter.Count);
    }
}
