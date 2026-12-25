using Microsoft.AspNetCore.Mvc;
using ktptpmql.Models;
using ktptpmql.Services;

namespace ktptpmql.Controllers;

public class AdminController : Controller
{
    private readonly KetQuaService _service;

    public AdminController(KetQuaService service)
    {
        _service = service;
    }

    private bool IsAdmin() => HttpContext.Session.GetString("IsAdmin") == "true";

    public IActionResult Index(string? search)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");

        var data = _service.GetAll();
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            data = data.Where(x =>
                x.MaSinhVien.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                x.HoTen.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        ViewData["Search"] = search;
        return View(data);
    }

    [HttpGet]
    public IActionResult Create()
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");
        return View(new KetQuaThi { NgaySinh = DateTime.Today, NgayThi = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(KetQuaThi model)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");
        if (!ModelState.IsValid) return View(model);
        _service.Add(model);
        TempData["Success"] = "Đã thêm kết quả thi thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");
        var item = _service.GetById(id);
        return item == null ? NotFound() : View(item);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(KetQuaThi model)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");
        if (!ModelState.IsValid) return View(model);
        if (!_service.Update(model)) return NotFound();
        TempData["Success"] = "Đã cập nhật kết quả thi thành công.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        if (!IsAdmin()) return RedirectToAction("Login", "Account");
        _service.Delete(id);
        TempData["Success"] = "Đã xóa kết quả thi.";
        return RedirectToAction(nameof(Index));
    }
}
