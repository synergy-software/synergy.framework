# Synergy.Behaviours.Testing nuget packages

Here is the documentation of the `Synergy.Behaviours.Testing` nuget package.

Find package on nuget:
- [Synergy.Behaviours.Testing](https://www.nuget.org/packages/Synergy.Behaviours.Testing/)

## Link scenarios to requirements

Tag a scenario with `@satisfies:<Requirement>` to link it to the requirement it verifies, e.g. a business rule kept in code as a static member:

```gherkin
@satisfies:CalculatorRules.AddingReturnsTheSumOfBothNumbers
Scenario: Add two numbers
```

The generator turns the tag into:

- `[Xunit.Trait("Satisfies", "CalculatorRules.AddingReturnsTheSumOfBothNumbers")]`, so the scenarios of one requirement can be run on their own
  (e.g. `dotnet test -- --filter-trait "Satisfies=CalculatorRules.AddingReturnsTheSumOfBothNumbers"`),
- a `Satisfies(CalculatorRules.AddingReturnsTheSumOfBothNumbers);` call at the start of the test, so the build fails when the requirement is renamed or removed,
  and "Find Usages" on the requirement lists its scenarios next to the code that implements it.

The requirement is written as C# code, so its type has to be visible in the feature namespace: keep it in the same namespace,
add a global using (`<Using Include="..." />` in the test project) or write its full name in the tag. A scenario can carry several `@satisfies:` tags.

**Example:** [Calculator.feature](Synergy.Behaviours.Tests/Samples/Calculator.feature) generates [Calculator.Feature.verified.cs](Synergy.Behaviours.Tests/Samples/Calculator.Feature.verified.cs).
