using System;
using System.Collections.Generic;

namespace CECWebApp.Domain.Entities
{
    public partial class UserRole
    {
        public UserRole()
        {
            WebAppUsers = new HashSet<WebAppUser>();
        }

        public int UserRoleId { get; set; }
        public string UserRoleName { get; set; } = null!;

        public virtual ICollection<WebAppUser> WebAppUsers { get; set; }
    }
}
