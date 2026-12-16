using System.Data;
using System.Diagnostics;

namespace _25521963_BT04
{
	public partial class QuanLySanPhamForm : Form
	{
		List<string> lstDonViTinh = new List<string>() { "Thùng", "Cái", "Chai", "Hộp", "Bịch" };
		List<string> lstLoi = new List<string>() {
			"Sản phẩm đã tồn tại!",
			"Số Lượng vừa nhập chưa hợp lệ!",
			"Đơn giá vừa nhập chưa hợp lệ!"
		};
		SanPham spChon;
		public QuanLySanPhamForm()
		{
			InitializeComponent();
			StartPosition = FormStartPosition.CenterScreen;
		}

		public SanPham LayDuLieuManHinh()
		{
			SanPham sp = new SanPham();
			sp.MaSanPham = tbMaSanPham.Text;
			sp.TenSanPham = tbTenSanPham.Text;
			sp.SoLuong = Convert.ToInt32(tbSoLuong.Text);
			sp.DonGia = Convert.ToDouble(tbDonGia.Text);
			sp.DonViTinh = (string)cbbDonViTinh.SelectedItem;
			return sp;
		}
		public void GanDuLieuManHinh(SanPham? sp)
		{
			if (sp != null)
			{
				tbMaSanPham.Text = sp.MaSanPham;
				tbTenSanPham.Text = sp.TenSanPham;
				tbSoLuong.Text = sp.SoLuong.ToString();
				tbDonGia.Text = sp.DonGia.ToString();
				cbbDonViTinh.SelectedItem = sp.DonViTinh;
			}
			else
			{
				tbTenSanPham.Clear();
				tbSoLuong.Clear();
				tbDonGia.Clear();
				cbbDonViTinh.SelectedIndex = 0;
				tbTimKiem.Clear();
			}
		}

		public void HienThiDuLieuManHinh()
		{
			cbbDonViTinh.DataSource = lstDonViTinh;
			QuanLySanPham QLSP = new QuanLySanPham();
			DataTable dt = QLSP.LayTatCaSanPham();
			dgvSanPham.DataSource = dt;
			dgvSanPham.ClearSelection();
			dgvSanPham.CurrentCell = null;
			spChon = null;

			if (dt != null && dt.Rows.Count > 0)
			{
				int maSPMoi = int.Parse(((string)dt.Compute("MAX(MaSanPham)", "")).Substring(2)) + 1;
				tbMaSanPham.Text = "SP" + maSPMoi.ToString("D3");
				GanDuLieuManHinh(null);
			}
			else
			{
				tbMaSanPham.Text = "SP001";
			}
		}
		private void QuanLySanPhamForm_Load(object? sender, EventArgs e)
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

		private void btnThem_Click(object? sender, EventArgs e)
		{
			try
			{
				int kt = KiemTraSanPhamHopLe();
				if (kt != 3)
				{
					MessageBox.Show(lstLoi[0]);
					return;
				}
				SanPham sp = LayDuLieuManHinh();
				if (sp == null)
				{
					return;
				}
				QuanLySanPham QLSP = new QuanLySanPham();
				int kq = QLSP.ThemSanPham(sp);
				if (kq > 0)
				{
					MessageBox.Show("Thêm thành công!");
					HienThiDuLieuManHinh();
				}
			}
			catch (Exception ex)
			{
				Debug.WriteLine(ex.ToString());
			}
		}

		private void dgvSanPham_CellClick(object? sender, DataGridViewCellEventArgs e)
		{
			int row = e.RowIndex;
			if (row >= 0)
			{
				spChon = new SanPham();
				spChon.MaSanPham = dgvSanPham.Rows[row].Cells["MaSanPham"].Value.ToString();
				spChon.TenSanPham = dgvSanPham.Rows[row].Cells["TenSanPham"].Value.ToString();
				spChon.SoLuong = Convert.ToInt32(dgvSanPham.Rows[row].Cells["SoLuong"].Value.ToString());
				spChon.DonGia = Convert.ToDouble(dgvSanPham.Rows[row].Cells["DonGia"].Value.ToString());
				spChon.DonViTinh = dgvSanPham.Rows[row].Cells["DonViTinh"].Value.ToString();
			}
			GanDuLieuManHinh(spChon);
		}

		private void btnXoa_Click(object? sender, EventArgs e)
		{
			if (spChon == null)
				return;
			try
			{
				QuanLySanPham QLSP = new QuanLySanPham();
				int kq = QLSP.XoaSanPham(spChon);
				if (kq > 0)
				{
					MessageBox.Show("Xóa thành công!");
					HienThiDuLieuManHinh();
				}
			}
			catch (Exception ex)
			{
				Debug.WriteLine(ex.ToString());
			}
		}

		private void btnSua_Click(object? sender, EventArgs e)
		{
			if (spChon == null)
			{
				MessageBox.Show("Hãy chọn sản phẩm.");
				return;
			}

			try
			{
				SanPham sp = LayDuLieuManHinh();
				QuanLySanPham QLSP = new QuanLySanPham();
				int kq = QLSP.SuaSanPham(sp);
				if (kq > 0)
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

		private void btnTimKiem_Click(object? sender, EventArgs e)
		{
			try
			{
				string TenSP = tbTimKiem.Text.Trim();
				QuanLySanPham QLSP = new QuanLySanPham();
				DataTable dt = QLSP.TimKiemSanPham(TenSP);
				dgvSanPham.DataSource = dt;
			}
			catch (Exception ex)
			{
				Debug.WriteLine(ex.ToString());
			}
		}

		public bool KiemTraTonTaiSanPham(string MaSP)
		{
			try
			{
				QuanLySanPham QLSP = new QuanLySanPham();
				DataTable dt = QLSP.KiemTraTonTaiSanPham(MaSP);
				dgvSanPham.DataSource = dt;
				if (dt != null && dt.Rows.Count > 0)
				{
					return true;
				}
			}
			catch (Exception ex)
			{
				Debug.WriteLine(ex.ToString());
			}
			return false;
		}

		public int KiemTraSanPhamHopLe()
		{
			if (KiemTraTonTaiSanPham(tbMaSanPham.Text))
				return 0;
			if (!int.TryParse(tbSoLuong.Text, out int SoLuong) || SoLuong <= 0)
				return 1;
			if (!double.TryParse(tbDonGia.Text, out double DonGia) || DonGia <= 0)
				return 2;
			return 3;

		}

		private void btnXemChiTiet_Click(object sender, EventArgs e)
		{
			if(spChon == null)
				return;

			ChiTietSanPhamForm CTSP = new ChiTietSanPhamForm();
			CTSP.sp = spChon;
			CTSP.SendData = NhanDuLieuTuChiTietSanPhamForm;
			CTSP.Show();
			this.Show();
		}

		public void NhanDuLieuTuChiTietSanPhamForm(string message)
		{
			MessageBox.Show(message);
			HienThiDuLieuManHinh();
		}
	}
}
