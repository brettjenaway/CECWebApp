namespace CECWebApp.API.Models
{
    // model to return details of user during authentication
    public class WebAppUserDto
    {
        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserFullName { get; set; }
        public string UserRole { get; set; }

        // constructor
        public WebAppUserDto(int userId, string userName, string userFullName, string userRole)
        {
            UserId = userId;
            UserName = userName;
            UserFullName = userFullName;
            UserRole = userRole;
        }

    }

}
