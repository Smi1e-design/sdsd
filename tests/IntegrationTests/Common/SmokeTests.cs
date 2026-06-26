namespace Maza.IntegrationTests.Common;

public sealed class SmokeTests
{
    [Fact(Skip = "Requires package restore and containerized dependencies.")]
    public void Api_Should_Start_With_Containerized_Dependencies()
    {
    }
}

