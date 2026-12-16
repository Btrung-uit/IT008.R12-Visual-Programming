using BUS;
using DTO;
using System.Globalization;

namespace QuanLySanPham
{
	public partial class ChiTietSanPhamForm : Form
	{
		private readonly List<string> lstDonViTinh = new() { "Thùng", "Cái", "Chai", "Hộp", "Bịch" };
		public delegate void SendDataDelegate(string message);
		public SendDataDelegate? SendData;
		public SanPhamDTO sp = new();

		public ChiTietSanPhamForm()
		{
			InitializeComponent();
			StartPosition = FormStartPosition.CenterParent;
		}

		private void ChiTietSanPhamForm_Load(object sender, EventArgs e)
		{
			cbbDonViTinh.DataSource = lstDonViTinh;
			GanDuLieuManHinh(sp);
		}

		public void GanDuLieuManHinh(SanPhamDTO sanPham)
		{
			tbMaSanPham.Text = sanPham.MaSanPham;
			tbTenSanPham.Text = sanPham.TenSanPham;
			tbSoLuong.Text = sanPham.SoLuong.ToString();
			tbDonGia.Text = sanPham.DonGia.ToString(CultureInfo.CurrentCulture);
			cbbDonViTinh.SelectedItem = sanPham.DonViTinh;
		}

		public SanPhamDTO LayDuLieuManHinh()
		{
			if (!int.TryParse(tbSoLuong.Text.Trim(), out int soLuong))
				throw new FormatException("Số lượng phải là số nguyên.");
			if (!double.TryParse(tbDonGia.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out double donGia))
				throw new FormatException("Đơn giá phải là số.");

			return new SanPhamDTO(sp.MaSanPham, tbTenSanPham.Text.Trim(), soLuong, donGia, cbbDonViTinh.SelectedItem as string ?? "");
		}

		private void btnCapNhat_Click(object sender, EventArgs e)
		{
			try
			{
				if (new QuanLySanPhamBUS().SuaSanPham(LayDuLieuManHinh()) <= 0)
				{
					MessageBox.Show("Không tìm thấy sản phẩm để cập nhật.");
					return;
				}

				SendData?.Invoke("Cập nhật thành công!");
				Close();
			}
			catch
			{
				throw;
			}
		}
	}
}
