using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics;

namespace _25521963_BT04
{
	public class QuanLySanPham
	{
		public DataTable LayTatCaSanPham()
		{
			try
			{
				string strSQL = "sp_LayTatCaSanPham";
				Provider p = new Provider();
				DataTable dt = p.Select(CommandType.StoredProcedure, strSQL);
				return dt;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public int ThemSanPham(SanPham sp)
		{
			try
			{
				string strSQL = "sp_ThemSanPham";
				Provider p = new Provider();
				int nRow = p.ExecuteNonQuery(CommandType.StoredProcedure, strSQL,
					new SqlParameter { ParameterName = "@MaSanPham", Value = sp.MaSanPham },
					new SqlParameter { ParameterName = "@TenSanPham", Value = sp.TenSanPham },
					new SqlParameter { ParameterName = "@SoLuong", Value = sp.SoLuong },
					new SqlParameter { ParameterName = "@DonGia", Value = sp.DonGia },
					new SqlParameter { ParameterName = "@DonViTinh", Value = sp.DonViTinh });
				return nRow;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public int XoaSanPham(SanPham sp)
		{
			try
			{
				string strSQL = "sp_XoaSanPham";
				Provider p = new Provider();
				int nRow = p.ExecuteNonQuery(CommandType.StoredProcedure, strSQL,
					new SqlParameter { ParameterName = "@MaSanPham", Value = sp.MaSanPham });
				return nRow;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public int SuaSanPham(SanPham sp)
		{
			try
			{
				string strSQL = "sp_SuaSanPham";
				Provider p = new Provider();
				int nRow = p.ExecuteNonQuery(CommandType.StoredProcedure, strSQL,
					new SqlParameter { ParameterName = "@MaSanPham", Value = sp.MaSanPham },
					new SqlParameter { ParameterName = "@TenSanPham", Value = sp.TenSanPham },
					new SqlParameter { ParameterName = "@SoLuong", Value = sp.SoLuong },
					new SqlParameter { ParameterName = "@DonGia", Value = sp.DonGia },
					new SqlParameter { ParameterName = "@DonViTinh", Value = sp.DonViTinh });
				return nRow;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public DataTable TimKiemSanPham(string TenSP)
		{
			try
			{
				string strSQL = "sp_TimKiemSanPham";
				Provider p = new Provider();
				DataTable dt = p.Select(CommandType.StoredProcedure, strSQL,
						new SqlParameter {ParameterName = "@TenSanPham", Value = TenSP }
					);
				return dt;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public DataTable KiemTraTonTaiSanPham(string MaSP)
		{
			try
			{
				string strSQL = "sp_KiemTraTonTaiSanPham";
				Provider p = new Provider();
				DataTable dt = p.Select(CommandType.StoredProcedure, strSQL,
					new SqlParameter { ParameterName = "@MaSanPham", Value = MaSP });
				return dt;
			}
			catch (Exception)
			{
				throw;
			}
		}
	}
}
