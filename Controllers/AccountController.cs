using Microsoft.AspNetCore.Mvc;

namespace ktptpmql.Controllers;

public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Login(string tenDangNhap, string matKhau, string? returnUrl)
    {
        if (tenDangNhap == "admin" && matKhau == "admin123")
        {
            HttpContext.Session.SetString("IsAdmin", "true");
            return RedirectToAction("Index", "Admin");
        }

        ViewData["Error"] = "Tên đăng nhập hoặc mật khẩu không đúng.";
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}
