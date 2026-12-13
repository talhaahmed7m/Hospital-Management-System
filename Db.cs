using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PROJECT_ASSIGNMENT
{
    public class Db
    {
        private static string ConnStr
        {
            get { return ConfigurationManager.ConnectionStrings["HospitalDbConnection"].ConnectionString; }
        }

        // ---------- parameter helpers ----------
        public static SqlParameter P(string name, SqlDbType type, object value, int size = 0)
        {
            SqlParameter p = size != 0 ? new SqlParameter(name, type, size) : new SqlParameter(name, type);
            p.Value = value ?? DBNull.Value;
            return p;
        }

        public static SqlParameter Dec(string name, decimal value)
        {
            return new SqlParameter(name, SqlDbType.Decimal) { Precision = 10, Scale = 2, Value = value };
        }

        // ---------- stored procedure execution ----------
        public int ExecuteNonQuery(string procName, params SqlParameter[] prms)
        {
            using (SqlConnection conn = new SqlConnection(ConnStr))
            using (SqlCommand cmd = new SqlCommand(procName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (prms != null) cmd.Parameters.AddRange(prms);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public DataTable ExecuteTable(string procName, params SqlParameter[] prms)
        {
            using (SqlConnection conn = new SqlConnection(ConnStr))
            using (SqlCommand cmd = new SqlCommand(procName, conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (prms != null) cmd.Parameters.AddRange(prms);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // used only to fill ComboBoxes with existing IDs
        public void FillCombo(ComboBox combo, string sql)
        {
            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(ConnStr))
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                    da.Fill(dt);

                combo.Items.Clear();
                foreach (DataRow r in dt.Rows) combo.Items.Add(r[0].ToString());
            }
            catch (Exception ex) { ShowError(ex); }
        }

        // ---------- message helpers ----------
        public static void ShowError(Exception ex)
        {
            SqlException sql = ex as SqlException;
            if (sql != null && sql.Number >= 50000)
                MessageBox.Show(sql.Message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (sql != null)
                MessageBox.Show("SQL Error (" + sql.Number + "): " + sql.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void Warn(string msg)
        {
            MessageBox.Show(msg, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Info(string msg)
        {
            MessageBox.Show(msg, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirm(string msg)
        {
            return MessageBox.Show(msg, "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static string Cell(DataGridViewRow r, string col)
        {
            object v = r.Cells[col].Value;
            return v == null || v == DBNull.Value ? "" : v.ToString();
        }
    }
}
