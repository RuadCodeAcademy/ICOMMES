using ICOMMES.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ICOMMES.Services
{
   public class UserService
    {
        IEnumerable<User> _users { get; set; } = new List<User>();

        Dictionary<string, string> _singedUsers = new Dictionary<string, string>();
     
        public void Register (User user)
        {
            _users.Append(user);
        }

        public string Login(string email, string password)
        {
            Random random = new Random();
            var token = random.Next().ToString();

            _singedUsers.Add(email, token);

            return token;
        }

        public void logout (string token)
        {
            _singedUsers.Remove(token);
            Console.WriteLine("logout");
        }



        public void SendRequest(string token)
        {
            if (!singed.ContainsKey(token))
            {
                Console.WriteLine("Invalid token");
                return;
            }

            if (_rateLimits[token] <= 0)
            {
                Console.WriteLine("Rate limit exceeded ❌");
                return;
            }

            _rateLimits[token]--;

            Console.WriteLine($"Request success ✅ | Remaining: {_rateLimits[token]}
}
