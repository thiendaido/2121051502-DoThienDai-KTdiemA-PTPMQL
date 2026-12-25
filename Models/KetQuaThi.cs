using System.ComponentModel.DataAnnotations;

namespace ktptpmql.Models;

public class KetQuaThi
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã sinh viên.")]
    [Display(Name = "Mã sinh viên")]
    [StringLength(20)]
    public string MaSinhVien { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [Display(Name = "Họ tên")]
    [StringLength(100)]
    public string HoTen { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập ngày sinh.")]
    [Display(Name = "Ngày sinh")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime NgaySinh { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập lớp.")]
    [Display(Name = "Lớp")]
    [StringLength(30)]
    public string Lop { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập loại kỳ thi.")]
    [Display(Name = "Loại kỳ thi")]
    [StringLength(100)]
    public string LoaiKyThi { get; set; } = "Chuẩn đầu ra Tin học (CFI)";

    [Display(Name = "Đợt thi")]
    [StringLength(50)]
    public string DotThi { get; set; } = string.Empty;

    [Display(Name = "Điểm Word")]
    [Range(0, 100, ErrorMessage = "Điểm Word phải từ 0 đến 100.")]
    public decimal DiemWord { get; set; }

    [Display(Name = "Điểm Excel")]
    [Range(0, 100, ErrorMessage = "Điểm Excel phải từ 0 đến 100.")]
    public decimal DiemExcel { get; set; }

    [Display(Name = "Điểm PowerPoint")]
    [Range(0, 100, ErrorMessage = "Điểm PowerPoint phải từ 0 đến 100.")]
    public decimal DiemPowerPoint { get; set; }

    [Display(Name = "Tổng điểm")]
    [Range(0, 100, ErrorMessage = "Tổng điểm phải từ 0 đến 100.")]
    public decimal TongDiem { get; set; }

    [Display(Name = "Kết luận")]
    [StringLength(30)]
    public string KetQua { get; set; } = "Chưa đạt";

    [Display(Name = "Ngày thi")]
    [DataType(DataType.Date)]
    public DateTime? NgayThi { get; set; }

    [Display(Name = "Phòng thi")]
    [StringLength(30)]
    public string? PhongThi { get; set; }

    [Display(Name = "Ca thi")]
    [StringLength(30)]
    public string? CaThi { get; set; }
}
