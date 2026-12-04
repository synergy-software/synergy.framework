using System;
using JetBrains.Annotations;

namespace Synergy.Contracts.Requirements
{
    /// <summary>
    /// Allows to create technical (non-functional) requirement verification conditions and checks,
    /// e.g. rules coming from Architecture Decision Records.
    /// </summary>
    /// <remarks>
    /// Works like <see cref="Business"/>, but a violated technical rule is a programmer or configuration error,
    /// so <see cref="Requirement.Throws(string)"/> throws <see cref="TechnicalRuleViolationException"/>.
    /// </remarks>
    public static class Technical
    {
        /// <summary>
        /// Gets rule with description only.
        /// </summary>
        /// <param name="title">Technical rule title.</param>
        /// <returns>Rule container that can be detailed and evaluated.</returns>
        [MustUseReturnValue]
        public static Principle Rule(string title)
            => new Principle(title);

        /// <summary>
        /// Starts requirement evaluation with a precondition.
        /// </summary>
        /// <param name="preCondition">Precondition value that controls whether requirement should be evaluated.</param>
        /// <param name="expression">Captured caller expression of <paramref name="preCondition" />.</param>
        /// <returns>Precondition builder.</returns>
        [MustUseReturnValue]
        public static Precondition When(bool preCondition, [System.Runtime.CompilerServices.CallerArgumentExpression("preCondition")] string? expression = null)
            => new Precondition(preCondition);

        /// <summary>
        /// Creates requirement without precondition.
        /// </summary>
        /// <param name="condition">Requirement condition.</param>
        /// <returns>Requirement builder.</returns>
        [MustUseReturnValue]
        public static Requirement Requires(bool condition)
            => new Requirement(condition);

        /// <summary>
        /// Marks the expression as the place where the technical rule is implemented, without checking it.
        /// Lets "Find Usages" on the rule lead to every place that implements it.
        /// </summary>
        /// <typeparam name="T">The type of the annotated value.</typeparam>
        /// <param name="source">The value produced by the code that implements the rule.</param>
        /// <param name="principle">The technical rule implemented by the expression.</param>
        /// <returns>The source value unchanged.</returns>
        /// <remarks>
        /// Only a <see cref="Principle"/> can be passed, so a typo or a removed rule breaks the build.
        /// Inside a LINQ query translated by a provider (e.g. Entity Framework Core) remove the call from the expression tree first
        /// with <c>Synergy.Documentation.Annotations.AnnotationEraser.Erase()</c>.
        /// </remarks>
        public static T Satisfies<T>(this T source, Principle principle)
            => source;

        /// <summary>
        /// Represents precondition chain for technical requirements.
        /// </summary>
        public readonly struct Precondition : IPrecondition
        {
            private readonly PreconditionChain chain;

            /// <summary>
            /// Gets a value indicating whether all preconditions in the chain are met.
            /// </summary>
            public bool Met => this.chain.Met;

            /// <summary>
            /// Gets precondition description.
            /// </summary>
            public string? Comment => this.chain.Comment;

            /// <summary>
            /// Initializes precondition.
            /// </summary>
            /// <param name="preCondition">Current precondition result.</param>
            /// <param name="previous">Previous precondition in chain.</param>
            /// <param name="comment">Precondition description.</param>
            public Precondition(bool preCondition, IPrecondition? previous = null, string? comment = null)
                => this.chain = new PreconditionChain(preCondition, previous, comment);

            private Precondition(PreconditionChain chain)
                => this.chain = chain;

            /// <summary>
            /// Adds next precondition to the chain.
            /// </summary>
            /// <param name="preCondition">Next precondition result.</param>
            /// <returns>Updated precondition chain.</returns>
            [MustUseReturnValue]
            public Precondition And(bool preCondition)
                => new Precondition(preCondition, this, this.Comment);

            /// <summary>
            /// Sets description for current precondition chain.
            /// </summary>
            /// <param name="when">Precondition description.</param>
            /// <returns>Precondition chain with updated description.</returns>
            public Precondition this[string when]
                => new Precondition(this.chain.Described(when.OrFailIfWhiteSpace(nameof(when))));

            /// <summary>
            /// Creates requirement under this precondition.
            /// </summary>
            /// <param name="condition">Requirement condition.</param>
            /// <returns>Requirement builder.</returns>
            [MustUseReturnValue]
            public Requirement Requires(bool condition)
                => new Requirement(this, condition);

            /// <summary>
            /// Creates lazy requirement under this precondition.
            /// </summary>
            /// <param name="condition">Requirement predicate.</param>
            /// <returns>Requirement builder.</returns>
            [MustUseReturnValue]
            public Requirement Requires(Func<bool> condition)
                => new Requirement(this, condition);

            /// <inheritdoc />
            public override string ToString()
                => this.chain.ToString();
        }

        /// <summary>
        /// Represents technical requirement with optional precondition.
        /// </summary>
        public readonly struct Requirement : IRequirement
        {
            private readonly RequirementCheck check;

            /// <summary>
            /// Gets requirement description.
            /// </summary>
            public string? Comment => this.check.Comment;

            /// <summary>
            /// Gets a value indicating whether requirement is met.
            /// </summary>
            public bool Met => this.check.Met;

            /// <summary>
            /// Initializes requirement without precondition.
            /// </summary>
            /// <param name="condition">Requirement condition.</param>
            public Requirement(bool condition)
                : this(null, condition)
            {
            }

            /// <summary>
            /// Initializes requirement with precondition and eager condition.
            /// </summary>
            /// <param name="precondition">Precondition for requirement evaluation.</param>
            /// <param name="condition">Requirement condition.</param>
            public Requirement(Precondition? precondition, bool condition)
                : this(precondition, () => condition)
            {
            }

            /// <summary>
            /// Initializes requirement with precondition and lazy condition.
            /// </summary>
            /// <param name="precondition">Precondition for requirement evaluation.</param>
            /// <param name="condition">Requirement predicate.</param>
            /// <param name="comment">Requirement description.</param>
            public Requirement(Precondition? precondition, Func<bool> condition, string? comment = null)
                => this.check = new RequirementCheck((IPrecondition?)precondition, condition, comment);

            private Requirement(RequirementCheck check)
                => this.check = check;

            /// <summary>
            /// Sets description for requirement.
            /// </summary>
            /// <param name="rule">Requirement description.</param>
            /// <returns>Requirement with updated description.</returns>
            public Requirement this[string rule]
                => new Requirement(this.check.Described(rule.OrFailIfWhiteSpace(nameof(rule))));

            /// <summary>
            /// Throws <see cref="TechnicalRuleViolationException" /> with specified message when requirement is not met.
            /// </summary>
            /// <param name="message">Exception message.</param>
            public void Throws(string message)
                => this.Throws(new TechnicalRuleViolationException(message, this));

            /// <summary>
            /// Throws specified exception when requirement is not met.
            /// </summary>
            /// <param name="exception">Exception to throw.</param>
            public void Throws(Exception exception)
                => this.check.Throws(exception);

            /// <inheritdoc />
            public override string ToString()
                => this.check.ToString();
        }

        /// <summary>
        /// Represents technical rule metadata and entry points for checks.
        /// </summary>
        public readonly struct Principle : IPrinciple
        {
            /// <summary>
            /// Gets rule title.
            /// </summary>
            public string Title { get; }

            /// <summary>
            /// Gets optional rule description.
            /// </summary>
            public string? Description { get; }

            /// <summary>
            /// Initializes rule metadata.
            /// </summary>
            /// <param name="title">Rule title.</param>
            /// <param name="description">Optional rule description.</param>
            public Principle(string title, string? description = null)
            {
                this.Title = title;
                this.Description = description;
            }

            /// <inheritdoc />
            public override string ToString()
                => this.Title;

            /// <summary>
            /// Adds rule details.
            /// </summary>
            /// <param name="description">Rule description.</param>
            /// <returns>Updated rule metadata.</returns>
            public Principle Details(string description)
                => new Principle(this.Title, description.OrFailIfWhiteSpace(nameof(description)));

            /// <summary>
            /// Starts requirement evaluation with a precondition.
            /// </summary>
            /// <param name="preCondition">Precondition value.</param>
            /// <returns>Precondition builder.</returns>
            [MustUseReturnValue]
            public Precondition When(bool preCondition)
                => new Precondition(preCondition);

            /// <summary>
            /// Creates requirement without precondition.
            /// </summary>
            /// <param name="condition">Requirement condition.</param>
            /// <returns>Requirement builder.</returns>
            [MustUseReturnValue]
            public Requirement Requires(bool condition)
                => new Requirement(condition);

            /// <summary>
            /// Always throws the specified exception.
            /// </summary>
            /// <param name="exception">Exception to throw.</param>
            public void Throws(Exception exception)
                => throw exception;
        }
    }
}
