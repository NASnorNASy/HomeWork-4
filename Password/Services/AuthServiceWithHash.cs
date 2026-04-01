using Password.DTOs;
using Password.Models;
using Password.Services.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace Password.Services
{
    public class AuthServiceWithHash : IAuthService
    {
        List<User> users_list = new List<User>
        {
            new User
            {
                Id = 1,
                Email = "hethr@gmail.com",
                Password = null,
                PasswordHash = "c8578adf166e6e22e6ac9549bc8466579b347afee0f816a77566c55ccbc51c04",
                PasswordSalt = "V8yGau1ncx8G2njbxWKbv04m2jh3PZ"
            },
        };
        int id = 1;
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

        public void Register(RegisterDto obj)
        {
            Random random = new Random();
            var salt = Return_random_salt(random.Next(chars.Length));
            var user = new User
            {
                Id = id++,
                Email = obj.Email,
                Password = obj.Password,
                PasswordHash = Return_hash_password(obj.Password),
                PasswordSalt = salt
            };
            users_list.Add(user);
            id++;
        }

        public List<User> GetAllUsers()
        {
            return users_list;
        }

        public User Login(LoginDto obj)
        {
            string hashPassword = Return_hash_password(obj.Password);
            var user = users_list.FirstOrDefault(u_tmp => u_tmp.Email.Equals(obj.Email) && u_tmp.PasswordHash.Equals(hashPassword));
            return user;
        }

        private string Return_hash_password(string pass)
        {
            using (SHA256 hasher = SHA256.Create())
            {
                byte[] bytes = hasher.ComputeHash(System.Text.Encoding.UTF8.GetBytes(pass));
                StringBuilder builder = new StringBuilder();
                foreach(var elem in bytes)
                {
                    builder.Append(elem.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private string Return_random_salt(int count_of_nums)
        {
            
            var line = new StringBuilder();

            for (int i = 0;  i < count_of_nums; i++)
            {
                line.Append(chars[new Random().Next(chars.Length)]);
            }
            return line.ToString();
        }
    }
}
