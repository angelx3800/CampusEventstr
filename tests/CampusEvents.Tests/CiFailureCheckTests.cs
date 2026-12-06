using Xunit;

namespace CampusEvents.Tests;

public class CiFailureCheckTests
{
    [Fact]
    public void DeliberateFailureForCiCheck()
    {
        Assert.True(false, "Intentional failure to verify the CI release gate.");
    }
}