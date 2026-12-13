---
paths:
  - "web_api/Controllers/**/*.cs"
  - "web_api/wwwroot/**/*.js"
  - "DTO/**/*.cs"
---

# REST API

How the API should look from the outside. For the steps of writing an endpoint, use the `write-endpoint` skill.

## Routes

- A resource is a plural noun under `api/`: `api/products/{id}`. The HTTP method is the verb, so the path has none.
- `GET` never changes data. `PUT` replaces a resource and `DELETE` removes it; repeating either leaves the same result.
- Filters, sorting and paging are query parameters: `api/products?minPrice=10&page=2`.
- An action that is not create, read, update or delete may be a verb under its resource: `POST api/users/login`.

## Status codes

| Code | When |
|---|---|
| 200 | A read succeeded. An empty list is 200 with `[]`, not 404 |
| 201 | Created; `CreatedAtAction` adds the `Location` header |
| 204 | An update or delete succeeded, with no body. Never for a failure |
| 400 | The input is invalid |
| 401 | Login failed. Same answer for an unknown email and a wrong password, so that it does not reveal who is registered |
| 404 | The requested id does not exist |
| 409 | It conflicts with existing data, such as an email already in use |
| 500 | An unexpected error only. Never return it on purpose |

## Bodies

- Accept and return DTOs, never entities. No response contains a password.
- JSON is camelCase, the ASP.NET Core default.
- Return errors as `ProblemDetails`, for example `Problem(detail: "Email is already in use", statusCode: 409)`, not as plain strings. `[ApiController]` already does this for invalid DTOs.

## Existing code that differs

- `users`, `orders` and `password` have no `api/` prefix.
- `users/loguppost`, `users/loginpost` and `password/check_strengh` do not follow the naming.
- Login returns 404 for an unknown email and 204 for a wrong password, instead of 401.
- Sign-up returns 400 with a plain string for an email in use, instead of 409.
- `PUT users/{id}` returns 200 instead of 204, gives 500 for an unknown id, and does not check the password strength.

Follow this rule in new code. Change the existing endpoints only when asked, and update `wwwroot/login.js` and the tests in the same change.
