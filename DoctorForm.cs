using System;
using System.Data;
using System.Windows.Forms;
using static PROJECT_ASSIGNMENT.Db;

namespace PROJECT_ASSIGNMENT
{
    public partial class DoctorForm : Form
    {
        private readonly Db _db = new Db();

        public DoctorForm() { InitializeComponent(); }

        private void DoctorForm_Load(object sender, EventArgs e)
        {
            _db.FillCombo(cmbDeptID, "SELECT dept_id FROM department ORDER BY dept_id");
            dgvDoctor.CellClick += dgvDoctor_CellClick;
            LoadData();
        }

        private void LoadData()
        {
            try { dgvDoctor.DataSource = _db.ExecuteTable("usp_GetAllDoctors"); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void dgvDoctor_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvDoctor.Rows[e.RowIndex];
            txtDoctorID.Text = Cell(r, "doctor_id");
            cmbDeptID.Text = Cell(r, "dept_id");
            txtDoctorName.Text = Cell(r, "name");
            txtSpecialization.Text = Cell(r, "specialization");
            txtPhone.Text = Cell(r, "phone");
            txtEmail.Text = Cell(r, "email");
        }

        private bool ReadInput(out int id, out int deptId)
        {
            deptId = 0;
            if (!int.TryParse(txtDoctorID.Text.Trim(), out id) || id <= 0)
            { Warn("Please enter a valid positive Doctor ID."); return false; }
            if (txtDoctorName.Text.Trim() == "")
            { Warn("Doctor name is required."); return false; }
            if (!int.TryParse(cmbDeptID.Text.Trim(), out deptId))
            { Warn("Please select a Department ID."); return false; }
            return true;
        }

        private System.Data.SqlClient.SqlParameter[] BuildParams(int id, int deptId)
        {
            return new[]
            {
                P("@DoctorID", SqlDbType.Int, id),
                P("@DepartmentID", SqlDbType.Int, deptId),
                P("@Name", SqlDbType.VarChar, txtDoctorName.Text.Trim(), 100),
                P("@Specialization", SqlDbType.VarChar, txtSpecialization.Text.Trim(), 100),
                P("@Phone", SqlDbType.VarChar, txtPhone.Text.Trim(), 20),
                P("@Email", SqlDbType.VarChar, txtEmail.Text.Trim(), 100)
            };
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int id, d; if (!ReadInput(out id, out d)) return;
            try { _db.ExecuteNonQuery("usp_AddDoctor", BuildParams(id, d)); Info("Doctor added successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnView_Click(object sender, EventArgs e) { LoadData(); }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id, d; if (!ReadInput(out id, out d)) return;
            try { _db.ExecuteNonQuery("usp_UpdateDoctor", BuildParams(id, d)); Info("Doctor updated successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtDoctorID.Text.Trim(), out id)) { Warn("Please enter a valid Doctor ID to delete."); return; }
            if (!Confirm("Delete doctor " + id + "?")) return;
            try { _db.ExecuteNonQuery("usp_DeleteDoctor", P("@DoctorID", SqlDbType.Int, id)); Info("Doctor deleted successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtDoctorID.Text.Trim(), out id)) { Warn("Please enter a valid Doctor ID to search."); return; }
            try
            {
                DataTable dt = _db.ExecuteTable("usp_GetDoctor", P("@DoctorID", SqlDbType.Int, id));
                dgvDoctor.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    cmbDeptID.Text = r["dept_id"].ToString();
                    txtDoctorName.Text = r["name"].ToString();
                    txtSpecialization.Text = r["specialization"].ToString();
                    txtPhone.Text = r["phone"].ToString();
                    txtEmail.Text = r["email"].ToString();
                }
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void ClearFields()
        {
            txtDoctorID.Clear(); cmbDeptID.SelectedIndex = -1; txtDoctorName.Clear();
            txtSpecialization.Clear(); txtPhone.Clear(); txtEmail.Clear();
        }
    }
}
