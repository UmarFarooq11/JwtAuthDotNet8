using JwtAuth.Api.Models;

namespace JwtAuth.Api.Services;

public static class UserService
{
    public static List<User> Users = new()
    {
        new User { Id = 1, Username = "admin", Password = "admin123", Role = "Admin" },
        new User { Id = 2, Username = "user",  Password = "user123",  Role = "User" }
    };

    public static User? ValidateUser(string username, string password)
    {
        return Users.FirstOrDefault(
            x => x.Username == username && x.Password == password
        );
    }
}
