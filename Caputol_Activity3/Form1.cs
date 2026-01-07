using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Caputol_Activity3
{
    public partial class Form1 : Form
    {
        private DataTable studentTable;
        public Form1()
        {
            InitializeComponent();
            
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            // Set up ListView columns
            lvStudents.Columns.Add("Student ID", 100);
            lvStudents.Columns.Add("Student Name", 150);
            lvStudents.Columns.Add("Course", 100);
            lvStudents.View = View.Details;

            // Set up DataGridView columns
            dgvStudents.Columns.Add("ID", "Student ID");
            dgvStudents.Columns.Add("Name", "Student Name");
            dgvStudents.Columns.Add("Course", "Course");
        }


        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {


            // Validation: Check if all fields are filled
            if (string.IsNullOrWhiteSpace(txtStudentID.Text) || string.IsNullOrWhiteSpace(txtStudentName.Text) || string.IsNullOrWhiteSpace(txtCourse.Text))
            {
                MessageBox.Show("All fields must be filled.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach(ListViewItem item in lvStudents.Items)

            {
                if (item.SubItems[0].Text == txtStudentID.Text)
                {
                    MessageBox.Show("Duplicate Student ID. Please enter a unique ID.", "Duplicate Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            // Add to ListView
            ListViewItem lvi = new ListViewItem(txtStudentID.Text);
            lvi.SubItems.Add(txtStudentName.Text);
            lvi.SubItems.Add(txtCourse.Text);
            lvStudents.Items.Add(lvi);

            // Add to DataGridView
            dgvStudents.Rows.Add(txtStudentID.Text, txtStudentName.Text, txtCourse.Text);


        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtStudentID.Clear();
            txtStudentName.Clear();
            txtCourse.Clear();
        }
    }

}
