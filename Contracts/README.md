<!-- WARNING: Generated file. Do NOT modify it manually - edit Synergy.Contracts.Test/Docs/README.tt and run README.Generate -->

# Synergy.Contracts

`Synergy.Contracts` helps you write code that says - and checks - what it expects. It has two parts:

1. **Design by Contract** (`Fail` class) - one-line checks of preconditions, postconditions and invariants
   that stop the program as soon as a caller breaks the contract of a method. Also known as *defensive programming*,
   *guard clauses* or *fail fast*.
2. **Requirements as Code** (`Business` and `Technical` classes) - business rules and technical (non-functional) rules
   kept in code as named, documented objects, checked where they apply, and linked to the code and the tests that implement them.
   Related ideas: *executable specification*, *living documentation*, *requirements traceability*.

**NuGet:** [Synergy.Contracts](https://www.nuget.org/packages/Synergy.Contracts/)

**License:** MIT

**Target frameworks:** .NET Framework 4.7.2, .NET Framework 4.8, .NET 8 and .NET 10

```shell
dotnet add package Synergy.Contracts
```

All examples below are compiled and run by the tests in
[ReadmeExamples.cs](Synergy.Contracts.Test/Docs/ReadmeExamples.cs).

---

# Part 1: Design by Contract

## The idea

Design by Contract (DbC), also known as contract programming or programming by contract, is an approach for designing software
introduced by Bertrand Meyer. If a class provides some functionality through a method, the method has a contract:
it expects that certain criteria are met before it runs (**preconditions**), it guarantees certain results after it runs
(**postconditions**) and it keeps its object in a valid state (**invariants**).
When a 'client' does not meet the contract of a 'supplier' it receives an exception.

DbC helps us develop more reliable software. During the development phase, when we integrate components
(simply: when we call a method of another class), we may violate a contract and receive the exception - this is what it is for.
If you encounter such a case, you simply need to conform to the contract of the 'supplier' class.

Contract checks are compiled into your code and checked also in production, not only during development.
All contract violations should be found during development but... sometimes life shows that they are not.
When it happens, you know more when you see `Argument 'firstName' is whitespace.` in the logs
instead of a `NullReferenceException` thrown somewhere far away from the real cause.

Every failed check throws `DesignByContractViolationException`.
If everything is done properly, this exception is never seen in production - it signals a bug, not a user error.

## Preconditions

Check the arguments at the beginning of the method, one check per line, and keep an empty line after the checks:

```csharp
public Customer(string firstName, string lastName, string? email = null)
{
    Fail.IfArgumentWhiteSpace(firstName);
    Fail.IfArgumentWhiteSpace(lastName);
    Fail.IfTooLong(lastName, 100);

    this.FirstName = firstName;
    this.LastName = lastName;
    this.Email = email;
}
```

`new Customer("John", " ")` throws `DesignByContractViolationException` with the message `Argument 'lastName' is whitespace.`

> On .NET 8 and .NET 10 the name of the checked argument is captured automatically (`[CallerArgumentExpression]`).
> On .NET Framework pass it explicitly: `Fail.IfArgumentWhiteSpace(firstName, nameof(firstName));`

## Fluent checks

Fluent checks are extension methods that return the checked value, so the check and the assignment fit in one line:

```csharp
public Order(Customer customer, IReadOnlyCollection<string> lines)
{
    this.Customer = customer.OrFail();
    this.Lines = lines.OrFailIfCollectionEmpty();
    this.Number = "ORD-" + customer.LastName.OrFailIfWhiteSpace().ToUpperInvariant();
}
```

`new Order(null, lines)` throws with the message `'customer' is null; and it shouldn't be;`

## Conditions with your own message

Use `Fail.IfTrue` / `Fail.IfFalse` with a `Violation` message for any other condition.
`Violation.Of()` formats the message only when the check fails, so a passing check costs no string formatting:

```csharp
Fail.IfTrue(amount < 0, Violation.Of("Amount ({0}) cannot be negative", amount));
Fail.IfFalse(percent is >= 0 and <= 100, Violation.Of("Percent ({0}) must be between 0 and 100", percent));
```

## Code that should never be reached

`Fail.Because()` returns the exception, so you `throw` it yourself and the compiler knows the code path ends there:

```csharp
switch (method)
{
    case PaymentMethod.Card:
        return "card";
    case PaymentMethod.Transfer:
        return "bank transfer";
    default:
        throw Fail.BecauseEnumOutOfRange(method);
}
```

Use `throw Fail.Because("Not implemented yet");` (or `Fail.Because("message {0}", arg)`) for any other unreachable path.

## Collections, dates, identifiers, enums and casting

```csharp
Fail.IfCollectionEmpty(emails);
Fail.IfCollectionContainsNull(emails);
Fail.IfCollectionContainsDuplicate(ids);
Fail.IfCollectionContains(emails, email => !email.Contains('@'), Violation.Of("Every email must contain '@'"));

Fail.IfEmpty(orderId);                      // Guid.Empty
Fail.IfNotDate(deliveryDate);               // DateTime with a time part
Fail.IfNotEqual(PaymentMethod.Card, method);
Fail.IfEnumNotDefined(method);

var card = payment.CastOrFail<string>();
Fail.IfWhitespace(card);
```

## All checks

| Area | Statement checks (`Fail.If...`) | Fluent checks (return the value) |
|------|---------------------------------|----------------------------------|
| Nullability | `IfArgumentNull`, `IfNull`, `IfNotNull` | `OrFail`, `NotNull`, `FailIfNull`, `CanBeNull` |
| Booleans | `IfTrue`, `IfFalse` | |
| Strings | `IfArgumentEmpty`, `IfArgumentWhiteSpace`, `IfEmpty`, `IfWhitespace`, `IfTooLong`, `IfTooLongOrWhitespace` | `OrFailIfWhiteSpace`, `OrFailIfTooLong` |
| Collections | `IfCollectionEmpty`, `IfCollectionContainsNull`, `IfCollectionContainsDuplicate`, `IfCollectionContains`, `IfCollectionDoesNotContain`, `IfCollectionsAreNotEquivalent` | `OrFailIfCollectionEmpty` |
| Equality | `IfArgumentEqual`, `IfEqual`, `IfNotEqual` | `FailIfEqual`, `FailIfNotEqual` |
| Dates (`DateTime`, `DateTimeOffset`) | `IfEmpty`, `IfNotDate` | `FailIfEmpty`, `FailIfNotDate` |
| Guid | `IfArgumentEmpty`, `IfEmpty` | `FailIfEmpty` |
| Enums | `IfEnumNotDefined` | `FailIfEnumOutOfRange`, `CastEnumOrFail` |
| Casting | `IfNotCastable`, `IfNullOrNotCastable` | `CastOrFail`, `AsOrFail` |
| Unreachable code | `throw Fail.Because(...)`, `throw Fail.BecauseEnumOutOfRange(value)` | |

The full list of methods and overloads is in the public API description:
[Api.of.Synergy.Contracts.DotNet10_0.verified.md](Synergy.Contracts.Test/Architecture/Public/Api.of.Synergy.Contracts.DotNet10_0.verified.md).

## Rules we love to share

- consider each method separately - what contract this method has
- check method arguments for contract violation at the beginning of your method (preconditions)
- keep an empty line after the precondition checks
- keep each contract check one line long - do not disturb your code coverage
- do not unit test the contracts
- use them with `[NotNull]` and `[CanBeNull]` attributes (or C# nullable reference types)
- mainly concentrate on preconditions but do not forget about postconditions and invariants
- trust the contract - if a method is marked as `[NotNull]` you don't need to test it... but of course you can

## Nullability

The most commonly occurring exception in the .NET world is `NullReferenceException`, so have a strategy for nulls:

- 80% (maybe 90%) of the code assumes that an argument, property or variable is `[NotNull]` (should never be null),
- nullable arguments are always marked with `[CanBeNull]` (or `?` with nullable reference types enabled),
- every public method checks its `[NotNull]` arguments with `Fail`.

The checks carry [ReSharper code annotations](https://www.jetbrains.com/help/resharper/Code_Analysis__Code_Annotations.html)
(`[AssertionMethod]`, `[ContractAnnotation]`) and .NET nullability attributes, so static analysis knows that the value
is not null after the check.

---

# Part 2: Requirements as Code

## The idea

Requirements usually live in documents, tickets and people's heads, and drift away from the code.
Requirements as Code keeps each rule **in code, as a named object**, and connects it with everything around it:

- a **rule catalog** - a static class per area with one field per rule: title and details in plain language,
- the **check** - the rule throws when it is broken, with a message for the user and a description of the broken requirement,
- the **implementation** - `.Satisfies(rule)` marks the code that implements a rule without checking it,
- the **tests** - Gherkin scenarios tagged with `@satisfies:Rule` (see [Synergy.Behaviours.Testing](../Behaviours/README.md)),
- the **report** - rules can be found by reflection, so a report can list every rule with its code and its scenarios.

Because the rule is a C# member, a renamed or removed rule breaks the build, and "Find Usages" on the rule shows
every place that checks, implements or tests it.

There are two kinds of rules. They have the same API and differ only in the exception they throw:

| Kind | Source | Broken rule means | Exception | Typical handling |
|------|--------|-------------------|-----------|------------------|
| `Business` | business analysis, domain experts | an expected user error | `BusinessRuleViolationException` | show the message, e.g. HTTP 409 Conflict |
| `Technical` | Architecture Decision Records, non-functional requirements | a programmer or configuration error | `TechnicalRuleViolationException` | fail fast and log, e.g. HTTP 500 |

Both exceptions derive from `RuleViolationException`.

## Rule catalogs

```csharp
public static class AccountRules
{
    public static readonly Business.Principle BalanceCannotBeNegative = Business
        .Rule("Account balance cannot be negative")
        .Details("A withdrawal is rejected when it would bring the balance below zero.");

    public static readonly Business.Principle WithdrawalCannotExceedLimit = Business
        .Rule("Withdrawal cannot exceed the limit")
        .Details("When a withdrawal limit is set, the withdrawn amount must be less than or equal to the limit.");
}

public static class DateTimeRules
{
    public static readonly Technical.Principle DatesAreStoredInUtc = Technical
        .Rule("Dates are stored in UTC")
        .Details("ADR 021: every DateTime persisted in the database has DateTimeKind.Utc.");
}
```

## Checking rules

A check reads like the rule: an optional precondition (`When`, `And`), the requirement (`Requires`) and the error (`Throws`).
The optional `["..."]` indexers describe the precondition and the requirement in plain language:

```csharp
public void Withdraw(decimal amount, DateTime now)
{
    AccountRules.WithdrawalCannotExceedLimit
                .When(this.WithdrawalLimit != null)["Withdrawal limit is set"]
                .Requires(amount <= this.WithdrawalLimit)["Amount must be <= Withdrawal limit"]
                .Throws($"Amount ({amount}) exceeds the withdrawal limit ({this.WithdrawalLimit})");

    AccountRules.BalanceCannotBeNegative
                .Requires(this.Balance - amount >= 0)["Balance after withdrawal must be >= 0"]
                .Throws($"Amount ({amount}) exceeds the balance ({this.Balance})");

    DateTimeRules.DatesAreStoredInUtc
                 .Requires(now.Kind == DateTimeKind.Utc)["Date must be in UTC"]
                 .Throws($"Withdrawal date kind is {now.Kind}, expected Utc");

    this.Balance -= amount;
    this.LastWithdrawal = now;
}
```

Withdrawing 150 with a limit of 100 throws `BusinessRuleViolationException`:

- `Message`: `Amount (150) exceeds the withdrawal limit (100)`
- `Requirement.ToString()`: `WHEN Withdrawal limit is set THEN Amount must be <= Withdrawal limit`

Withdrawing with a local time throws `TechnicalRuleViolationException` with the message `Withdrawal date kind is Local, expected Utc`.

More ways to build a check:

- `Business.Rule("...")` / `Technical.Rule("...")` - start with the rule title only; `.Throws(new NotImplementedException())`
  marks a rule that is known but not implemented yet,
- `Business.Requires(condition)` / `Business.When(condition)` - a check without a rule object,
- `.When(a).And(b)` - several preconditions; the requirement is evaluated only when all of them are met,
- `.Requires(() => condition)` - a lazy requirement, evaluated only when the preconditions are met,
- `.Throws(new MyException(...))` - throw your own exception instead of the default one.

## Handling broken rules

Catch the base `RuleViolationException`, or the derived types to tell the rule kinds apart:

```csharp
private static int StatusCodeFor(Exception exception)
    => exception switch
    {
        BusinessRuleViolationException => 409, // expected user error - show the message to the user
        TechnicalRuleViolationException => 500, // programmer or configuration error - fail fast and log
        DesignByContractViolationException => 500,
        _ => 500
    };
```

`RuleViolationException.Requirement` describes the broken requirement (`WHEN ... THEN ...`) for logs.

## Marking the code that implements a rule

Not every rule is a check. Often the rule is simply *how the code works* - a filter, a sort order, a mapping.
`.Satisfies(rule)` returns the value unchanged and only marks the place where the rule is implemented:

```csharp
var active = customers.Where(customer => (!customer.IsDeleted).Satisfies(CustomerRules.DeletedCustomersAreHidden))
                      .Select(customer => customer.LastName)
                      .ToArray();
```

Only a `Business.Principle` or a `Technical.Principle` can be passed, so a typo or a removed rule breaks the build.
Inside a LINQ query translated by a provider (e.g. Entity Framework Core) remove the calls from the expression tree with
`AnnotationEraser.Erase()` from [Synergy.Documentation.Annotations](../Documentation/Synergy.Documentation.Annotations/README.md).

## Linking scenarios to rules

Tag a Gherkin scenario with `@satisfies:AccountRules.WithdrawalCannotExceedLimit`.
[Synergy.Behaviours.Testing](../Behaviours/README.md) turns the tag into an xUnit trait and a `Satisfies(...)` call,
so the scenarios of one rule can be run on their own and the build fails when the rule is renamed or removed.

## Finding all rules

Both rule kinds implement `IPrinciple` (`Title`, `Description`), so a report or an architecture test can find every rule:

```csharp
var rules = new[] { typeof(AccountRules), typeof(DateTimeRules), typeof(CustomerRules) }
            .SelectMany(catalog => catalog.GetFields(BindingFlags.Public | BindingFlags.Static))
            .Where(field => typeof(IPrinciple).IsAssignableFrom(field.FieldType))
            .Select(field => (IPrinciple)field.GetValue(null)!)
            .Select(rule => rule.Title)
            .ToArray();
```

## Design by Contract or a rule?

| | Design by Contract (`Fail`) | Requirements as Code (`Business`, `Technical`) |
|-|-----------------------------|-----------------------------------------------|
| Protects | the contract of a method or class | a rule that somebody asked for |
| Broken by | a bug in the calling code | a user (business rule) or a bug / configuration (technical rule) |
| Named and documented | no - the check is the documentation | yes - title and details in a rule catalog |
| Linked to tests and reports | no | yes - `Satisfies`, `@satisfies:` tags, `IPrinciple` |
| Exception | `DesignByContractViolationException` | `BusinessRuleViolationException`, `TechnicalRuleViolationException` |
