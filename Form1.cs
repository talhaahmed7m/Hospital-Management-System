
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROJECT_ASSIGNMENT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnPatient_Click(object sender, EventArgs e)
        {
            PatientForm f = new PatientForm();
            f.Show();
        }

        private void btnDoctor_Click(object sender, EventArgs e)
        {
            DoctorForm f = new DoctorForm();
            f.Show();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            StaffForm f = new StaffForm();
            f.Show();
        }

        private void btnDepartment_Click(object sender, EventArgs e)
        {
            DepartmentForm f = new DepartmentForm();
            f.Show();
        }

        private void btnAppointment_Click(object sender, EventArgs e)
        {
            AppointmentForm f = new AppointmentForm();
            f.Show();
        }

        private void btnTreatment_Click(object sender, EventArgs e)
        {
            TreatmentForm f = new TreatmentForm();
            f.Show();
        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            BillForm f = new BillForm();
            f.Show();
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            PaymentForm f = new PaymentForm();
            f.Show();
        }

        
    }
}
