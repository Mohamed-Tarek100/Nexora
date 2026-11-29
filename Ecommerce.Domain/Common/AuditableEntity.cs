using System;
using System.Collections.Generic;
using System.Text;

namespace Ecommerce.Domain.Common
{
    public class AuditableEntity
    {
        public Guid Id { get; }

        protected AuditableEntity() { }
        protected AuditableEntity(Guid id)
        {
            Id = id == Guid.Empty ? Guid.NewGuid() : id;
        }

        public DateTimeOffset CreatedAtUtc { get; set; }
        public string? CreatedBy { get; set; }

        public DateTimeOffset LastModifiedUtc { get; set; }
        public string? LastModifiedBy { get; set; }
    }
}
