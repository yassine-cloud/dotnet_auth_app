using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TP5.Data;
using TP5.Models;

namespace TP5.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;

        public AccountController(UserManager<ApplicationUser> userManager, ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public IActionResult GetAllUsers()
        {
            var users = _userManager.Users;
            return View(users);
        }

        public IActionResult PanierParUser()
        {
            var currentuser = _userManager.GetUserId(User);
            var pro = _context.Paniers
                .Where(c => c.UserID == currentuser)
                .ToList();
            return View(pro);
        }
    }
}
