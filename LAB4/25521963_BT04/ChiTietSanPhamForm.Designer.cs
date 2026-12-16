namespace _25521963_BT04
{
	partial class ChiTietSanPhamForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			label1 = new Label();
			label2 = new Label();
			tbMaSanPham = new TextBox();
			cbbDonViTinh = new ComboBox();
			btnCapNhat = new Button();
			tbTenSanPham = new TextBox();
			label3 = new Label();
			tbDonGia = new TextBox();
			label4 = new Label();
			tbSoLuong = new TextBox();
			label5 = new Label();
			label7 = new Label();
			SuspendLayout();
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
			label1.Location = new Point(254, 18);
			label1.Name = "label1";
			label1.Size = new Size(307, 46);
			label1.TabIndex = 0;
			label1.Text = "Chi Tiết Sản Phẩm";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point(58, 91);
			label2.Name = "label2";
			label2.Size = new Size(99, 20);
			label2.TabIndex = 1;
			label2.Text = "Mã Sản Phẩm";
			// 
			// tbMaSanPham
			// 
			tbMaSanPham.Location = new Point(192, 88);
			tbMaSanPham.Name = "tbMaSanPham";
			tbMaSanPham.ReadOnly = true;
			tbMaSanPham.Size = new Size(526, 27);
			tbMaSanPham.TabIndex = 2;
			// 
			// cbbDonViTinh
			// 
			cbbDonViTinh.FormattingEnabled = true;
			cbbDonViTinh.Location = new Point(192, 309);
			cbbDonViTinh.Name = "cbbDonViTinh";
			cbbDonViTinh.Size = new Size(526, 28);
			cbbDonViTinh.TabIndex = 3;
			// 
			// btnCapNhat
			// 
			btnCapNhat.Location = new Point(586, 368);
			btnCapNhat.Name = "btnCapNhat";
			btnCapNhat.Size = new Size(132, 43);
			btnCapNhat.TabIndex = 4;
			btnCapNhat.Text = "Cập Nhật";
			btnCapNhat.UseVisualStyleBackColor = true;
			btnCapNhat.Click += btnCapNhat_Click;
			// 
			// tbTenSanPham
			// 
			tbTenSanPham.Location = new Point(192, 141);
			tbTenSanPham.Name = "tbTenSanPham";
			tbTenSanPham.Size = new Size(526, 27);
			tbTenSanPham.TabIndex = 6;
			// 
			// label3
			// 
			label3.AutoSize = true;
			label3.Location = new Point(58, 144);
			label3.Name = "label3";
			label3.Size = new Size(101, 20);
			label3.TabIndex = 5;
			label3.Text = "Tên Sản Phẩm";
			// 
			// tbDonGia
			// 
			tbDonGia.Location = new Point(192, 252);
			tbDonGia.Name = "tbDonGia";
			tbDonGia.Size = new Size(526, 27);
			tbDonGia.TabIndex = 10;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Location = new Point(58, 255);
			label4.Name = "label4";
			label4.Size = new Size(63, 20);
			label4.TabIndex = 9;
			label4.Text = "Đơn Giá";
			// 
			// tbSoLuong
			// 
			tbSoLuong.Location = new Point(192, 197);
			tbSoLuong.Name = "tbSoLuong";
			tbSoLuong.Size = new Size(526, 27);
			tbSoLuong.TabIndex = 8;
			// 
			// label5
			// 
			label5.AutoSize = true;
			label5.Location = new Point(58, 200);
			label5.Name = "label5";
			label5.Size = new Size(72, 20);
			label5.TabIndex = 7;
			label5.Text = "Số Lượng";
			// 
			// label7
			// 
			label7.AutoSize = true;
			label7.Location = new Point(58, 312);
			label7.Name = "label7";
			label7.Size = new Size(86, 20);
			label7.TabIndex = 11;
			label7.Text = "Đơn Vị Tính";
			// 
			// ChiTietSanPhamForm
			// 
			AutoScaleDimensions = new SizeF(8F, 20F);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(800, 450);
			Controls.Add(label7);
			Controls.Add(tbDonGia);
			Controls.Add(label4);
			Controls.Add(tbSoLuong);
			Controls.Add(label5);
			Controls.Add(tbTenSanPham);
			Controls.Add(label3);
			Controls.Add(btnCapNhat);
			Controls.Add(cbbDonViTinh);
			Controls.Add(tbMaSanPham);
			Controls.Add(label2);
			Controls.Add(label1);
			Name = "ChiTietSanPhamForm";
			Text = "Form1";
			Load += ChiTietSanPhamForm_Load;
			ResumeLayout(false);
			PerformLayout();
		}

		#endregion

		private Label label1;
		private Label label2;
		private TextBox tbMaSanPham;
		private ComboBox cbbDonViTinh;
		private Button btnCapNhat;
		private TextBox tbTenSanPham;
		private Label label3;
		private TextBox tbDonGia;
		private Label label4;
		private TextBox tbSoLuong;
		private Label label5;
		private Label label7;
	}
}