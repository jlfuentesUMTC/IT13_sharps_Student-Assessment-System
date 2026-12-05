using App.BLL.Managers;
using App.DAL.Interfaces;
using App.DAL.Repositories;

namespace App.BLL.Infrastructure
{
    public static class AppServices
    {
        public static AuthManager Auth { get; private set; }

         static AppServices()
         {
             IUserRepository users = new UserRepository();
             Auth = new AuthManager(users);
         }
     }
}
