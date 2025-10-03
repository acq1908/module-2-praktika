```csharp
using System;
using System.Collections.Generic;
using System.Linq;

public class User
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
}

public class UserManager
{
    private List<User> _users = new List<User>();

    public void AddUser(User user)
    {
        if (!_users.Any(u => u.Email == user.Email))
            _users.Add(user);
    }

    public void RemoveUser(string email)
    {
        var user = _users.FirstOrDefault(u => u.Email == email);
        if (user != null)
            _users.Remove(user);
    }

    public void UpdateUser(string email, string name, string role)
    {
        var user = _users.FirstOrDefault(u => u.Email == email);
        if (user != null)
        {
            user.Name = name;
            user.Role = role;
        }
    }

    public void PrintAllUsers()
    {
        foreach (var user in _users)
            Console.WriteLine($"{user.Name}, {user.Email}, {user.Role}");
    }
}
```
