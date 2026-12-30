using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics;

namespace ToDoList
{
	public partial class Form1 : Form
	{
		private readonly ToDoList toDoList = new ToDoList();
		private bool loadingTodos;

		public Form1()
		{
			InitializeComponent();
			this.StartPosition = FormStartPosition.CenterScreen;
		}

		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);

			try
			{
				LoadTodos();
			}
			catch (SqlException ex)
			{
				Debug.WriteLine(ex.ToString());
				MessageBox.Show("Không tải được danh sách công việc.");
			}
		}

		public void GanDuLieuManHinh(Task? t)
		{
			if (t != null)
			{
				tbSTT.Text = t.STT;
				tbTitle.Text = t.Title;
				dtpStartDate.Value = DateTime.Parse(t.StartDate);
				tbDetail.Text = t.Detail;
			}
			else
			{
				tbTitle.Text = "";
				dtpStartDate.Value = DateTime.Now;
				tbDetail.Text = "";
			}
		}

		private void LoadTodos()
		{
			const string ensureColumns = "IF COL_LENGTH('dbo.Todos', 'Description') IS NULL ALTER TABLE dbo.Todos ADD Description NVARCHAR(500) NOT NULL DEFAULT N''; IF COL_LENGTH('dbo.Todos', 'IsCompleted') IS NULL ALTER TABLE dbo.Todos ADD IsCompleted BIT NOT NULL DEFAULT 0;";
			using SqlConnection conn = new(Provider.ConnectionString);
			conn.Open();
			using (SqlCommand ensureCommand = new(ensureColumns, conn))
				ensureCommand.ExecuteNonQuery();

			using SqlDataAdapter adapter = new("SELECT * FROM dbo.Todos", conn);
			DataTable dt = new();
			adapter.Fill(dt);

			loadingTodos = true;
			dgvToDo.DataSource = dt;

			int maxSTT = dt.Compute("MAX(TodoId)", null) is int stt ? stt : 0;
			tbSTT.Text = maxSTT == int.MaxValue ? string.Empty : (maxSTT + 1).ToString();

			GanDuLieuManHinh(null);
			dgvToDo.ClearSelection();
			loadingTodos = false;
		}

		private void LoadTodoDetails(int todoId)
		{
			using SqlConnection myConn = new(Provider.ConnectionString);
			myConn.Open();
			string str = "SELECT Title, StartDate, Description FROM dbo.Todos WHERE TodoId = @TodoId";
			using SqlCommand command = new(str, myConn);
			command.Parameters.Add("@TodoId", SqlDbType.Int).Value = todoId;
			using SqlDataReader reader = command.ExecuteReader();
			while (reader.Read())
			{
				tbSTT.Text = todoId.ToString();
				tbTitle.Text = reader.GetString(0);
				dtpStartDate.Value = reader.GetDateTime(1);
				tbDetail.Text = reader.IsDBNull(2) ? string.Empty : reader.GetString(2);
			}
		}

		private void UpdateTodo(int todoId, string title, string description)
		{
			using SqlConnection conn = new(Provider.ConnectionString);
			string query = "UPDATE dbo.Todos SET Title = @Title, Description = @Description, StartDate = @StartDate WHERE TodoId = @TodoId";
			using SqlCommand cmd = new(query, conn);
			cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 100).Value = title;
			cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = description;
			cmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = dtpStartDate.Value.Date;
			cmd.Parameters.Add("@TodoId", SqlDbType.Int).Value = todoId;
			conn.Open();
			int rows = cmd.ExecuteNonQuery();

			if (rows > 0)
				MessageBox.Show("Cập nhật thành công!");
			else
				MessageBox.Show("Không tìm thấy dữ liệu!");

			LoadTodos();
		}

		private void dgvToDo_SelectionChanged(object sender, EventArgs e)
		{
			if (loadingTodos || dgvToDo.SelectedRows.Count == 0)
				return;

			try
			{
				int todoId = Convert.ToInt32(dgvToDo.SelectedRows[0].Cells["STT"].Value);
				LoadTodoDetails(todoId);
			}
			catch (Exception ex)
			{
				Debug.WriteLine(ex);
				MessageBox.Show("Không tải được chi tiết công việc.");
			}
		}

		public Task LayDuLieuManHinh()
		{
			Task t = new Task();
			t.STT = tbSTT.Text;
			t.Title = tbTitle.Text.Trim();
			t.StartDate = dtpStartDate.Value.ToString("yyyy-MM-dd");
			t.Detail = tbDetail.Text.Trim();
			return t;
		}
		private void btnNew_Click(object sender, EventArgs e)
		{
			Task task = LayDuLieuManHinh();

			if (task.Title.Length == 0 || task.Title.Length > 100)
			{
				MessageBox.Show("Tiêu đề phải có từ 1 đến 100 ký tự.");
				tbTitle.Focus();
				return;
			}
			if (task.Detail.Length > 500)
			{
				MessageBox.Show("Chi tiết không được vượt quá 500 ký tự.");
				tbDetail.Focus();
				return;
			}

			bool daLuu = false;

			try
			{
				daLuu = toDoList.InsertTodo(task) == 1;
				if (!daLuu)
				{
					MessageBox.Show("Không thêm được công việc.");
					return;
				}

				LoadTodos();
			}
			catch (SqlException ex)
			{
				Debug.WriteLine(ex.ToString());
			}
		}

		private void btnUpdate_Click(object sender, EventArgs e)
		{
			if (!int.TryParse(tbSTT.Text, out int todoId))
			{
				MessageBox.Show("Vui lòng chọn công việc cần cập nhật.");
				return;
			}

			string title = tbTitle.Text.Trim();
			string description = tbDetail.Text.Trim();
			if (title.Length == 0 || title.Length > 100 || description.Length > 500)
			{
				MessageBox.Show("Tiêu đề phải từ 1 đến 100 ký tự, chi tiết tối đa 500 ký tự.");
				return;
			}

			try
			{
				UpdateTodo(todoId, title, description);
			}
			catch (SqlException ex)
			{
				Debug.WriteLine(ex);
				MessageBox.Show("Không cập nhật được công việc.");
			}
		}

		private void btnDelete_Click(object sender, EventArgs e)
		{
			if (dgvToDo.SelectedRows.Count == 0)
			{
				MessageBox.Show("Vui lòng chọn công việc cần xóa.");
				return;
			}

			int stt = Convert.ToInt32(dgvToDo.SelectedRows[0].Cells["STT"].Value);
			if (MessageBox.Show("Bạn có chắc muốn xóa công việc này?", "Xác nhận xóa",
				MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
				return;

			try
			{
				if (toDoList.DeleteTodo(stt) != 1)
				{
					MessageBox.Show("Không tìm thấy công việc để xóa.");
					return;
				}
				LoadTodos();
			}
			catch (SqlException ex)
			{
				Debug.WriteLine(ex.ToString());
				MessageBox.Show("Không xóa được công việc.");
			}
		}

		private void dgvToDo_CurrentCellDirtyStateChanged(object sender, EventArgs e)
		{
			if (dgvToDo.IsCurrentCellDirty)
				dgvToDo.CommitEdit(DataGridViewDataErrorContexts.Commit);
		}

		private void dgvToDo_CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{
			if (e.RowIndex < 0 || dgvToDo.Columns[e.ColumnIndex].Name != "IsCompleted")
				return;

			DataGridViewRow row = dgvToDo.Rows[e.RowIndex];
			try
			{
				if (toDoList.UpdateTaskStatus(Convert.ToInt32(row.Cells["STT"].Value), Convert.ToBoolean(row.Cells["IsCompleted"].Value)) != 1)
					throw new InvalidOperationException("Không tìm thấy công việc để cập nhật.");
			}
			catch (Exception ex)
			{
				Debug.WriteLine(ex);
				MessageBox.Show("Không lưu được trạng thái công việc.");
				LoadTodos();
			}
		}
	}
}
