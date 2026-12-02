using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Synergy.Documentation.Annotations;

/// <summary>
/// Removes annotation calls (<see cref="Note"/> methods and any <c>Satisfies</c> extension) from an expression tree,
/// so a LINQ provider that translates the tree (e.g. Entity Framework Core) never meets them.
/// </summary>
/// <remarks>
/// An annotation returns its source unchanged, so the call is replaced by its source expression.
/// Entity Framework Core: call <see cref="Erase"/> from an <c>IQueryExpressionInterceptor.QueryCompilationStarting</c>
/// registered with <c>AddInterceptors()</c>.
/// </remarks>
public static class AnnotationEraser
{
    private static readonly Visitor visitor = new Visitor();

    /// <summary>Returns the expression tree without annotation calls.</summary>
    /// <param name="expression">The expression tree to clean.</param>
    /// <returns>The same tree when it holds no annotation, otherwise a copy without them.</returns>
    public static Expression Erase(Expression expression)
        => visitor.Visit(expression)!;

    private static bool IsAnnotation(MethodInfo method)
        => method.IsStatic
           && method.IsDefined(typeof(ExtensionAttribute), inherit: false)
           && (method.DeclaringType == typeof(Note) || method.Name == "Satisfies")
           && method.GetParameters().FirstOrDefault()?.ParameterType == method.ReturnType;

    private class Visitor : ExpressionVisitor
    {
        protected override Expression VisitMethodCall(MethodCallExpression node)
            => IsAnnotation(node.Method)
                ? this.Visit(node.Arguments[0])!
                : base.VisitMethodCall(node);
    }
}
