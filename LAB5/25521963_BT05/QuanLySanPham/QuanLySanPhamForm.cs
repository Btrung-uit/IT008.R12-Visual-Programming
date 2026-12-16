using BUS;
using DTO;
using System.Data;
using System.Diagnostics;
using System.Drawing.Text;
using System.Security.Cryptography;

namespace QuanLySanPham
{
	public partial class QuanLySanPhamForm : Form
	{
		List<string> lstDonViTinh = new List<string>() { "Thùng", "Cái", "Chai", "Hộp", "Bịch" };
		SanPhamDTO? spChon;
		private string maSanPhamMoi = "SP001";
		public QuanLySanPhamForm()
		{
			InitializeComponent();
			this.StartPosition = FormStartPosition.CenterScreen;
		}

		public SanPhamDTO LayDuLieuTuManHinh()
		{
			// Kiểm tra mã sản phầm
			string maSanPham = tbMaSanPham.Text.Trim();

			if (string.IsNullOrWhiteSpace(maSanPham))
			{
				throw new ArgumentException("Mã sản phẩm không được để trống.");
			}

			// Kiểm tra tên sản phẩm
			string tenSanPham = tbTenSanPham.Text.Trim();

			if (string.IsNullOrWhiteSpace(tenSanPham))
			{
				tbTenSanPham.Focus();
				throw new ArgumentException("Tên sản phẩm không được để trống.");
			}

			// Kiểm tra số lượng
			string strSoLuong = tbSoLuong.Text.Trim();

			if (string.IsNullOrWhiteSpace(strSoLuong))
			{
				tbSoLuong.Focus();
				throw new ArgumentException("Số lượng không được để trống.");
			}

			if (!int.TryParse(strSoLuong, out int soLuong))
				throw new FormatException("Số lượng phải là số nguyên.");

			// Kiểm tra đơn giá
			string strDonGia = tbDonGia.Text.Trim();

			if (string.IsNullOrWhiteSpace(strDonGia))
			{
				tbDonGia.Focus();
				throw new ArgumentException("Đơn giá không được để trống.");
			}

			if (!double.TryParse(strDonGia, out double donGia))
				throw new FormatException("Đơn giá phải là số.");

			return new SanPhamDTO(
				maSanPham,
				tenSanPham,
				soLuong,
				donGia,
				cbbDonViTinh.SelectedItem as string ?? "");
		}
		public void GanDuLieuManHinh(SanPhamDTO? sp)
		{
			if (sp != null)
			{
				tbMaSanPham.Text = sp.MaSanPham;
				tbTenSanPham.Text = sp.TenSanPham;
				tbSoLuong.Text = sp.SoLuong.ToString();
				tbDonGia.Text = sp.DonGia.ToString();
				cbbDonViTinh.SelectedItem = sp.DonViTinh.ToString();
			}
			else
			{
				tbTenSanPham.Text = "";
				tbSoLuong.Text = "";
				tbDonGia.Text = "";
				cbbDonViTinh.SelectedIndex = 0;
			}
		}

		public void HienThiDuLieuManHinh()
		{
			cbbDonViTinh.DataSource = lstDonViTinh;
			var bus = new QuanLySanPhamBUS();
			DataTable dt = bus.LayTatCaSanPham();
			dgvSanPham.DataSource = dt;
			tbTimKiem.Clear();
			int maSPMoi = 1;
			if (dt.Rows.Count > 0)
			{
				string maLonNhat = (string)dt.Compute("MAX(MaSanPham)", "");
				maSPMoi = int.Parse(maLonNhat.Substring(2)) + 1;

			}
			maSanPhamMoi = "SP" + maSPMoi.ToString("D3");
			tbMaSanPham.Text = maSanPhamMoi;

			GanDuLieuManHinh(null);
			spChon = null;
			dgvSanPham.ClearSelection();
		}
		private void QuanLySanPhamForm_Load(object sender, EventArgs e)
		{
			try
			{
				HienThiDuLieuManHinh();
			}
			catch (Exception ex)
			{
				Debug.WriteLine(ex.ToString());
			}
		}

		private void btnThem_Click(object sender, EventArgs e)
		{
			try
			{
				SanPhamDTO sp = LayDuLieuTuManHinh();
				var bus = new QuanLySanPhamBUS();

				if (bus.ThemSanPham(sp) <= 0)
				{
					MessageBox.Show("Không thêm được sản phẩm.");
					return;
				}
			}
			catch (Exception ex)
			{
				Debug.WriteLine(ex.ToString());
				MessageBox.Show(ex is FormatException or ArgumentException
					? ex.Message
					: "Không thêm được sản phẩm.");
				return;
			}

			try
			{
				HienThiDuLieuManHinh();
				MessageBox.Show("Thêm thành công!");
			}
			catch (Exception ex)
			{
				Debug.WriteLine(ex.ToString());
			}
		}
		private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			int row = e.RowIndex;
			if (row >= 0)
			{
				var cells = dgvSanPham.Rows[row].Cells;
				spChon = new SanPhamDTO(
					Convert.ToString(cells["MaSanPham"].Value) ?? "",
					Convert.ToString(cells["TenSanPham"].Value) ?? "",
					Convert.ToInt32(cells["SoLuong"].Value),
					Convert.ToDouble(cells["DonGia"].Value),
					Convert.ToString(cells["DonViTinh"].Value) ?? "");
			}
			GanDuLieuManHinh(spChon);
		}
		private void btnXoa_Click(object sender, EventArgs e)
		{
			if (spChon == null)
			{
				MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.");
				return;
			}

			try
			{
				DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
				if (result == DialogResult.Cancel)
				{
					return;
				}

				var bus = new QuanLySanPhamBUS();
				if (bus.XoaSanPham(spChon) <= 0)
				{
					MessageBox.Show("Không tìm thấy sản phẩm để xóa.");
					return;
				}
			}
			catch (Exception ex)
			{
				Debug.WriteLine(ex.ToString());
			}

			try
			{
				HienThiDuLieuManHinh();
				MessageBox.Show("Xóa thành công!");
			}
			catch (Exception ex)
			{
				Debug.WriteLine(ex.ToString());
			}
		}

		private void btnSua_Click(object sender, EventArgs e)
		{
			if (spChon == null)
			{
				MessageBox.Show("Hãy chọn sản phẩm.");
				return;
			}

			try
			{
				SanPhamDTO sp = LayDuLieuTuManHinh();
				sp.MaSanPham = spChon.MaSanPham;

				var bus = new QuanLySanPhamBUS();
				if (bus.SuaSanPham(sp) > 0)
				{
					MessageBox.Show("Sửa thành công!");
					HienThiDuLieuManHinh();
				}
			}
			catch (Exception ex)
			{
				Debug.WriteLine(ex.ToString());
			}
		}

		private void btnTimKiem_Click(object sender, EventArgs e)
		{
			try
			{
				string tuKhoa = tbTimKiem.Text.Trim();

				if (tuKhoa.Length == 0)
				{
					HienThiDuLieuManHinh();
					return;
				}

				var bus = new QuanLySanPhamBUS();
				DataTable ketQua = bus.TimKiemSanPham(tuKhoa);

				dgvSanPham.DataSource = ketQua;
				dgvSanPham.ClearSelection();
				spChon = null;
				GanDuLieuManHinh(null);
				tbMaSanPham.Text = maSanPhamMoi;

				if (ketQua.Rows.Count == 0)
				{
					MessageBox.Show("Không tìm thấy sản phẩm!");
				}
			}
			catch (Exception ex)
			{
				Debug.WriteLine(ex.ToString());
			}
		}

		private void btnXemChiTiet_Click(object sender, EventArgs e)
		{
			if (spChon == null)
			{
				MessageBox.Show("Vui lòng chọn sản phẩm.");
				return;
			}

			using var form = new ChiTietSanPhamForm { sp = spChon, SendData = HienThiThongBaoCapNhat };
			form.ShowDialog(this);
		}

		private void HienThiThongBaoCapNhat(string message)
		{
			HienThiDuLieuManHinh();
			MessageBox.Show(message);
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			Close();
		}
	}
}
