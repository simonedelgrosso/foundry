using System.Diagnostics.CodeAnalysis;

using Foundry.Domain.Enums;
using Foundry.Domain.Exceptions;

namespace Foundry.Domain.Models
{
    public class Project
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public ProjectCategory Category { get; private set; }
        public bool IsArchived { get; private set; }

        public Project(string name, string description, ProjectCategory category)
        {
            UpdateDetails(name, description, category);
        }

        #region private methods
        
        private void EnsureNotArchived()
        {
            if (IsArchived)
            {
                throw new InvalidOperationException("Cannot modify an archived project.");
            }
        }

        private void EnsureArchived()
        {
            if (!IsArchived)
            {
                throw new InvalidOperationException("Project is not archived.");
            }
        }

        #endregion

        [MemberNotNull(nameof(Name))]
        public void SetName(string name)
        {
            EnsureNotArchived();
            ValidateName(name);
            Name = name;
        }

        private static void ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new DomainValidationException("Argument cannot be null or empty.", nameof(name));
            }
            if (name.Length > 255)
            {
                throw new DomainValidationException("Argument cannot exceed 255 characters.", nameof(name));
            }
        }

        [MemberNotNull(nameof(Description))]
        public void SetDescription(string description)
        {
            EnsureNotArchived();
            ValidateDescription(description);
            Description = description;
        }

        private static void ValidateDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new DomainValidationException("Argument cannot be null or empty.", nameof(description));
            }
        }

        public void SetCategory(ProjectCategory category)
        {
            EnsureNotArchived();
            ValidateCategory(category);
            Category = category;
        }

        private static void ValidateCategory(ProjectCategory category)
        {
            if (!Enum.IsDefined(category))
            {
                throw new DomainValidationException($"Invalid project category: {category}.", nameof(category));
            }
        }

        [MemberNotNull(nameof(Name), nameof(Description))]
        public void UpdateDetails(string name, string description, ProjectCategory category)
        {
            EnsureNotArchived();
            ValidateName(name);
            ValidateDescription(description);
            ValidateCategory(category);

            Name = name;
            Description = description;
            Category = category;
        }

        public void Archive()
        {
            EnsureNotArchived();
            this.IsArchived = true;
        }

        public void Restore()
        {
            EnsureArchived();
            this.IsArchived = false;
        }
    }
}
