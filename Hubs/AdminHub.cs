using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace DosyaYonetimPortal.Hubs
{
    [Authorize(Roles = "Admin")]
    public class AdminHub : Hub
    {
    }
}