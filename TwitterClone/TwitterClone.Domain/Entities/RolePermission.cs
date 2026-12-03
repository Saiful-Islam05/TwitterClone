using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TwitterClone.Domain.Entities
{
    public class RolePermission : BaseEntity
    {
        public RolePermission(Guid createdBy) : base(createdBy)
        {

        }

        public Guid RoleId { get; set; }
        public Role? Role { get; set; } = null;
        public Guid PermissionId { get; set; }
        public Permission? Permission { get; set; } = null;
    }
}
