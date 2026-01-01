using IdentityService.Models.Login;
using IdentityService.Models.Menus;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace IdentityService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MenuController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _config;

        public MenuController(UserManager<ApplicationUser> userManager, IConfiguration config, ApplicationDbContext context, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _context = context;
            _roleManager = roleManager;
            _config = config;
                 

        }

        [Authorize]
        [HttpGet("menus")]
        public async Task<IActionResult> GetMenus()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var user = await _userManager.FindByIdAsync(userId);
            var roles = await _userManager.GetRolesAsync(user);

            var role = await _roleManager.FindByNameAsync(roles.First());

            var menus = await _context.Security
                .Where(s => s.RoleId == role.Id)
                .Include(s => s.Menu)
                    .ThenInclude(m => m.SubMenus)
                .Select(s => s.Menu)
                .ToListAsync();

            return Ok(menus);
        }


        //[HttpGet("my-menu")]
        //public async Task<IActionResult> GetMyMenu()
        //{
        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //    if (string.IsNullOrEmpty(userId))
        //        return Unauthorized();

        //    var roleIds = await _context.UserRoles
        //        .Where(x => x.UserId == userId)
        //        .Select(x => x.RoleId)
        //        .ToListAsync();

        //    if (!roleIds.Any())
        //        return Ok(new List<object>());

        //    var menu = await (
        //        from s in _context.Security
        //        join m in _context.Menus on s.MenuId equals m.menuId
        //        join sm in _context.SubMenus on s.MenuId equals sm.menuId into smGroup
        //        from sm in smGroup.DefaultIfEmpty()
        //        where roleIds.Contains(s.RoleId) && s.CanView
        //        select new
        //        {
        //            MenuName = m.moduleNmae,
        //            SubMenuName = sm != null ? sm.submodule : null
        //        }
        //    ).ToListAsync();

        //    return Ok(menu);
        //}


        //[HttpPost]
        //public async Task<IActionResult> CreateMenu(Menu model)
        //{
        //    _context.Menus.Add(model);
        //    await _context.SaveChangesAsync();
        //    return Ok("Menu created");
        //}
        //[HttpGet("submenus")]
        //[Authorize]
        //public async Task<IActionResult> GetAllSubMenus()
        //{
        //    var submenus = await _context.SubMenus
        //        .Select(sm => new
        //        {
        //            sm.subMenuId,
        //            sm.menuId,
        //            sm.isActive,
        //            sm.createdBy,
        //            sm.createdDate
        //        })
        //        .ToListAsync();

        //    return Ok(submenus);
        //}


        //[HttpPost]
        //public async Task<IActionResult> CreateSubMenu(Submenu model)
        //{
        //    _context.SubMenus.Add(model);
        //    await _context.SaveChangesAsync();
        //    return Ok("submenu created");
        //}
    }
}
