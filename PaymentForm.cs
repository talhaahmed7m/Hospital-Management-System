using System;
using System.Data;
using System.Windows.Forms;
using static PROJECT_ASSIGNMENT.Db;

namespace PROJECT_ASSIGNMENT
{
    public partial class PaymentForm : Form
    {
        private readonly Db _db = new Db();

        public PaymentForm() { InitializeComponent(); }

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            _db.FillCombo(cmbBillID, "SELECT bill_id FROM bill ORDER BY bill_id");
            cmbMethod.Items.Clear();
            cmbMethod.Items.AddRange(new object[] { "Cash", "Credit Card", "Debit Card", "Insurance", "Online" });
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Success", "Failed", "Pending" });
            dgvPayment.CellClick += dgvPayment_CellClick;
            LoadData();
        }

        private void LoadData()
        {
            try { dgvPayment.DataSource = _db.ExecuteTable("usp_GetAllPayments"); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void dgvPayment_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvPayment.Rows[e.RowIndex];
            txtPaymentID.Text = Cell(r, "payment_id");
            cmbBillID.Text = Cell(r, "bill_id");
            cmbMethod.Text = Cell(r, "method");
            cmbStatus.Text = Cell(r, "status");
            DateTime d; if (DateTime.TryParse(Cell(r, "payment_date"), out d)) dtpPaymentDate.Value = d;
            txtAmount.Text = Cell(r, "amount");
        }

        private bool ReadInput(out int id, out int bill, out decimal amount)
        {
            bill = 0; amount = 0;
            if (!int.TryParse(txtPaymentID.Text.Trim(), out id) || id <= 0)
            { Warn("Please enter a valid positive Payment ID."); return false; }
            if (!int.TryParse(cmbBillID.Text.Trim(), out bill)) { Warn("Please select a Bill ID."); return false; }
            if (cmbMethod.Text.Trim() == "") { Warn("Please select a payment method."); return false; }
            if (cmbStatus.Text.Trim() == "") { Warn("Please select a payment status."); return false; }
            if (!decimal.TryParse(txtAmount.Text.Trim(), out amount) || amount < 0)
            { Warn("Please enter a valid amount (0 or more)."); return false; }
            return true;
        }

        private System.Data.SqlClient.SqlParameter[] BuildParams(int id, int bill, decimal amount)
        {
            return new[]
            {
                P("@PaymentID", SqlDbType.Int, id),
                P("@BillID", SqlDbType.Int, bill),
                P("@Method", SqlDbType.VarChar, cmbMethod.Text.Trim(), 50),
                P("@PaymentStatus", SqlDbType.VarChar, cmbStatus.Text.Trim(), 50),
                P("@PaymentDate", SqlDbType.Date, dtpPaymentDate.Value.Date),
                Dec("@Amount", amount)
            };
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int id, bill; decimal amt; if (!ReadInput(out id, out bill, out amt)) return;
            try { _db.ExecuteNonQuery("usp_RecordPayment", BuildParams(id, bill, amt)); Info("Payment recorded and bill status updated."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnView_Click(object sender, EventArgs e) { LoadData(); }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id, bill; decimal amt; if (!ReadInput(out id, out bill, out amt)) return;
            try { _db.ExecuteNonQuery("usp_UpdatePayment", BuildParams(id, bill, amt)); Info("Payment updated successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtPaymentID.Text.Trim(), out id)) { Warn("Please enter a valid Payment ID to delete."); return; }
            if (!Confirm("Delete payment " + id + "?")) return;
            try { _db.ExecuteNonQuery("usp_DeletePayment", P("@PaymentID", SqlDbType.Int, id)); Info("Payment deleted successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtPaymentID.Text.Trim(), out id)) { Warn("Please enter a valid Payment ID to search."); return; }
            try
            {
                DataTable dt = _db.ExecuteTable("usp_GetPayment", P("@PaymentID", SqlDbType.Int, id));
                dgvPayment.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    cmbBillID.Text = r["bill_id"].ToString();
                    cmbMethod.Text = r["method"].ToString();
                    cmbStatus.Text = r["status"].ToString();
                    dtpPaymentDate.Value = Convert.ToDateTime(r["payment_date"]);
                    txtAmount.Text = r["amount"].ToString();
                }
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void ClearFields()
        {
            txtPaymentID.Clear(); cmbBillID.SelectedIndex = -1; cmbMethod.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1; dtpPaymentDate.Value = DateTime.Now; txtAmount.Clear();
        }
    }
}
