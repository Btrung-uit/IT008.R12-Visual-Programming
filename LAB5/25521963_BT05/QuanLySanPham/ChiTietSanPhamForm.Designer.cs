namespace QuanLySanPham
{
	partial class ChiTietSanPhamForm
	{
		private System.ComponentModel.IContainer components = null!;
		protected override void Dispose(bool disposing)
		{
			if (disposing) components?.Dispose();
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			labelTitle = new Label();
			labelMa = new Label();
			labelTen = new Label();
			labelSoLuong = new Label();
			labelDonGia = new Label();
			labelDonVi = new Label();
			tbMaSanPham = new TextBox();
			tbTenSanPham = new TextBox();
			tbSoLuong = new TextBox();
			tbDonGia = new TextBox();
			cbbDonViTinh = new ComboBox();
			btnCapNhat = new Button();
			label5 = new Label();
			label3 = new Label();
			label4 = new Label();
			label2 = new Label();
			label1 = new Label();
			SuspendLayout();
			// 
			// labelTitle
			// 
			labelTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
			labelTitle.Location = new Point(0, 24);
			labelTitle.Name = "labelTitle";
			labelTitle.Size = new Size(743, 56);
			labelTitle.TabIndex = 11;
			labelTitle.Text = "Chi Tiết Sản Phẩm";
			labelTitle.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// labelMa
			// 
			labelMa.Location = new Point(0, 0);
			labelMa.Name = "labelMa";
			labelMa.Size = new Size(114, 31);
			labelMa.TabIndex = 10;
			// 
			// labelTen
			// 
			labelTen.Location = new Point(0, 0);
			labelTen.Name = "labelTen";
			labelTen.Size = new Size(114, 31);
			labelTen.TabIndex = 9;
			// 
			// labelSoLuong
			// 
			labelSoLuong.Location = new Point(0, 0);
			labelSoLuong.Name = "labelSoLuong";
			labelSoLuong.Size = new Size(114, 31);
			labelSoLuong.TabIndex = 8;
			// 
			// labelDonGia
			// 
			labelDonGia.Location = new Point(0, 0);
			labelDonGia.Name = "labelDonGia";
			labelDonGia.Size = new Size(114, 31);
			labelDonGia.TabIndex = 7;
			// 
			// labelDonVi
			// 
			labelDonVi.Location = new Point(0, 0);
			labelDonVi.Name = "labelDonVi";
			labelDonVi.Size = new Size(114, 31);
			labelDonVi.TabIndex = 6;
			// 
			// tbMaSanPham
			// 
			tbMaSanPham.Location = new Point(176, 138);
			tbMaSanPham.Margin = new Padding(3, 4, 3, 4);
			tbMaSanPham.Name = "tbMaSanPham";
			tbMaSanPham.Size = new Size(479, 27);
			tbMaSanPham.TabIndex = 5;
			// 
			// tbTenSanPham
			// 
			tbTenSanPham.Location = new Point(176, 195);
			tbTenSanPham.Margin = new Padding(3, 4, 3, 4);
			tbTenSanPham.Name = "tbTenSanPham";
			tbTenSanPham.Size = new Size(481, 27);
			tbTenSanPham.TabIndex = 4;
			// 
			// tbSoLuong
			// 
			tbSoLuong.Location = new Point(176, 250);
			tbSoLuong.Margin = new Padding(3, 4, 3, 4);
			tbSoLuong.Name = "tbSoLuong";
			tbSoLuong.Size = new Size(481, 27);
			tbSoLuong.TabIndex = 3;
			// 
			// tbDonGia
			// 
			tbDonGia.Location = new Point(176, 303);
			tbDonGia.Margin = new Padding(3, 4, 3, 4);
			tbDonGia.Name = "tbDonGia";
			tbDonGia.Size = new Size(481, 27);
			tbDonGia.TabIndex = 2;
			// 
			// cbbDonViTinh
			// 
			cbbDonViTinh.DropDownStyle = ComboBoxStyle.DropDownList;
			cbbDonViTinh.Location = new Point(176, 353);
			cbbDonViTinh.Margin = new Padding(3, 4, 3, 4);
			cbbDonViTinh.Name = "cbbDonViTinh";
			cbbDonViTinh.Size = new Size(479, 28);
			cbbDonViTinh.TabIndex = 1;
			// 
			// btnCapNhat
			// 
			btnCapNhat.Location = new Point(538, 421);
			btnCapNhat.Margin = new Padding(3, 4, 3, 4);
			btnCapNhat.Name = "btnCapNhat";
			btnCapNhat.Size = new Size(119, 45);
			btnCapNhat.TabIndex = 0;
			btnCapNhat.Text = "Cập Nhật";
			btnCapNhat.UseVisualStyleBackColor = true;
			btnCapNhat.Click += btnCapNhat_Click;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(41, 356);
			label5.Name = "label5";
			label5.Size = new Size(86, 20);
			label5.TabIndex = 16;
			label5.Text = "Đơn Vị Tính";
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(41, 310);
			label3.Name = "label3";
			label3.Size = new Size(63, 20);
			label3.TabIndex = 15;
			label3.Text = "Đơn Giá";
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(41, 198);
			label4.Name = "label4";
			label4.Size = new Size(101, 20);
			label4.TabIndex = 14;
			label4.Text = "Tên Sản Phẩm";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(41, 253);
			label2.Name = "label2";
			label2.Size = new Size(72, 20);
			label2.TabIndex = 13;
			label2.Text = "Số Lượng";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point(41, 141);
			label1.Name = "label1";
			label1.Size = new Size(99, 20);
			label1.TabIndex = 12;
			label1.Text = "Mã Sản Phẩm";
			// 
			// ChiTietSanPhamForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(743, 533);
			Controls.Add(label5);
			Controls.Add(label3);
			Controls.Add(label4);
			Controls.Add(label2);
			Controls.Add(label1);
			Controls.Add(btnCapNhat);
			Controls.Add(cbbDonViTinh);
			Controls.Add(tbDonGia);
			Controls.Add(tbSoLuong);
			Controls.Add(tbTenSanPham);
			Controls.Add(tbMaSanPham);
			Controls.Add(labelDonVi);
			Controls.Add(labelDonGia);
			Controls.Add(labelSoLuong);
			Controls.Add(labelTen);
			Controls.Add(labelMa);
			Controls.Add(labelTitle);
			Margin = new Padding(3, 4, 3, 4);
			MinimumSize = new Size(759, 570);
			Name = "ChiTietSanPhamForm";
			Text = "Chi Tiết Sản Phẩm";
			Load += ChiTietSanPhamForm_Load;
			ResumeLayout(false);
			PerformLayout();
		}

		private static void SetupLabel(Label label, string text, int x, int y)
		{
			label.AutoSize = true;
			label.Location = new Point(x, y);
			label.Text = text;
		}

		private static void SetupTextBox(TextBox textBox, int x, int y, bool readOnly = false)
		{
			textBox.Location = new Point(x, y);
			textBox.ReadOnly = readOnly;
			textBox.Size = new Size(420, 23);
		}

		private Label labelTitle, labelMa, labelTen, labelSoLuong, labelDonGia, labelDonVi;
		private TextBox tbMaSanPham, tbTenSanPham, tbSoLuong, tbDonGia;
		private ComboBox cbbDonViTinh;
		private Button btnCapNhat;
		private Label label5;
		private Label label3;
		private Label label4;
		private Label label2;
		private Label label1;
	}
}
