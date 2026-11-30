using System;
using System.Collections.Generic;

namespace CECWebApp.Domain.Entities
{
    public partial class WebAppUser
    {
        public int WebAppUserId { get; set; }
        public string WebAppUserName { get; set; } = null!;
        public string WebAppUserFullName { get; set; } = null!;
        public string UserPasswordHash { get; set; } = null!;
        public byte[] UserPasswordSalt { get; set; } = null!;
        public int? WebAppUserRoleId { get; set; }

        public virtual UserRole? WebAppUserRole { get; set; }
    }
}
