using System;
using System.Data;
using System.Windows.Forms;
using static PROJECT_ASSIGNMENT.Db;

namespace PROJECT_ASSIGNMENT
{
    public partial class DepartmentForm : Form
    {
        private readonly Db _db = new Db();

        public DepartmentForm() { InitializeComponent(); }

        private void DepartmentForm_Load(object sender, EventArgs e)
        {
            dgvDepartment.CellClick += dgvDepartment_CellClick;
            LoadData();
        }

        private void LoadData()
        {
            try { dgvDepartment.DataSource = _db.ExecuteTable("usp_GetAllDepartments"); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void dgvDepartment_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvDepartment.Rows[e.RowIndex];
            txtDeptID.Text = Cell(r, "dept_id");
            txtDeptName.Text = Cell(r, "dept_name");
            txtLocation.Text = Cell(r, "location");
            txtContact.Text = Cell(r, "contact_no");
        }

        private bool ReadInput(out int id)
        {
            if (!int.TryParse(txtDeptID.Text.Trim(), out id) || id <= 0)
            { Warn("Please enter a valid positive Department ID."); return false; }
            if (txtDeptName.Text.Trim() == "")
            { Warn("Department name is required."); return false; }
            return true;
        }

        private System.Data.SqlClient.SqlParameter[] BuildParams(int id)
        {
            return new[]
            {
                P("@DepartmentID", SqlDbType.Int, id),
                P("@Name", SqlDbType.VarChar, txtDeptName.Text.Trim(), 100),
                P("@Location", SqlDbType.VarChar, txtLocation.Text.Trim(), 100),
                P("@ContactNo", SqlDbType.VarChar, txtContact.Text.Trim(), 20)
            };
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int id; if (!ReadInput(out id)) return;
            try { _db.ExecuteNonQuery("usp_AddDepartment", BuildParams(id)); Info("Department added successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnView_Click(object sender, EventArgs e) { LoadData(); }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id; if (!ReadInput(out id)) return;
            try { _db.ExecuteNonQuery("usp_UpdateDepartment", BuildParams(id)); Info("Department updated successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtDeptID.Text.Trim(), out id)) { Warn("Please enter a valid Department ID to delete."); return; }
            if (!Confirm("Delete department " + id + "?")) return;
            try { _db.ExecuteNonQuery("usp_DeleteDepartment", P("@DepartmentID", SqlDbType.Int, id)); Info("Department deleted successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtDeptID.Text.Trim(), out id)) { Warn("Please enter a valid Department ID to search."); return; }
            try
            {
                DataTable dt = _db.ExecuteTable("usp_GetDepartment", P("@DepartmentID", SqlDbType.Int, id));
                dgvDepartment.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    txtDeptName.Text = r["dept_name"].ToString();
                    txtLocation.Text = r["location"].ToString();
                    txtContact.Text = r["contact_no"].ToString();
                }
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void ClearFields()
        {
            txtDeptID.Clear(); txtDeptName.Clear(); txtLocation.Clear(); txtContact.Clear();
        }
    }
}
