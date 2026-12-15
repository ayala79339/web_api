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
| Controller | `UnitTests` | Services. Use the real mapping from `TestMapper.Create()` |
| Service | `UnitTests` | Repositories |
| Repository logic | `UnitTests` | `AppDbContext` from `MockDb.Create()`, with `ReturnsDbSet` |
| `Include`, SQL translation, constraints, collation | `IntegrationTests` | Nothing. Inherit `DatabaseTest` |

The mocks run LINQ in memory, so a unit test cannot show that an `Include` is missing. Add an integration test for that.

Name the class after the class it tests: `UserServiceTests`, or `UserServiceIntegrationTests`.

## Structure

- Name tests `Method_Scenario_ExpectedResult`: `GetById_UnknownId_ReturnsNull`. Leave out the scenario only when there is nothing special about it.
- Arrange, act, assert, separated by blank lines and without `// Arrange` comments. A very short test may act inside the assertion.
- Test one behavior. Several assertions are fine when they describe the same result, such as a page's items and its total count.
- Create the mocks and the tested object in fields and the constructor when several tests share them. xUnit creates a new instance for every test.
- Tests must pass in any order. Never depend on data from another test.
- Put repeated test data in a private helper such as `CreateUser()`.

```csharp
[Fact]
public async Task GetById_UnknownId_ReturnsNull()
{
    _repository.Setup(r => r.GetById(It.IsAny<int>())).ReturnsAsync((Order?)null);

    Order? result = await _service.GetById(99);

    Assert.Null(result);
}
```

## Data-driven tests

Use `[Theory]` with `[InlineData]` when only the values differ. Use `[MemberData]` when a value cannot be a constant, such as a `decimal` or an object. Do not repeat a case that another test already covers.

## Assertions

- Use xUnit's own `Assert`. Do not add an assertion library.
- Prefer the specific assertion, because it explains the failure: `Assert.Equal`, `Assert.Empty`, `Assert.Single`, `Assert.IsType`, not `Assert.True(a == b)`.
- `Assert.Same` checks that it is the same object, `Assert.Equal` that the values are equal.
- Use `await Assert.ThrowsAsync<T>` for async code, with the exact exception type.
- Use `Verify` when the call itself is the behavior, such as `Times.Never` after a rejected sign-up.

## Integration tests

- `DatabaseTest` runs each test in a transaction that is rolled back, so do not clean up by hand.
- Save data with `SaveAndForget`. After acting, call `Context.ChangeTracker.Clear()` before reading back, or EF returns the object from memory instead of the database.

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
