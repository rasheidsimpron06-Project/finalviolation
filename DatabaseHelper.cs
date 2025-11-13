using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace finalviolation
{
    public static class DatabaseHelper
    {
        private static string connectionString =
            "server=localhost;uid=root;pwd=1234;database=violationdb;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public static DataTable GetDataTable(string query)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public static int GetCount(string query)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                MySqlCommand cmd = new MySqlCommand(query, conn);
                return Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
            }
        }

        public static void UpdateViolationStatus(int id, string newStatus)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "UPDATE violations SET status = @status WHERE id = @id";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@status", newStatus);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }


        public static void InsertViolation(string studentName, string studentID, string category,
            string severity, DateTime date, string status, string description,
            string reportedBy, string actionTaken)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO violations 
                                (student_name, student_id, category, severity, violation_date, status, description, reported_by, action_taken)
                                VALUES (@student_name, @student_id, @category, @severity, @violation_date, @status, @description, @reported_by, @action_taken)";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@student_name", studentName);
                cmd.Parameters.AddWithValue("@student_id", studentID);
                cmd.Parameters.AddWithValue("@category", category);
                cmd.Parameters.AddWithValue("@severity", severity);
                cmd.Parameters.AddWithValue("@violation_date", date);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@description", description);
                cmd.Parameters.AddWithValue("@reported_by", reportedBy);
                cmd.Parameters.AddWithValue("@action_taken", actionTaken);
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ NEW METHOD: Get all violations
        public static DataTable GetViolations()
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "SELECT id, student_name, student_id, category, severity, violation_date, status, description, reported_by, action_taken FROM violations ORDER BY violation_date DESC";
                MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        // ✅ NEW METHOD: Delete a violation by ID
        public static void DeleteViolation(int violationId)
        {
            using (var conn = GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM violations WHERE id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", violationId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}

