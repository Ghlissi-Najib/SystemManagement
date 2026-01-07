using JetBrains.Annotations;
using ManagementSystem.Products;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace ManagementSystem.Categories
{
    public class Category : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public virtual Guid? TenantId { get; set; }

        public virtual Guid? ParentCategoryId { get; set; }

        [NotNull]
        public virtual string Name { get; set; }

        [CanBeNull]
        public virtual string Description { get; set; }

        [NotNull]
        public virtual string Code { get; set; }

        public virtual bool IsActive { get; set; }

        public virtual int DisplayOrder { get; set; }

        // Navigation Properties
        public virtual Category ParentCategory { get; set; }
        public virtual ICollection<Category> SubCategories { get; private set; }
        public virtual ICollection<Product> Products { get; private set; }

        protected Category()
        {
        }

        public Category(
            Guid id,
            [NotNull] string name,
            [NotNull] string code,
            Guid? parentCategoryId = null,
            [CanBeNull] string description = null,
            bool isActive = true,
            int displayOrder = 0)
        {
            Id = id;
            Name = Check.NotNullOrWhiteSpace(name, nameof(name));
            Code = Check.NotNullOrWhiteSpace(code, nameof(code));
            ParentCategoryId = parentCategoryId;
            Description = description;
            IsActive = isActive;
            DisplayOrder = displayOrder;

            SubCategories = new Collection<Category>();
            Products = new Collection<Product>();
        }
    }
}