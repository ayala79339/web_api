---
name: write-tests
description: Write or review xUnit tests in this ASP.NET Core project, both unit tests (Moq) and integration tests (LocalDB). Use when adding, changing or reviewing tests, or when new code needs coverage, e.g. "add tests", "write a unit test", "תוסיף טסטים", "תכתוב בדיקות ל...".
---

# Write tests

Before writing, read the code under test and the existing test class for it. Test what the code should do. If a test reveals a bug, report it; do not write the test to match the bug.

## Where a test goes

All tests are in the one `Tests` project.

| Code | Folder | Replace with a mock |
|---|---|---|
| Controller | `UnitTests` | Services. Use the real `MappingProfile`, so that a missing map fails the test |
| Service | `UnitTests` | Repositories |
| Repository logic | `UnitTests` | `AppDbContext` |
| `Include`, SQL translation, constraints, collation | `IntegrationTests` | Nothing. Use a separate test database |

The mocks run LINQ in memory, so a unit test cannot show that an `Include` is missing. Add an integration test for that.

Name the class after the class it tests: `UserServiceTests`, or `UserServiceIntegrationTests`.

## Structure

- Name tests `Method_Scenario_ExpectedResult`: `GetById_UnknownId_ReturnsNull`. Leave out the scenario only when there is nothing special about it.
- Mark the three steps in every test with `// Arrange`, `// Act` and `// Assert` comments, separated by blank lines. These comments are the one exception to the clean code rule about comments.
- Use `[Fact]` only, not `[Theory]`.
- Test one behavior. Several assertions are fine when they describe the same result, such as a page's items and its total count.
- In unit tests, create the data, the mock and the tested object inside each test, so that the whole test can be read in one place.
- Tests must pass in any order. Never depend on data from another test.

```csharp
[Fact]
public async Task GetById_UnknownId_ReturnsNull()
{
    // Arrange
    var users = new List<User> { new User { Id = 1, Email = "dana@test.com" } };
    var mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
    mockContext.Setup(c => c.Users).ReturnsDbSet(users);
    var userRepository = new UserRepository(mockContext.Object);

    // Act
    var result = await userRepository.GetById(99);

    // Assert
    Assert.Null(result);
}
```

`ReturnsDbSet` comes from the `Moq.EntityFrameworkCore` package. The mock needs the options because `AppDbContext` has no empty constructor, and every mocked `DbSet` must be `virtual`.

## Assertions

- Use xUnit's own `Assert`. Do not add an assertion library.
- Prefer the specific assertion, because it explains the failure: `Assert.Equal`, `Assert.Empty`, `Assert.Single`, `Assert.IsType`, not `Assert.True(a == b)`.
- `Assert.Same` checks that it is the same object, `Assert.Equal` that the values are equal.
- Use `await Assert.ThrowsAsync<T>` for async code, with the exact exception type.
- Use `Verify` when the call itself is the behavior, such as `Times.Never` after a rejected sign-up.

## Integration tests

- Put the database in a `DatabaseFixture` that creates it with `EnsureCreated` in the constructor and deletes it with `EnsureDeleted` in `Dispose`. Test classes receive it through `IClassFixture<DatabaseFixture>`.
- Use a separate LocalDB database with a unique name for each fixture, never the real `shop_proj`, because the fixture deletes it and test classes run in parallel.
- Tests in one class share the database, so use different data, such as another email, in each test.
- After saving, call `ChangeTracker.Clear()` on the context before reading back, or EF returns the object from memory instead of the database.

## What to cover

The success case, nothing found, invalid or boundary input, and a failure in the layer below when it matters.

## Existing tests

The `protect-tests` hook blocks changes to existing tests while C# code has uncommitted changes. Do not work around it: explain which test should change and why. New test files are allowed.

Never weaken, skip or delete a failing test to make the run pass.

## Verify

1. Run the new class: `dotnet test web_api.slnx --filter "FullyQualifiedName~UserServiceTests"`.
2. Check that the test can fail: ask what change in the code would break it. If none would, the test is worthless.
3. Run `dotnet test web_api.slnx`. Integration tests need LocalDB; without it, filter on `UnitTests`.
4. Report what passed, what failed and what did not run.
