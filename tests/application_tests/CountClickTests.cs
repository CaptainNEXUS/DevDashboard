using Application;
using Domain;
using Xunit;

namespace ApplicationTests;

public sealed class CountClickTests
{
    [Fact]
    public void ReturnsTheCountAfterEachClick()
    {
        CountClick countClick = new(new ClickCounter());

        Assert.Equal(1, countClick.Execute());
        Assert.Equal(2, countClick.Execute());
    }
}
