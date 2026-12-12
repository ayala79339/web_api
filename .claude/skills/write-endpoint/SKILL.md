---
name: write-endpoint
description: Write or fix a REST endpoint in this ASP.NET Core project, through every layer (DTO, repository, service, AutoMapper, controller, DI). Use when adding, changing or reviewing a controller action, route or API resource, e.g. "add an endpoint", "תוסיפי נקודת קצה", "תכתוב endpoint", "GET/POST/PUT/DELETE ל...".
---

# Write an endpoint

Before writing, read the files of the resource being changed in each layer. Reuse what exists and change only what the endpoint needs. If the request leaves a business rule open (who may call it, what counts as a duplicate), ask.

## Route and status codes

New controllers use `[Route("api/[controller]")]` with a plural noun. Put no verbs in the path: the HTTP method is the verb. Do not rename existing routes unless asked, because `wwwroot/login.js` hardcodes them.

| Action | Route | Success | Failure |
|---|---|---|---|
| List | `GET api/categories` | 200, `[]` when empty | |
| One | `GET api/categories/{id}` | 200 | 404 |
| Create | `POST api/categories` | 201 with `CreatedAtAction` | 400 invalid, 409 duplicate |
| Update | `PUT api/categories/{id}` | 204 | 400, 404 |
| Delete | `DELETE api/categories/{id}` | 204 | 404 |

Filters and paging go in the query string (`[FromQuery]`), never in a GET body. Use `{id:int}` for integer ids.

## Steps

The examples add get-by-id, create and update to categories.

**1. DTO** (`DTO/`): positional records, `XxxDTORequest` in and `XxxDTOResponse` out. Never accept or return an entity, and never put a password in a response.

```csharp
public record CategoryDTORequest([Required, StringLength(50)] string CategoryName);
public record CategoryDTOResponse(int Id, string CategoryName);
```

Put `[Required]` on every mandatory field, numbers included: this is the project's convention. On a non-nullable `int` or `decimal` it does not catch a missing value, which becomes 0, so for ids and quantities combine it with a range: `[Required, Range(1, int.MaxValue)] int Quantity`.

**2. Repository** (interface and class): data access only, async all the way.

```csharp
public async Task<Category?> GetById(int id)
{
    return await appContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
}
public async Task<Category> Add(Category category)
{
    await appContext.Categories.AddAsync(category);
    await appContext.SaveChangesAsync();
    return category;
}
public async Task Update(Category category)
{
    appContext.Categories.Update(category);
    await appContext.SaveChangesAsync();
}
```

If the response DTO has a field from a related entity, load it: `.Include(p => p.Category)`, or `.Include(o => o.OrderItems).ThenInclude(i => i.Product)`. Without it the field is silently null.

**3. Service** (interface and class): business rules go here. It takes and returns entities, not DTOs or HTTP results.

```csharp
public async Task<Category?> GetById(int id) => await _repo.GetById(id);
public async Task<Category> Add(Category category) => await _repo.Add(category);
public async Task Update(Category category) => await _repo.Update(category);
```

**4. Mapping** (`Services/MappingProfile.cs`): one map per direction used. Reading needs `Entity → Response`, writing needs `Request → Entity`. Nested DTOs need their own maps. For a flattened constructor parameter use `ForCtorParam`.

```csharp
CreateMap<Category, CategoryDTOResponse>();
CreateMap<CategoryDTORequest, Category>();
```

**5. Controller**: thin. Map, call the service, choose the status code. No `DbContext`, no business logic.

```csharp
[HttpGet("{id:int}")]
public async Task<ActionResult<CategoryDTOResponse>> Get(int id)
{
    Category? category = await _service.GetById(id);
    if (category == null)
        return NotFound();
    return _mapper.Map<CategoryDTOResponse>(category);
}

[HttpPost]
public async Task<ActionResult<CategoryDTOResponse>> Post([FromBody] CategoryDTORequest request)
{
    Category added = await _service.Add(_mapper.Map<Category>(request));
    return CreatedAtAction(nameof(Get), new { id = added.Id }, _mapper.Map<CategoryDTOResponse>(added));
}

[HttpPut("{id:int}")]
public async Task<IActionResult> Put(int id, [FromBody] CategoryDTORequest request)
{
    Category? category = await _service.GetById(id);
    if (category == null)
        return NotFound();
    _mapper.Map(request, category);
    await _service.Update(category);
    return NoContent();
}
```

- `[ApiController]` already returns 400 for an invalid DTO, so do not check `ModelState`.
- Return a record, not a tuple: tuple fields serialize as `{}`. For a paged list use a record with `Items` and `TotalCount`.
- If a POST response shows related data, call `GetById` after adding so that `Include` loads it.

**6. Registration** (`web_api/Program.cs`): for a new resource, `AddScoped` both the service and the repository.

## Verify

A missing registration or map compiles and fails only at runtime, so building is not enough.

1. Run `dotnet build web_api.slnx`.
2. Run the app and call the endpoint: the success case, an id that does not exist, and an invalid body. Check the response body as well as the status code.
3. POST, PUT and DELETE change the developer's real database. Ask before calling them with valid data, or use a temporary database.
4. Stop the app you started. Report what was tested and what was not.

If this fixed an entry under "Known gaps" in `CLAUDE.md`, remove the entry.
