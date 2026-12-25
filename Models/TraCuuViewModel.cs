using System.ComponentModel.DataAnnotations;

namespace ktptpmql.Models;

public class TraCuuViewModel
{
    [Required(ErrorMessage = "Vui lòng chọn nội dung tra cứu.")]
    [Display(Name = "Bạn muốn tra cứu")]
    public string LoaiTraCuu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn loại kỳ thi.")]
    [Display(Name = "Loại kỳ thi")]
    public string LoaiKyThi { get; set; } = "Chuẩn đầu ra Tin học (CFI)";

    [Required(ErrorMessage = "Vui lòng nhập mã sinh viên.")]
    [Display(Name = "Mã sinh viên")]
    [StringLength(20)]
    public string MaSinhVien { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập ngày sinh.")]
    [Display(Name = "Ngày sinh")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime? NgaySinh { get; set; }

    public KetQuaThi? KetQua { get; set; }
    public string? ThongBao { get; set; }
    public bool KhongTimThay { get; set; }
}
