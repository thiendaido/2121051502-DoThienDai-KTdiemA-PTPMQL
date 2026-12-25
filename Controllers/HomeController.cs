using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ktptpmql.Models;
using ktptpmql.Services;

namespace ktptpmql.Controllers;

public class HomeController : Controller
{
    private readonly KetQuaService _service;

    public HomeController(KetQuaService service)
    {
        _service = service;
    }

    public IActionResult Index()
    {
        return View(new TraCuuViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Index(TraCuuViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.ThongBao = "Vui lòng nhập đầy đủ thông tin và chọn đúng loại tra cứu.";
            return View(model);
        }

        var ketQua = _service.Find(model.MaSinhVien, model.NgaySinh!.Value, model.LoaiKyThi);
        if (ketQua == null)
        {
            model.KhongTimThay = true;
            model.ThongBao = "Không tìm thấy thông tin phù hợp. Vui lòng kiểm tra lại mã sinh viên, ngày sinh và loại kỳ thi.";
            return View(model);
        }

        model.KetQua = ketQua;
        model.ThongBao = null;
        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
