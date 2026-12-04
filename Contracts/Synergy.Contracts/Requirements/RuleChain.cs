using System;

namespace Synergy.Contracts.Requirements
{
    /// <summary>
    /// Precondition chain behaviour shared by all rule kinds (<see cref="Business"/>, <see cref="Technical"/>).
    /// </summary>
    internal readonly struct PreconditionChain
    {
        private readonly IPrecondition? previous;
        private readonly bool met;

        public string? Comment { get; }

        public PreconditionChain(bool met, IPrecondition? previous, string? comment)
        {
            this.met = met;
            this.previous = previous;
            this.Comment = comment;
        }

        public bool Met => (this.previous?.Met ?? true) && this.met;

        public PreconditionChain Described(string when)
            => new PreconditionChain(this.Met, this.previous, when);

        public override string ToString()
        {
            string precondition = this.Comment ?? "__PRECONDITION__";

            if (this.previous == null)
                return $"WHEN {precondition}";

            return $"{this.previous} AND {precondition}";
        }
    }

    /// <summary>
    /// Requirement behaviour shared by all rule kinds (<see cref="Business"/>, <see cref="Technical"/>).
    /// </summary>
    internal readonly struct RequirementCheck
    {
        private readonly IPrecondition? precondition;
        private readonly Func<bool> condition;

        public string? Comment { get; }

        public RequirementCheck(IPrecondition? precondition, Func<bool> condition, string? comment)
        {
            this.precondition = precondition;
            this.condition = condition;
            this.Comment = comment;
        }

        public bool Met
        {
            get
            {
                if (this.precondition?.Met == false)
                    return true;

                return this.condition.Invoke();
            }
        }

        public RequirementCheck Described(string rule)
            => new RequirementCheck(this.precondition, this.condition, rule);

        public void Throws(Exception exception)
        {
            if (this.Met == false)
                throw exception;
        }

        public override string ToString()
        {
            string requirement = this.Comment ?? "__REQUIREMENT__";

            if (this.precondition != null)
                return $"{this.precondition} THEN {requirement}";

            return requirement;
        }
    }
}
