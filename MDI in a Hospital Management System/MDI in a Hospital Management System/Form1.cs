using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MDI_in_a_Hospital_Management_System
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void newPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreatePatientForm();
        }

        private void newDoctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateDoctorForm();
        }

        private void newBillingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateBillingForm();
        }

        private void toolStripButtonPatient_Click(object sender, EventArgs e)
        {
            CreatePatientForm();
        }

        private void toolStripButtonDoctor_Click(object sender, EventArgs e)
        {
            CreateDoctorForm();
        }

        private void toolStripButtonBilling_Click(object sender, EventArgs e)
        {
            CreateBillingForm();
        }

        private void toolStripButtonArrange_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void closeAllWindowsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseAllChildForms();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CloseAllChildForms()
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }

        private void CreatePatientForm()
        {
            Form pf = new Form();
            pf.MdiParent = this;
            pf.Text = "Patient Record";
            pf.Size = new Size(420, 260);

            Label lblName = new Label() { Text = "Patient Name:", Location = new Point(10, 15), AutoSize = true };
            TextBox txtName = new TextBox() { Location = new Point(120, 12), Width = 260 };

            Label lblAge = new Label() { Text = "Age:", Location = new Point(10, 50), AutoSize = true };
            TextBox txtAge = new TextBox() { Location = new Point(120, 47), Width = 60 };

            Label lblAddress = new Label() { Text = "Address:", Location = new Point(10, 85), AutoSize = true };
            TextBox txtAddress = new TextBox() { Location = new Point(120, 82), Width = 260 };

            Label lblDiagnosis = new Label() { Text = "Diagnosis:", Location = new Point(10, 120), AutoSize = true };
            TextBox txtDiagnosis = new TextBox() { Location = new Point(120, 117), Width = 260 };

            Button btnSave = new Button() { Text = "Save", Location = new Point(300, 160), Width = 80 };
            btnSave.Click += (s, e) => { MessageBox.Show("Patient saved (demo)", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); };

            pf.Controls.Add(lblName);
            pf.Controls.Add(txtName);
            pf.Controls.Add(lblAge);
            pf.Controls.Add(txtAge);
            pf.Controls.Add(lblAddress);
            pf.Controls.Add(txtAddress);
            pf.Controls.Add(lblDiagnosis);
            pf.Controls.Add(txtDiagnosis);
            pf.Controls.Add(btnSave);

            pf.Show();
        }

        private void CreateDoctorForm()
        {
            Form df = new Form();
            df.MdiParent = this;
            df.Text = "Doctor Profile";
            df.Size = new Size(360, 200);

            Label lblName = new Label() { Text = "Doctor Name:", Location = new Point(10, 15), AutoSize = true };
            TextBox txtName = new TextBox() { Location = new Point(120, 12), Width = 200 };

            Label lblSpec = new Label() { Text = "Specialization:", Location = new Point(10, 50), AutoSize = true };
            TextBox txtSpec = new TextBox() { Location = new Point(120, 47), Width = 200 };

            Button btnSave = new Button() { Text = "Save", Location = new Point(240, 90), Width = 80 };
            btnSave.Click += (s, e) => { MessageBox.Show("Doctor saved (demo)", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); };

            df.Controls.Add(lblName);
            df.Controls.Add(txtName);
            df.Controls.Add(lblSpec);
            df.Controls.Add(txtSpec);
            df.Controls.Add(btnSave);

            df.Show();
        }

        private void CreateBillingForm()
        {
            Form bf = new Form();
            bf.MdiParent = this;
            bf.Text = "Billing";
            bf.Size = new Size(380, 220);

            Label lblPatient = new Label() { Text = "Patient Name:", Location = new Point(10, 15), AutoSize = true };
            TextBox txtPatient = new TextBox() { Location = new Point(120, 12), Width = 220 };

            Label lblAmount = new Label() { Text = "Amount:", Location = new Point(10, 50), AutoSize = true };
            TextBox txtAmount = new TextBox() { Location = new Point(120, 47), Width = 100 };

            Label lblStatus = new Label() { Text = "Payment Status:", Location = new Point(10, 85), AutoSize = true };
            ComboBox cmbStatus = new ComboBox() { Location = new Point(120, 82), Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new string[] { "Unpaid", "Paid", "Partial" });
            cmbStatus.SelectedIndex = 0;

            Button btnSave = new Button() { Text = "Save", Location = new Point(260, 130), Width = 80 };
            btnSave.Click += (s, e) => { MessageBox.Show("Billing saved (demo)", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information); };

            bf.Controls.Add(lblPatient);
            bf.Controls.Add(txtPatient);
            bf.Controls.Add(lblAmount);
            bf.Controls.Add(txtAmount);
            bf.Controls.Add(lblStatus);
            bf.Controls.Add(cmbStatus);
            bf.Controls.Add(btnSave);

            bf.Show();
        }
    }
}
