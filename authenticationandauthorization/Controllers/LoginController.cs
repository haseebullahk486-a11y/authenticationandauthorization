using authenticationandauthorization.Data;
using authenticationandauthorization.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace authenticationandauthorization.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        private readonly UserManager<User> userManager;
        private readonly SignInManager<User> signInManager;
        private readonly MyDbContext context;
        public LoginController(MyDbContext _Context ,UserManager<User> _userManager,SignInManager<User> _signInManager )
        {
            context = _Context;
            userManager = _userManager;
            signInManager = _signInManager;
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(User user)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    //Create User
                    var createuserl = await userManager.CreateAsync(user , user.Password);
                    // check CreateUser True Or Not 
                    if (createuserl.Succeeded)
                    {
                        //Assign Role User ,Admin ,Manager etc..
                        var assignrole = await userManager.AddToRoleAsync(user, "Customer");
                        // check Assign Role True Or Not 
                        if (assignrole.Succeeded)
                        {
                            // Login Redirect to action 
                            var login = await signInManager.PasswordSignInAsync(user, user.Password, false, false);
                            // check login ture or not 
                            if (login.Succeeded)
                            {
                                return RedirectToAction("Login");
                            }
                            else
                            {
                                TempData["Error"] = "Login Failed";
                                return View();
                            }
                        }
                        else
                        {
                            TempData["Error"] = " Assign Role Failed";
                                    return View();
                        }
                    }
                    else
                    {
                        TempData["Error"] = $"Create new user Failed. ";
                                return View();
                    }
                }
                else
                {
                    return View();  
                }
            }
            catch (Exception ex)
            {
              
                return View();
            }
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(User user)
        {
            // check Email is same or not 
            var data = await context.users.SingleOrDefaultAsync(x => x.Email == user.Email);
            // check password same or not
            var login = await signInManager.PasswordSignInAsync(data.UserName, user.Password, false, false);
            // check Email Password same then Redirect to this action
            if (login.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                TempData["Error"] = "Email/Password is incorrect";
                return View();
            }
        }
        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
    }
}
