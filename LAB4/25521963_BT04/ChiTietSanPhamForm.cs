using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.AccessControl;
using System.Text;
using System.Windows.Forms;

namespace _25521963_BT04
{
	public partial class ChiTietSanPhamForm : Form
	{
		List<string> lstDonViTinh = new List<string>() { "Thùng", "Cái", "Chai", "Hộp", "Bịch" };
		public delegate void SendDataDelegate(string message);
		public SendDataDelegate SendData;
		public ChiTietSanPhamForm()
		{
			InitializeComponent();
		}

		public SanPham sp;

		private void ChiTietSanPhamForm_Load(object sender, EventArgs e)
		{
			cbbDonViTinh.DataSource = lstDonViTinh;
			GanDuLieuManHinh(sp);
		}

		public void GanDuLieuManHinh(SanPham sp)
		{
			tbMaSanPham.Text = sp.MaSanPham;
			tbTenSanPham.Text = sp.TenSanPham;
			tbSoLuong.Text = sp.SoLuong.ToString();
			tbDonGia.Text = sp.DonGia.ToString();
			cbbDonViTinh.SelectedItem = sp.DonViTinh;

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
		private void btnCapNhat_Click(object sender, EventArgs e)
		{
			if (SendData != null)
			{
				SanPham sp = LayDuLieuManHinh();
				if (sp == null)
				{
					return;
				}
				QuanLySanPham QLSP = new QuanLySanPham();
				int kq = QLSP.SuaSanPham(sp);
				if (kq > 0)
				{
					SendData("Cập nhật thành công!");
				}
			}
			this.Close();
		}
	}
}
