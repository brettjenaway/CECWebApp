using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using CECWebApp.Domain.Entities;
using CECWebApp.Domain.Interfaces;
using CECWebApp.Infrastructure.Data;

namespace CECWebApp.Infrastructure.Repositories
{
    public class WebAppUserRepository : IWebAppUserRepository
    {
        private readonly CECWebAppDBContext _context;
        public WebAppUserRepository(CECWebAppDBContext context)
        {
            _context = context;
        }

        // add a new user to the CECWebApp database
        public async Task AddWebAppUserAsync(WebAppUser webAppUser)
        {
            await _context.WebAppUsers.AddAsync(webAppUser);
        }

        // get a user from the CECWebApp database
        public async Task<WebAppUser?> GetWebAppUserByUserNameAsync(string userName)
        {
            var webAppUser = await _context.WebAppUsers.FirstOrDefaultAsync(u => u.WebAppUserName == userName);
            return webAppUser;
        }

        // confirm user is in the CECWebApp database
        public async Task<bool> IsUserNameExistAsync(string userName)
        {
            return await _context.WebAppUsers.AnyAsync(u => u.WebAppUserName == userName);
        }

        // save changes to the CECWebApp database
        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() >= 0;
        }

    }
}
