using EventEase.Models;

namespace EventEase.Services;

public class UserStateService
{
    public User? CurrentUser { get; private set; }

    public bool IsLoggedIn => CurrentUser != null;

    public void Login(User user)
    {
        CurrentUser = new User
        {
            Username = user.Username,
            Forename = user.Forename,
            Surname = user.Surname,
            Address = user.Address
        };
    }

    public void Logout()
    {
        CurrentUser = null;
    }
}