namespace Tests.IntegrationTests
{
    // Classes in one collection share the database and do not run in parallel.
    [CollectionDefinition(Name)]
    public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
    {
        public const string Name = "Database";
    }
}
