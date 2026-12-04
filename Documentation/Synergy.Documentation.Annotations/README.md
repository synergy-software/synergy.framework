# Synergy.Documentation.Annotations

`Synergy.Documentation.Annotations` contains lightweight source annotations and fluent helpers for making important reasoning visible next to code. It can be used on its own or together with [`Synergy.Documentation`](https://www.nuget.org/packages/Synergy.Documentation/).

**NuGet:** [Synergy.Documentation.Annotations](https://www.nuget.org/packages/Synergy.Documentation.Annotations/)

**License:** MIT

**Target frameworks:** .NET Standard 2.0 (including .NET Framework 4.6.1+), .NET 8, and .NET 10

## Install

```shell
dotnet add package Synergy.Documentation.Annotations
```

## Add explanatory comments as code

The `Note` extension methods let you attach short explanations to expressions while leaving the expression's value unchanged:

```csharp
using System.Collections.Generic;
using Synergy.Documentation.Annotations;

var capacity = 10.Because("the expected item count is known");
var items = new List<string>(capacity);

if (items.Count == 0)
    items.DoNothing("there are no items to process");
```

These helpers are intended for readability, not logging or runtime validation: they return the source value unchanged. Keep explanations focused on the reason or constraint that is not obvious from the code. Available helpers include `Comment`, `Because`, `Then`, `But`, `Therefore`, `Otherwise`, `Moreover`, `Reference`, `Satisfies`, `DoNothing`, `DoNotThrowException`, and `And`.

**Example tests:** [NoteTests.ShowOff and CommentsTests](../Synergy.Documentation.Tests/Comments/NoteTests.cs).
These examples do not generate a separate output file; the annotations explain the code without changing its result.

## Use annotations inside LINQ queries

A LINQ provider that translates queries (e.g. Entity Framework Core) does not know the annotation methods and fails when it meets one inside a lambda.
`AnnotationEraser.Erase(expression)` returns the expression tree without `Note` calls and `Satisfies` extensions (such as `Business.Satisfies` and `Technical.Satisfies` from `Synergy.Contracts`).
With Entity Framework Core 7 or newer, call it from a query expression interceptor:

```csharp
public sealed class AnnotationEraserInterceptor : IQueryExpressionInterceptor
{
    public Expression QueryCompilationStarting(Expression queryExpression, QueryExpressionEventData eventData)
        => AnnotationEraser.Erase(queryExpression);
}

// when configuring the DbContext
options.AddInterceptors(new AnnotationEraserInterceptor());
```

Then a rule can be marked where it is implemented, also inside a query:

```csharp
locations.OrderBy(location => location.Name.Satisfies(LocationsRules.LocationsAreListedInNameOrder))
```

**Example tests:** [AnnotationEraserTests](../Synergy.Documentation.Tests/Comments/AnnotationEraserTests.cs).

## Associate a type with its source file

`CodeFilePathAttribute` captures a source file path at compile time. The main `Synergy.Documentation` package can use it with `CodeFile.For<T>()` to locate the file containing a type:

```csharp
using Synergy.Documentation.Annotations;

[CodeFilePath]
public class MyDocumentedType
{
}
```

The attribute is conditional on the `DOCUMENTATION` compilation symbol. Define that symbol in the project where the annotated type is compiled if you need to retrieve its path:

```xml
<PropertyGroup>
  <DefineConstants>$(DefineConstants);DOCUMENTATION</DefineConstants>
</PropertyGroup>
```

Without that symbol, the compiler omits the attribute application, and `CodeFile.For<T>()` cannot find a source path for the type.

**Example test:** [README.Generate](../../Architecture/Synergy.Architecture.Tests/Docs/README.Generate.cs) uses `CodeFile.For<SequenceDiagramSamples>()` to locate the [annotated sample type](../../Architecture/Synergy.Architecture.Tests/Samples/SequenceDiagramSamples.cs).
**Result:** [Architecture README](../../Architecture/README.md), which embeds the located source code. The attribute itself does not generate a file.

## Examples

The feature sections above link to the corresponding tests and any generated results. For tests that produce API listings, dependency reports, TODO inventories and composed documents, see the [Documentation package guide](../Synergy.Documentation/README.md).
