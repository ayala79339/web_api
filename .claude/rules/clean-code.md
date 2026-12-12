---
paths:
  - "**/*.cs"
  - "web_api/wwwroot/**/*.{js,html}"
---

# Clean code

Apply these rules to code you write or change. Do not reformat or rename unrelated code along the way; mention it instead.

## All code

- Names say what the thing is, in correctly spelled English: `isEmailTaken`, not `degel` or `flag`. Existing misspelled routes and element ids (`check_strengh`, `pass_strengh`) stay unless a rename is requested, because the server and the frontend both use them.
- One method does one thing. Return early instead of nesting `if`s.
- Do not repeat logic that exists: password strength belongs in `IPasswordService`, not in a second copy.
- Replace unexplained numbers and strings with a named constant.
- Comments explain why, not what. Leave no commented-out code, unused `using`s, unused variables or empty scaffolding comments.
- Keep solutions as simple as the task allows. Add no layers, packages or options that nothing uses.

## C#

- Types, methods, properties and record parameters are `PascalCase`; locals and parameters `camelCase`; private fields `_camelCase` and `readonly`; interfaces start with `I`.
- One public type per file, named like the file. A request/response DTO pair may share a file.
- Await all I/O. No `.Result`, `.Wait()` or `async void`.
- Nullability is honest: a method that may find nothing returns `T?`, and its caller handles null. Do not silence warnings with `!`. Add no new compiler warnings.
- Dependencies arrive through the constructor as interfaces. Never `new` a service or repository.
- Use `ILogger`, not `Console.WriteLine`. Never log passwords.
- Do not catch an exception only to hide it.

## JavaScript

- `const` by default, `let` when reassigned, never `var` or an undeclared variable.
- Functions and variables are `camelCase`. Functions called from HTML `onclick` must be renamed in both files together.
- Check `response.ok` or the status before reading the body. Use `throw` for errors only, not to report success.
- Put user data on the page with `textContent`, not `innerHTML`.

## Secrets

No passwords, tokens or keys in any file tracked by git. Use User Secrets or environment variables.

For the structure of an endpoint across the layers, use the `write-endpoint` skill.
