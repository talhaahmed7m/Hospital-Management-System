using System;
using System.Data;
using System.Windows.Forms;
using static PROJECT_ASSIGNMENT.Db;

namespace PROJECT_ASSIGNMENT
{
    public partial class StaffForm : Form
    {
        private readonly Db _db = new Db();

        public StaffForm() { InitializeComponent(); }

        private void StaffForm_Load(object sender, EventArgs e)
        {
            _db.FillCombo(cmbDeptID, "SELECT dept_id FROM department ORDER BY dept_id");
            dgvStaff.CellClick += dgvStaff_CellClick;
            LoadData();
        }

        private void LoadData()
        {
            try { dgvStaff.DataSource = _db.ExecuteTable("usp_GetAllStaff"); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void dgvStaff_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvStaff.Rows[e.RowIndex];
            txtStaffID.Text = Cell(r, "staff_id");
            cmbDeptID.Text = Cell(r, "dept_id");
            txtStaffName.Text = Cell(r, "name");
            txtRole.Text = Cell(r, "role");
            txtPhone.Text = Cell(r, "phone");
            txtEmail.Text = Cell(r, "email");
        }

        private bool ReadInput(out int id, out int deptId)
        {
            deptId = 0;
            if (!int.TryParse(txtStaffID.Text.Trim(), out id) || id <= 0)
            { Warn("Please enter a valid positive Staff ID."); return false; }
            if (txtStaffName.Text.Trim() == "")
            { Warn("Staff name is required."); return false; }
            if (!int.TryParse(cmbDeptID.Text.Trim(), out deptId))
            { Warn("Please select a Department ID."); return false; }
            return true;
        }

        private System.Data.SqlClient.SqlParameter[] BuildParams(int id, int deptId)
        {
            return new[]
            {
                P("@StaffID", SqlDbType.Int, id),
                P("@DepartmentID", SqlDbType.Int, deptId),
                P("@Name", SqlDbType.VarChar, txtStaffName.Text.Trim(), 100),
                P("@Role", SqlDbType.VarChar, txtRole.Text.Trim(), 50),
                P("@Phone", SqlDbType.VarChar, txtPhone.Text.Trim(), 20),
                P("@Email", SqlDbType.VarChar, txtEmail.Text.Trim(), 100)
            };
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int id, d; if (!ReadInput(out id, out d)) return;
            try { _db.ExecuteNonQuery("usp_AddStaff", BuildParams(id, d)); Info("Staff added successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnView_Click(object sender, EventArgs e) { LoadData(); }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id, d; if (!ReadInput(out id, out d)) return;
            try { _db.ExecuteNonQuery("usp_UpdateStaff", BuildParams(id, d)); Info("Staff updated successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtStaffID.Text.Trim(), out id)) { Warn("Please enter a valid Staff ID to delete."); return; }
            if (!Confirm("Delete staff " + id + "?")) return;
            try { _db.ExecuteNonQuery("usp_DeleteStaff", P("@StaffID", SqlDbType.Int, id)); Info("Staff deleted successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtStaffID.Text.Trim(), out id)) { Warn("Please enter a valid Staff ID to search."); return; }
            try
            {
                DataTable dt = _db.ExecuteTable("usp_GetStaff", P("@StaffID", SqlDbType.Int, id));
                dgvStaff.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    cmbDeptID.Text = r["dept_id"].ToString();
                    txtStaffName.Text = r["name"].ToString();
                    txtRole.Text = r["role"].ToString();
                    txtPhone.Text = r["phone"].ToString();
                    txtEmail.Text = r["email"].ToString();
                }
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void ClearFields()
        {
            txtStaffID.Clear(); cmbDeptID.SelectedIndex = -1; txtStaffName.Clear();
            txtRole.Clear(); txtPhone.Clear(); txtEmail.Clear();
        }
    }
}
