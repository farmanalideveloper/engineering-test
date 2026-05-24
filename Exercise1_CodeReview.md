# Exercise 1 — Code Review for `CodeToReview.cs`

## Summary
The intent of the code is clear (generate a list of people, then do simple filtering/name operations), but the current implementation has multiple correctness issues (including compile errors), time/date logic bugs, and several maintainability/style concerns. I’d recommend addressing compilation first, then tightening the date/age rules and random generation, and finally improving API design (immutability, naming, and defensive checks).

## High-priority (correctness / bugs)

### Does not compile
- `using System.Collegctions.Generic;` → typo; should be `System.Collections.Generic`.
- `People.DOB` is `DateTimeOffset` but the constructor parameter is `DateTime` and assigns directly (`DOB = dob;`) which is not a valid assignment.

### Random logic bug: always returns "Bob"
- In `GetPeople`, `random.Next(0, 1)` will always return `0` because the upper bound is exclusive. This means the code always sets `name = "Bob"`.
  - Suggestion: use `random.Next(0, 2)` or `random.NextDouble() < 0.5`.

### `Random` re-created inside the loop
- `var random = new Random();` inside a tight loop can produce repeated values due to same seed timing and is unnecessarily expensive.
  - Suggestion: create a single `Random` instance outside the loop (or use `Random.Shared` in .NET 6+).

### Age/date calculation is incorrect and inconsistent
- Uses `356` days/year in multiple places (`30 * 356`, `random.Next(18, 85) * 356`). This is likely a typo for 365.
- Even with 365, using days-to-years conversion is error-prone. Better: `DateTimeOffset.UtcNow.AddYears(-age)`.
- Mixes local time (`DateTime.Now`) with UTC (`DateTime.UtcNow`) and also mixes `DateTime` with `DateTimeOffset`.

### `GetBobs(bool olderThan30)` condition is reversed
- Code uses `x.DOB >= now - 30 years` when the flag is `olderThan30`. That condition matches *younger* than 30.
  - If the goal is “older than 30”, it should be `x.DOB <= now - 30 years`.

### Exception handling loses information
- Catching `Exception e` then throwing `new Exception("Something failed in user creation")`:
  - Loses original exception details and stack trace.
  - The variable `e` is unused.
  - Suggestion: either remove try/catch or throw with inner exception (`throw new Exception("...", e);`) or rethrow (`throw;`).

### `GetMarried` length check is a no-op
- Inside `if ((p.Name.Length + lastName).Length > 255)`, the substring result is not returned or assigned.
- The length check itself is incorrect: `(p.Name.Length + lastName).Length` is invalid logic (it’s mixing `int` and `string`).
  - Suggestion: build the full name string once, then truncate/validate and return the truncated string.

## Medium-priority (API design / maintainability)

### Naming and structure
- `People` should likely be singular (`Person`) and represent a single entity.
- `BirthingUnit` name is surprising for a general utility. If domain-specific, consider a more precise name; if not, something neutral like `PeopleFactory` or `PersonGenerator`.
- Namespace `Utility.Valocity.ProfileHelper` is oddly specific; consider aligning to the project’s domain layout.

### Encapsulation and mutability
- `GetPeople` returns the private `_people` list directly. Callers can mutate internal state.
  - Suggestion: return `IReadOnlyList<People>` or `IEnumerable<People>` and/or return a copy.

### Method behavior / side effects
- `GetPeople(int i)` appends to `_people` each call; calling it twice will grow the list again. This may be intentional, but surprising.
  - Suggestion: consider clearing or generating a new list and returning it.

### Input validation / null handling
- `People(string name, DateTime dob)` doesn’t validate `name` or sensible DOB bounds.
- `GetMarried(People p, string lastName)` will throw on null `p`/`lastName`.
- `lastName.Contains("test")` is likely a debugging artifact and also is case-sensitive.

### Unused/private method
- `GetBobs` is private and unused. Either remove it, or use it.

## Style / readability
- Inconsistent indentation and brace placement (e.g., `People` class closing braces).
- XML docs are present but don’t match reality (e.g., `MaxItemsToRetrieve`, param name mismatch `j` vs `i`, return type in comment says `List<object>`).
- Comments contain typos (“dandon”, “Dont”).

## Suggested rewrite direction (high level)
- Fix compilation issues first (usings, correct `DOB` type usage).
- Make `People` immutable (`record` or readonly properties) if appropriate.
- Use `Random.Shared` and `DateTimeOffset.UtcNow.AddYears(-age)` for DOB.
- Separate responsibilities: generation vs storage vs queries. Consider making generation method return a new collection rather than mutating `_people`.

---

If you want, I can provide a small patch that fixes the compile errors and the most severe logic bugs while keeping the overall structure the same—but for the exercise, I’ve treated this as PR review feedback only.
