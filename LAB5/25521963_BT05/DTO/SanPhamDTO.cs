namespace DTO
{
	public class SanPhamDTO
	{
		string _maSanPham;
		string _tenSanPham;
		int _soLuong;
		double _donGia;
		string _donViTinh;
		public string MaSanPham { get => _maSanPham; set => _maSanPham = value; }
		public string TenSanPham { get => _tenSanPham; set => _tenSanPham = value; }
		public int SoLuong { get => _soLuong; set => _soLuong = value; }
		public double DonGia { get => _donGia; set => _donGia = value; }
		public string DonViTinh { get => _donViTinh; set => _donViTinh = value; }

		public SanPhamDTO()
		{
			MaSanPham = "";
			TenSanPham = "";
			SoLuong = 0;
			DonGia = 0;
			DonViTinh = "";
		}
		public SanPhamDTO(
			string maSanPham,
			string tenSanPham,
			int soLuong,
			double donGia,
			string donViTinh)
		{
			MaSanPham = maSanPham;
			TenSanPham = tenSanPham;
			SoLuong = soLuong;
			DonGia = donGia;
			DonViTinh = donViTinh;
		}
	}
}
