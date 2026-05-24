# Submission Notes (Valocity Engineering Recruitment Test)

## Exercise 1 — Code Review
- Review feedback is in [Exercise1_CodeReview.md](Exercise1_CodeReview.md).
- I treated [CodeToReview.cs](CodeToReview.cs) as a PR review artifact and did not modify it (per the exercise objective).

## Exercise 2 — Gilded Rose Kata
### What I changed
- Refactored `UpdateQuality()` in [src/GildedRose.Console/Program.cs](src/GildedRose.Console/Program.cs) into a clearer per-item rule implementation.
- Implemented the new requirement: items whose name starts with `"Conjured"` degrade in quality twice as fast as normal items.
  - Before sell-by: -2 quality/day
  - After sell-by: -4 quality/day
- Preserved existing constraints:
  - Quality never negative
  - Quality never above 50 for non-legendary items
  - "Sulfuras" remains at quality 80 and never changes

### Tests
- Added xUnit tests in [src/GildedRose.Tests/GildedRoseKataTests.cs](src/GildedRose.Tests/GildedRoseKataTests.cs) covering:
  - Normal item behavior
  - Post-sell-by behavior
  - Aged Brie
  - Backstage passes
  - Sulfuras
  - Conjured items

### Assumptions
- "Conjured" detection is name-based: `Name.StartsWith("Conjured", OrdinalIgnoreCase)`.
- Conjured behavior is applied to items not otherwise treated as special by exact-name rules.

## Generative AI usage
- Tool used: GitHub Copilot (model: GPT-5.2).
- Used for:
  - Structuring PR-style review feedback for Exercise 1.
  - Drafting a safe refactor approach for `UpdateQuality()` and identifying edge cases.
  - Generating initial test cases for the kata rules.
- I validated the changes by running the provided unit tests (`dotnet test` via VS Code test runner) and ensuring behavior matches the kata rules.
