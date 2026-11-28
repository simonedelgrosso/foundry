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
            SetName(name);
            SetDescription(description);
            SetCategory(category);
            this.IsArchived = false;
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
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new DomainValidationException("Argument cannot be null or empty.", nameof(name));
            }
            if (name.Length > 255)
            {
                throw new DomainValidationException("Argument cannot exceed 255 characters.", nameof(name));
            }
            this.Name = name;
        }

        [MemberNotNull(nameof(Description))]
        public void SetDescription(string description)
        {
            EnsureNotArchived();
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new DomainValidationException("Argument cannot be null or empty.", nameof(description));
            }
            this.Description = description;
        }

        public void SetCategory(ProjectCategory category)
        {
            EnsureNotArchived();
            if (!Enum.IsDefined(category))
            {
                throw new DomainValidationException($"Invalid project category: {category}.", nameof(category));
            }
            this.Category = category;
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
