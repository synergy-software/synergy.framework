namespace Synergy.Contracts.Requirements
{
    /// <summary>
    /// Represents requirement of a rule of any kind.
    /// </summary>
    /// <remarks>
    /// <see cref="object.ToString"/> returns the requirement description, e.g. <c>WHEN precondition THEN requirement</c>.
    /// </remarks>
    public interface IRequirement
    {
        /// <summary>
        /// Gets requirement description.
        /// </summary>
        string? Comment { get; }

        /// <summary>
        /// Gets a value indicating whether requirement is met.
        /// </summary>
        bool Met { get; }
    }
}
