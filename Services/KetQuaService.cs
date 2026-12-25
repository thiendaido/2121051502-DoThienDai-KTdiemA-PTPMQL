using ktptpmql.Models;

namespace ktptpmql.Services;

public class KetQuaService
{
    private readonly List<KetQuaThi> _data =
    [
        new() { Id = 1, MaSinhVien = "2121051502", HoTen = "Đỗ Thiện Đại", NgaySinh = new DateTime(2003, 9, 23), Lop = "DCCTCT66_07E", LoaiKyThi = "Chuẩn đầu ra Tin học (CFI)", DotThi = "CFI 2026 - Đợt 1", DiemWord = 85, DiemExcel = 90, DiemPowerPoint = 88, TongDiem = 87.67m, KetQua = "Đạt", NgayThi = new DateTime(2026, 5, 18), PhongThi = "B201", CaThi = "Ca 1" },
        new() { Id = 2, MaSinhVien = "2121051503", HoTen = "Nguyễn Minh Anh", NgaySinh = new DateTime(2003, 4, 12), Lop = "DCCTCT66_07E", LoaiKyThi = "Chuẩn đầu ra Tin học (CFI)", DotThi = "CFI 2026 - Đợt 1", DiemWord = 72, DiemExcel = 68, DiemPowerPoint = 76, TongDiem = 72, KetQua = "Đạt", NgayThi = new DateTime(2026, 5, 18), PhongThi = "B202", CaThi = "Ca 2" },
        new() { Id = 3, MaSinhVien = "2121051504", HoTen = "Trần Quốc Bảo", NgaySinh = new DateTime(2003, 8, 7), Lop = "DCCTCT66_08A", LoaiKyThi = "Ứng dụng CNTT cơ bản", DotThi = "CNTT cơ bản 2026", DiemWord = 55, DiemExcel = 48, DiemPowerPoint = 60, TongDiem = 54.33m, KetQua = "Chưa đạt", NgayThi = new DateTime(2026, 6, 2), PhongThi = "A105", CaThi = "Ca 1" },
        new() { Id = 4, MaSinhVien = "2121051505", HoTen = "Phạm Khánh Linh", NgaySinh = new DateTime(2003, 11, 19), Lop = "DCCTCT66_08A", LoaiKyThi = "Chuẩn đầu ra Tin học (CFI)", DotThi = "CFI 2026 - Đợt 2", DiemWord = 80, DiemExcel = 82, DiemPowerPoint = 79, TongDiem = 80.33m, KetQua = "Đạt", NgayThi = new DateTime(2026, 6, 20), PhongThi = "B204", CaThi = "Ca 3" },
        new() { Id = 5, MaSinhVien = "2121051506", HoTen = "Lê Hải Nam", NgaySinh = new DateTime(2002, 2, 28), Lop = "DCCTCT66_09B", LoaiKyThi = "Ứng dụng CNTT cơ bản", DotThi = "CNTT cơ bản 2026", DiemWord = 65, DiemExcel = 58, DiemPowerPoint = 62, TongDiem = 61.67m, KetQua = "Chưa đạt", NgayThi = new DateTime(2026, 6, 2), PhongThi = "A106", CaThi = "Ca 2" }
    ];

    public IReadOnlyList<KetQuaThi> GetAll() => _data;

    public KetQuaThi? Find(string maSinhVien, DateTime ngaySinh, string loaiKyThi)
        => _data.FirstOrDefault(x =>
            x.MaSinhVien == maSinhVien.Trim() &&
            x.NgaySinh.Date == ngaySinh.Date &&
            x.LoaiKyThi == loaiKyThi);

    public KetQuaThi? GetById(int id) => _data.FirstOrDefault(x => x.Id == id);

    public void Add(KetQuaThi item)
    {
        item.Id = _data.Count == 0 ? 1 : _data.Max(x => x.Id) + 1;
        _data.Add(item);
    }

    public bool Update(KetQuaThi item)
    {
        var index = _data.FindIndex(x => x.Id == item.Id);
        if (index < 0) return false;
        _data[index] = item;
        return true;
    }

    public bool Delete(int id)
    {
        var item = _data.FirstOrDefault(x => x.Id == id);
        return item != null && _data.Remove(item);
    }
}
