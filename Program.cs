using ICOMMES.Models;
using ICOMMES.Services;

namespace ICOMMES
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UserService userService = new UserService();

           
            var user = new User
            {
                Email = "test@mail.com",
                Password = "12345"
            };

            userService.Register(user);
            Console.WriteLine("User registered");

            
            var token = userService.Login(user.Email, user.Password);
            Console.WriteLine($"User logged in. Token: {token}");

            
            userService.logout(token);
        }
    }
}
