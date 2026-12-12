using System;
using System.Windows.Forms;

namespace Week3_Prototype
{
    public partial class Form1 : Form
    {
        DatabaseHelper db = new DatabaseHelper();

        public Form1()
        {
            InitializeComponent();
            lstQueue.DisplayMember = "FullName";
            lstQueue.ValueMember = "StudentId";
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                lstQueue.DataSource = db.GetAllStudents();
                lblStatus.Text = "Data loaded.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out int year)) return;

            try
            {
                if (db.AddStudent(txtName.Text.Trim(), txtCourse.Text.Trim(), year))
                {
                    lblStatus.Text = "Student added successfully.";
                    txtName.Clear(); txtCourse.Clear(); txtYear.Clear();
                    btnLoad_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding student: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (lstQueue.SelectedIndex == -1)
            {
                MessageBox.Show("Select a student to update.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateInputs(out int year)) return;

            try
            {
                int id = (int)lstQueue.SelectedValue;
                if (db.UpdateStudent(id, txtName.Text.Trim(), txtCourse.Text.Trim(), year))
                {
                    lblStatus.Text = "Student updated successfully.";
                    btnLoad_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstQueue.SelectedIndex == -1)
            {
                MessageBox.Show("Select a student to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete this student?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    int id = (int)lstQueue.SelectedValue;
                    if (db.DeleteStudent(id))
                    {
                        lblStatus.Text = "Student deleted.";
                        btnLoad_Click(null, null);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private bool ValidateInputs(out int year)
        {
            year = 0;
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCourse.Text))
            {
                MessageBox.Show("Name and Course are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtYear.Text, out year))
            {
                MessageBox.Show("Year must be a number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (year < 1 || year > 4)
            {
                MessageBox.Show("Year level must be between 1 and 4.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}