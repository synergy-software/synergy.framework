using System;

namespace Synergy.Contracts.Requirements
{
    /// <summary>
    /// Base exception thrown when a rule of any kind is violated.
    /// </summary>
    /// <remarks>
    /// Catch a derived type to tell the rule kinds apart:
    /// <see cref="BusinessRuleViolationException"/> is an expected user error (e.g. HTTP 409),
    /// <see cref="TechnicalRuleViolationException"/> is a programmer or configuration error (fail fast, e.g. HTTP 500).
    /// </remarks>
    public abstract class RuleViolationException : Exception
    {
        /// <summary>
        /// Gets the violated requirement.
        /// </summary>
        public IRequirement Requirement { get; }

        /// <summary>
        /// Initializes the exception.
        /// </summary>
        /// <param name="message">Exception message.</param>
        /// <param name="requirement">The violated requirement.</param>
        protected RuleViolationException(string message, IRequirement requirement) : base(message)
        {
            this.Requirement = requirement;
        }
    }
}
