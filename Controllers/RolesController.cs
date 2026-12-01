using App.Data;
using App.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize]
public class RolesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
    }

    public RolesController(ApplicationDbContext context, UserManager<AppUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        if (_context.Users.Count() == 1)
        {
            var me = await _userManager.FindByIdAsync(GetUserId());
            if (me != null && !await _userManager.IsInRoleAsync(me, "Bibliotekarz"))
            {
                await _userManager.AddToRoleAsync(me, "Bibliotekarz");
            }
        }
        return View();
    }
}
