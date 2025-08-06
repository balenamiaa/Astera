namespace Astera.Tests.Integration;

/// <summary>
/// Defines a "test collection" for all integration tests.
/// By using a collection fixture, we're telling xUnit to create a single instance of `ApplicationFactory`
/// that will be shared across all test classes in this collection.
/// This is the idiomatic way to handle expensive, shared setup logic.
/// The `ApplicationFactory` and its associated services (like WireMockServer) will be initialized only once
/// for the entire test run, rather than once per test class.
/// This significantly improves performance and avoids race conditions during parallel test execution.
/// </summary>
[CollectionDefinition("Integration Tests")]
public sealed class TestCollection : ICollectionFixture<ApplicationFactory>
{
    // This class has no code, and is never created. Its purpose is simply
    // to be the place to apply [CollectionDefinition] and all the
    // ICollectionFixture<> interfaces.
}
