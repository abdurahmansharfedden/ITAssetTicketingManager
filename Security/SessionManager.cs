using ITAssetTicketingManager.Models;

namespace ITAssetTicketingManager.Security;

public static class SessionManager
{
    public static Staff? CurrentUser { get; private set; }

    public static bool IsAuthenticated => CurrentUser != null;

    public static void Login(Staff user)
    {
        CurrentUser = user;
    }

    public static void Logout()
    {
        CurrentUser = null;
    }
}