using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http.Headers;
using System.Text;

namespace ToDoList
{
	public class ToDoList
	{
		public int InsertTodo(Task t)
		{
			try
			{
				string strSQL = """
						INSERT INTO dbo.Todos (TodoId, Title, StartDate, Description, IsCompleted)
						SELECT ISNULL(MAX(TodoId), 0) + 1, @Title, @StartDate, @Description, 0
						FROM dbo.Todos WITH (UPDLOCK, HOLDLOCK);
						""";
				Provider p = new Provider();
				int nRow = p.ExecuteNonQuery(CommandType.Text, strSQL,
					new SqlParameter { ParameterName = "@Title", Value = t.Title },
					new SqlParameter { ParameterName = "@StartDate", Value = t.StartDate },
					new SqlParameter { ParameterName = "@Description", Value = t.Detail }
					);
				return nRow;
			}
			catch (Exception)
			{
				throw;
			}
		}

		public int UpdateTaskStatus(int stt, bool isCompleted)
		{
			return new Provider().ExecuteNonQuery(CommandType.Text,
				"UPDATE dbo.Todos SET IsCompleted = @IsCompleted WHERE TodoId = @TodoId",
				new SqlParameter("@IsCompleted", SqlDbType.Bit) { Value = isCompleted },
				new SqlParameter("@TodoId", SqlDbType.Int) { Value = stt });
		}

		public int DeleteTodo(int todoId)
		{
			return new Provider().ExecuteNonQuery(CommandType.Text,
				"DELETE FROM dbo.Todos WHERE TodoId = @TodoId",
				new SqlParameter("@TodoId", SqlDbType.Int) { Value = todoId });
		}
	}
}
