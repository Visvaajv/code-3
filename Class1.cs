
using System;
using System.Data;
using System.Data.SqlClient;

public void GetTransactions(DateTime d1, DateTime d2)
{
    string connectionString = "your_connection_string_here";

    using (SqlConnection conn = new SqlConnection(connectionString))
    {
        using (SqlCommand cmd = new SqlCommand("GetEmployeesByJoinDate", conn))
        {
            cmd.CommandType = CommandType.StoredProcedure;

            // Add parameters
            cmd.Parameters.AddWithValue("@StartDate", d1);
            cmd.Parameters.AddWithValue("@EndDate", d2);

            conn.Open();

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Console.WriteLine($"ID: {reader["employee_id"]}, Name: {reader["employee_name"]}, Job: {reader["job_title"]}, Salary: {reader["salary"]}, Join Date: {reader["date_of_join"]}");
                }
            }
        }
    }
}
