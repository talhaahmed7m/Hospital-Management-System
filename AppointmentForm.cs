using System;
using System.Data;
using System.Windows.Forms;
using static PROJECT_ASSIGNMENT.Db;

namespace PROJECT_ASSIGNMENT
{
    public partial class AppointmentForm : Form
    {
        private readonly Db _db = new Db();

        public AppointmentForm() { InitializeComponent(); }

        private void AppointmentForm_Load(object sender, EventArgs e)
        {
            _db.FillCombo(cmbDoctorID, "SELECT doctor_id FROM doctor ORDER BY doctor_id");
            _db.FillCombo(cmbPatientID, "SELECT patient_id FROM patient ORDER BY patient_id");
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "Pending", "Confirmed", "Completed", "Cancelled" });

            dtpTime.Format = DateTimePickerFormat.Time;
            dtpTime.ShowUpDown = true;
            dgvAppointment.CellClick += dgvAppointment_CellClick;
            LoadData();
        }

        private void LoadData()
        {
            try { dgvAppointment.DataSource = _db.ExecuteTable("usp_GetAllAppointments"); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void dgvAppointment_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = dgvAppointment.Rows[e.RowIndex];
            txtAppointmentID.Text = Cell(r, "appointment_id");
            cmbDoctorID.Text = Cell(r, "doctor_id");
            cmbPatientID.Text = Cell(r, "patient_id");
            DateTime d; if (DateTime.TryParse(Cell(r, "date"), out d)) dtpDate.Value = d;
            TimeSpan t; if (TimeSpan.TryParse(Cell(r, "time"), out t)) dtpTime.Value = DateTime.Today.Add(t);
            cmbStatus.Text = Cell(r, "status");
            txtReason.Text = Cell(r, "reason");
        }

        private bool ReadInput(out int id, out int doc, out int pat)
        {
            doc = 0; pat = 0;
            if (!int.TryParse(txtAppointmentID.Text.Trim(), out id) || id <= 0)
            { Warn("Please enter a valid positive Appointment ID."); return false; }
            if (!int.TryParse(cmbDoctorID.Text.Trim(), out doc)) { Warn("Please select a Doctor ID."); return false; }
            if (!int.TryParse(cmbPatientID.Text.Trim(), out pat)) { Warn("Please select a Patient ID."); return false; }
            if (cmbStatus.Text.Trim() == "") { Warn("Please select a status."); return false; }
            return true;
        }

        private System.Data.SqlClient.SqlParameter[] BuildParams(int id, int doc, int pat)
        {
            TimeSpan tod = dtpTime.Value.TimeOfDay;
            return new[]
            {
                P("@AppointmentID", SqlDbType.Int, id),
                P("@DoctorID", SqlDbType.Int, doc),
                P("@PatientID", SqlDbType.Int, pat),
                P("@AppointmentDate", SqlDbType.Date, dtpDate.Value.Date),
                P("@AppointmentTime", SqlDbType.Time, new TimeSpan(tod.Hours, tod.Minutes, tod.Seconds)),
                P("@Status", SqlDbType.VarChar, cmbStatus.Text.Trim(), 50),
                P("@Reason", SqlDbType.VarChar, txtReason.Text.Trim(), -1)
            };
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            int id, doc, pat; if (!ReadInput(out id, out doc, out pat)) return;
            try { _db.ExecuteNonQuery("usp_AddAppointment", BuildParams(id, doc, pat)); Info("Appointment added successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnView_Click(object sender, EventArgs e) { LoadData(); }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id, doc, pat; if (!ReadInput(out id, out doc, out pat)) return;
            try { _db.ExecuteNonQuery("usp_UpdateAppointment", BuildParams(id, doc, pat)); Info("Appointment updated successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtAppointmentID.Text.Trim(), out id)) { Warn("Please enter a valid Appointment ID to delete."); return; }
            if (!Confirm("Delete appointment " + id + "?")) return;
            try { _db.ExecuteNonQuery("usp_DeleteAppointment", P("@AppointmentID", SqlDbType.Int, id)); Info("Appointment deleted successfully."); LoadData(); ClearFields(); }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtAppointmentID.Text.Trim(), out id)) { Warn("Please enter a valid Appointment ID to search."); return; }
            try
            {
                DataTable dt = _db.ExecuteTable("usp_GetAppointment", P("@AppointmentID", SqlDbType.Int, id));
                dgvAppointment.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    cmbDoctorID.Text = r["doctor_id"].ToString();
                    cmbPatientID.Text = r["patient_id"].ToString();
                    dtpDate.Value = Convert.ToDateTime(r["date"]);
                    dtpTime.Value = DateTime.Today.Add((TimeSpan)r["time"]);
                    cmbStatus.Text = r["status"].ToString();
                    txtReason.Text = r["reason"].ToString();
                }
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void btnClear_Click(object sender, EventArgs e) { ClearFields(); }

        private void ClearFields()
        {
            txtAppointmentID.Clear(); cmbDoctorID.SelectedIndex = -1; cmbPatientID.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1; dtpDate.Value = DateTime.Now; dtpTime.Value = DateTime.Now;
            txtReason.Clear();
        }
    }
}
