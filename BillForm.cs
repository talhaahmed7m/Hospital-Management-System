using System;
using System.Data;
using System.Windows.Forms;
using static PROJECT_ASSIGNMENT.Db;

namespace PROJECT_ASSIGNMENT
{
    public partial class BillForm : Form
    {
        private readonly Db _db = new Db();

        public BillForm() { InitializeComponent(); }

        private void BillForm_Load(object sender, EventArgs e)
        {
            _db.FillCombo(cmbPatientID, "SELECT patient_id FROM patient ORDER BY patient_id");
            _db.FillCombo(cmbTreatmentID, "SELECT treatment_id FROM treatment ORDER BY treatment_id");
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Unpaid", "Paid", "Partial" });
            dgvBill.CellClick += dgvBill_CellClick;
            LoadData();
        }

        private void LoadData()
        {
            try { dgvBill.DataSource = _db.ExecuteTable("usp_GetAllBills"); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void dgvBill_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvBill.Rows[e.RowIndex];
            txtBillID.Text = Cell(r, "bill_id");
            cmbPatientID.Text = Cell(r, "patient_id");
            cmbTreatmentID.Text = Cell(r, "treatment_id");
            cmbStatus.Text = Cell(r, "status");
            DateTime d; if (DateTime.TryParse(Cell(r, "bill_date"), out d)) dtpBillDate.Value = d;
            txtTotalAmount.Text = Cell(r, "total_amount");
        }

        private bool ReadInput(out int id, out int pat, out int tr, out decimal amount)
        {
            pat = 0; tr = 0; amount = 0;
            if (!int.TryParse(txtBillID.Text.Trim(), out id) || id <= 0)
            { Warn("Please enter a valid positive Bill ID."); return false; }
            if (!int.TryParse(cmbPatientID.Text.Trim(), out pat)) { Warn("Please select a Patient ID."); return false; }
            if (!int.TryParse(cmbTreatmentID.Text.Trim(), out tr)) { Warn("Please select a Treatment ID."); return false; }
            if (cmbStatus.Text.Trim() == "") { Warn("Please select a status."); return false; }
            if (!decimal.TryParse(txtTotalAmount.Text.Trim(), out amount) || amount < 0)
            { Warn("Please enter a valid total amount (0 or more)."); return false; }
            return true;
        }

        private System.Data.SqlClient.SqlParameter[] BuildParams(int id, int pat, int tr, decimal amount)
        {
            return new[]
            {
                P("@BillID", SqlDbType.Int, id),
                P("@PatientID", SqlDbType.Int, pat),
                P("@TreatmentID", SqlDbType.Int, tr),
                P("@Status", SqlDbType.VarChar, cmbStatus.Text.Trim(), 50),
                P("@BillDate", SqlDbType.Date, dtpBillDate.Value.Date),
                Dec("@TotalAmount", amount)
            };
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int id, pat, tr; decimal amt; if (!ReadInput(out id, out pat, out tr, out amt)) return;
            try { _db.ExecuteNonQuery("usp_AddBill", BuildParams(id, pat, tr, amt)); Info("Bill added successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnView_Click(object sender, EventArgs e) { LoadData(); }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id, pat, tr; decimal amt; if (!ReadInput(out id, out pat, out tr, out amt)) return;
            try { _db.ExecuteNonQuery("usp_UpdateBill", BuildParams(id, pat, tr, amt)); Info("Bill updated successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtBillID.Text.Trim(), out id)) { Warn("Please enter a valid Bill ID to delete."); return; }
            if (!Confirm("Delete bill " + id + "?")) return;
            try { _db.ExecuteNonQuery("usp_DeleteBill", P("@BillID", SqlDbType.Int, id)); Info("Bill deleted successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtBillID.Text.Trim(), out id)) { Warn("Please enter a valid Bill ID to search."); return; }
            try
            {
                DataTable dt = _db.ExecuteTable("usp_GetBill", P("@BillID", SqlDbType.Int, id));
                dgvBill.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    cmbPatientID.Text = r["patient_id"].ToString();
                    cmbTreatmentID.Text = r["treatment_id"].ToString();
                    cmbStatus.Text = r["status"].ToString();
                    dtpBillDate.Value = Convert.ToDateTime(r["bill_date"]);
                    txtTotalAmount.Text = r["total_amount"].ToString();
                }
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void ClearFields()
        {
            txtBillID.Clear(); cmbPatientID.SelectedIndex = -1; cmbTreatmentID.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1; dtpBillDate.Value = DateTime.Now; txtTotalAmount.Clear();
        }
    }
}
