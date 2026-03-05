using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using MyMVCApplication.Models;
using Microsoft.AspNetCore.Identity;
using AutoMapper;
using MyMVCApplication.Entities;



// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MyMVCApplication.Controllers
{
    //[Area("Accounts")]
    public class AccountController : Controller
    {
        private readonly IMapper _mapper;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        public AccountController(IMapper mapper, UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> loginManager)
        {
            _mapper = mapper;
            _userManager = userManager;
            _signInManager = loginManager;
        }

        //GET: /<controller>/

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(UserRegistrationModel userModel)
        {
            if (!ModelState.IsValid)
            {
                return View(userModel);
            }
            var user = _mapper.Map<ApplicationUser>(userModel);
            var result = await _userManager.CreateAsync(user, userModel.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.TryAddModelError(error.Code, error.Description);
                }
                return View(userModel);
            }

            
            
            result = await _userManager.AddToRoleAsync(user, "Visitor");
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.TryAddModelError(error.Code, error.Description);
                }
                return View(userModel);
            }
            var signInResult = await _signInManager.PasswordSignInAsync(user, userModel.Password, true, true);
            if (!signInResult.Succeeded)
            {
                return View(userModel);
            }

            HomeController.SetUserLoggedIn(true);
            
            
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(UserLoginModel userModel)
        {
            if (!ModelState.IsValid)
            {
                return View(userModel);
            }
            //var user = _mapper.Map<ApplicationUser>(userModel);
            var user = await _userManager.FindByEmailAsync(userModel.Email);
            //var result = await _userManager.CreateAsync(user, userModel.Password);
            //if (!result.Succeeded)
            //{
            //    foreach (var error in result.Errors)
            //    {
            //        ModelState.TryAddModelError(error.Code, error.Description);
            //    }
            //    return View(userModel);
            //}



            //result = await _userManager.AddToRoleAsync(user, "Visitor");
            //if (!result.Succeeded)
            //{
            //    foreach (var error in result.Errors)
            //    {
            //        ModelState.TryAddModelError(error.Code, error.Description);
            //    }
            //    return View(userModel);
            //}
            var signInResult = await _signInManager.PasswordSignInAsync(user, userModel.Password, true, true);
            if (!signInResult.Succeeded)
            {
                return View(userModel);
            }

            HomeController.SetUserLoggedIn(true);


            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        [HttpPost]
        public async Task<IActionResult> LogOut()
        {
            await _signInManager.SignOutAsync();
            ViewData["LogStatus"] = null;
            return RedirectToAction("index", "home");
        }
    }

    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<UserRegistrationModel, ApplicationUser>()
                .ForMember(u => u.UserName, opt => opt.MapFrom(x => x.Email));
        }
    }
}
