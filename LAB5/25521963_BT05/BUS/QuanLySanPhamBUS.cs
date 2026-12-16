using System.Data;
using DAO;
using DTO;

namespace BUS;

public class QuanLySanPhamBUS
{
	private readonly QuanLySanPhamDAO dao = new();

	private static void KiemTraSanPham(SanPhamDTO sp)
	{
		if (sp.SoLuong <= 0)
			throw new ArgumentException("Số lượng phải lớn hơn 0.");

		if (!double.IsFinite(sp.DonGia) || sp.DonGia < 0 || sp.DonGia > float.MaxValue)
			throw new ArgumentException("Đơn giá phải là số hợp lệ và không được âm.");

		if (string.IsNullOrWhiteSpace(sp.DonViTinh))
			throw new ArgumentException("Đơn vị tính không được để trống.");
	}
	public DataTable LayTatCaSanPham()
	{
		return dao.LayTatCaSanPham();
	}

	public int ThemSanPham(SanPhamDTO sp)
	{
		KiemTraSanPham(sp);
		return dao.ThemSanPham(sp);
	}

	public int XoaSanPham(SanPhamDTO sp)
	{
		return dao.XoaSanPham(sp);
	}

	public int SuaSanPham(SanPhamDTO sp)
	{
		KiemTraSanPham(sp);
		return dao.SuaSanPham(sp);
	}

	public DataTable TimKiemSanPham(string tuKhoa)
	{
		return dao.TimKiemSanPham(tuKhoa);
	}
}