using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DontForget.Tests;

/// <summary>Starts Deployagram, then Kafka and the Schema Registry, once for the test run, and stops them at the end.</summary>
[TestClass]
public static class TestRun
{
    public static DontForgetRunFixture Run { get; } = new DontForgetRunFixture();

    [AssemblyInitialize]
    public static Task StartAsync(TestContext context) => Run.InitializeAsync();

    [AssemblyCleanup]
    public static Task StopAsync() => Run.DisposeAsync();
}
