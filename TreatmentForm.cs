using System;
using System.Data;
using System.Windows.Forms;
using static PROJECT_ASSIGNMENT.Db;

namespace PROJECT_ASSIGNMENT
{
    public partial class TreatmentForm : Form
    {
        private readonly Db _db = new Db();

        public TreatmentForm() { InitializeComponent(); }

        private void TreatmentForm_Load(object sender, EventArgs e)
        {
            _db.FillCombo(cmbDoctorID, "SELECT doctor_id FROM doctor ORDER BY doctor_id");
            _db.FillCombo(cmbPatientID, "SELECT patient_id FROM patient ORDER BY patient_id");
            dgvTreatment.CellClick += dgvTreatment_CellClick;
            LoadData();
        }

        private void LoadData()
        {
            try { dgvTreatment.DataSource = _db.ExecuteTable("usp_GetAllTreatments"); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void dgvTreatment_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvTreatment.Rows[e.RowIndex];
            txtTreatmentID.Text = Cell(r, "treatment_id");
            cmbDoctorID.Text = Cell(r, "doctor_id");
            cmbPatientID.Text = Cell(r, "patient_id");
            txtTreatmentName.Text = Cell(r, "name");
            txtDescription.Text = Cell(r, "description");
            txtCost.Text = Cell(r, "cost");
        }

        private bool ReadInput(out int id, out int doc, out int pat, out decimal cost)
        {
            doc = 0; pat = 0; cost = 0;
            if (!int.TryParse(txtTreatmentID.Text.Trim(), out id) || id <= 0)
            { Warn("Please enter a valid positive Treatment ID."); return false; }
            if (!int.TryParse(cmbDoctorID.Text.Trim(), out doc)) { Warn("Please select a Doctor ID."); return false; }
            if (!int.TryParse(cmbPatientID.Text.Trim(), out pat)) { Warn("Please select a Patient ID."); return false; }
            if (txtTreatmentName.Text.Trim() == "") { Warn("Treatment name is required."); return false; }
            if (!decimal.TryParse(txtCost.Text.Trim(), out cost) || cost < 0)
            { Warn("Please enter a valid cost (0 or more)."); return false; }
            return true;
        }

        private System.Data.SqlClient.SqlParameter[] BuildParams(int id, int doc, int pat, decimal cost)
        {
            return new[]
            {
                P("@TreatmentID", SqlDbType.Int, id),
                P("@DoctorID", SqlDbType.Int, doc),
                P("@PatientID", SqlDbType.Int, pat),
                P("@TreatmentName", SqlDbType.VarChar, txtTreatmentName.Text.Trim(), 100),
                P("@Description", SqlDbType.VarChar, txtDescription.Text.Trim(), -1),
                Dec("@Cost", cost)
            };
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int id, doc, pat; decimal cost; if (!ReadInput(out id, out doc, out pat, out cost)) return;
            try { _db.ExecuteNonQuery("usp_AddTreatment", BuildParams(id, doc, pat, cost)); Info("Treatment added successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnView_Click(object sender, EventArgs e) { LoadData(); }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id, doc, pat; decimal cost; if (!ReadInput(out id, out doc, out pat, out cost)) return;
            try { _db.ExecuteNonQuery("usp_UpdateTreatment", BuildParams(id, doc, pat, cost)); Info("Treatment updated successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtTreatmentID.Text.Trim(), out id)) { Warn("Please enter a valid Treatment ID to delete."); return; }
            if (!Confirm("Delete treatment " + id + "?")) return;
            try { _db.ExecuteNonQuery("usp_DeleteTreatment", P("@TreatmentID", SqlDbType.Int, id)); Info("Treatment deleted successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtTreatmentID.Text.Trim(), out id)) { Warn("Please enter a valid Treatment ID to search."); return; }
            try
            {
                DataTable dt = _db.ExecuteTable("usp_GetTreatment", P("@TreatmentID", SqlDbType.Int, id));
                dgvTreatment.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    cmbDoctorID.Text = r["doctor_id"].ToString();
                    cmbPatientID.Text = r["patient_id"].ToString();
                    txtTreatmentName.Text = r["name"].ToString();
                    txtDescription.Text = r["description"].ToString();
                    txtCost.Text = r["cost"].ToString();
                }
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void ClearFields()
        {
            txtTreatmentID.Clear(); cmbDoctorID.SelectedIndex = -1; cmbPatientID.SelectedIndex = -1;
            txtTreatmentName.Clear(); txtDescription.Clear(); txtCost.Clear();
        }
    }
}
