using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CECWebApp.Domain.Entities;

namespace CECWebApp.Domain.Interfaces
{
    public interface IWebAppUserRepository
    {
        Task<bool> IsUserNameExistAsync(string userName);
        Task<WebAppUser?> GetWebAppUserByUserNameAsync(string userName);
        Task AddWebAppUserAsync(WebAppUser webAppUser);
        Task<bool> SaveChangesAsync();
    }
}
