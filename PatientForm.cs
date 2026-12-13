using System;
using System.Data;
using System.Windows.Forms;
using static PROJECT_ASSIGNMENT.Db;

namespace PROJECT_ASSIGNMENT
{
    public partial class PatientForm : Form
    {
        private readonly Db _db = new Db();

        public PatientForm() { InitializeComponent(); }

        private void PatientForm_Load(object sender, EventArgs e)
        {
            cmbGender.Items.Clear();
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            dgvPatient.CellClick += dgvPatient_CellClick;
            LoadData();
        }

        private void LoadData()
        {
            try { dgvPatient.DataSource = _db.ExecuteTable("usp_GetAllPatients"); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void dgvPatient_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvPatient.Rows[e.RowIndex];
            txtPatientID.Text = Cell(r, "patient_id");
            txtName.Text = Cell(r, "name");
            DateTime dob; if (DateTime.TryParse(Cell(r, "dob"), out dob)) dtpDOB.Value = dob;
            cmbGender.Text = Cell(r, "gender");
            txtAddress.Text = Cell(r, "address");
            txtPhone.Text = Cell(r, "phone");
        }

        private bool ReadInput(out int id)
        {
            if (!int.TryParse(txtPatientID.Text.Trim(), out id) || id <= 0)
            { Warn("Please enter a valid positive Patient ID."); return false; }
            if (txtName.Text.Trim() == "")
            { Warn("Patient name is required."); return false; }
            if (cmbGender.Text.Trim() == "")
            { Warn("Please select a gender."); return false; }
            if (dtpDOB.Value.Date > DateTime.Today)
            { Warn("Date of birth cannot be in the future."); return false; }
            return true;
        }

        private System.Data.SqlClient.SqlParameter[] BuildParams(int id)
        {
            return new[]
            {
                P("@PatientID", SqlDbType.Int, id),
                P("@Name", SqlDbType.VarChar, txtName.Text.Trim(), 100),
                P("@DOB", SqlDbType.Date, dtpDOB.Value.Date),
                P("@Gender", SqlDbType.VarChar, cmbGender.Text.Trim(), 20),
                P("@Address", SqlDbType.VarChar, txtAddress.Text.Trim(), -1),
                P("@Phone", SqlDbType.VarChar, txtPhone.Text.Trim(), 20)
            };
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int id; if (!ReadInput(out id)) return;
            try
            {
                _db.ExecuteNonQuery("usp_AddPatient", BuildParams(id));
                Info("Patient added successfully.");
                LoadData(); ClearFields();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnView_Click(object sender, EventArgs e) { LoadData(); }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id; if (!ReadInput(out id)) return;
            try
            {
                _db.ExecuteNonQuery("usp_UpdatePatient", BuildParams(id));
                Info("Patient updated successfully.");
                LoadData(); ClearFields();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtPatientID.Text.Trim(), out id)) { Warn("Please enter a valid Patient ID to delete."); return; }
            if (!Confirm("Delete patient " + id + "?")) return;
            try
            {
                _db.ExecuteNonQuery("usp_DeletePatient", P("@PatientID", SqlDbType.Int, id));
                Info("Patient deleted successfully.");
                LoadData(); ClearFields();
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtPatientID.Text.Trim(), out id)) { Warn("Please enter a valid Patient ID to search."); return; }
            try
            {
                DataTable dt = _db.ExecuteTable("usp_GetPatientDetails", P("@PatientID", SqlDbType.Int, id));
                dgvPatient.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    txtName.Text = r["name"].ToString();
                    if (r["dob"] != DBNull.Value) dtpDOB.Value = Convert.ToDateTime(r["dob"]);
                    cmbGender.Text = r["gender"].ToString();
                    txtAddress.Text = r["address"].ToString();
                    txtPhone.Text = r["phone"].ToString();
                }
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void ClearFields()
        {
            txtPatientID.Clear(); txtName.Clear(); txtAddress.Clear(); txtPhone.Clear();
            cmbGender.SelectedIndex = -1; dtpDOB.Value = DateTime.Now;
        }
    }
}
