using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace StudentRegistrationGonzales
{
    public partial class StudentInformation : Form
    {
        
        private Student _selectedStudent;

        public StudentInformation(Student selectedStudent)
        {
            InitializeComponent();
            _selectedStudent = selectedStudent; 

            if (selectedStudent != null)
            {
                lbn2.Text = $"Name: {selectedStudent.FirstName} {selectedStudent.LastName}";
                lbn3.Text = $"Age: {selectedStudent.Birthdate}";
                lbn4.Text = $"Gender: {selectedStudent.Gender}";
                label1.Text = $"Course: {selectedStudent.Course}";
                lbn6.Text = $"Year: {selectedStudent.Year}";
                lbn7.Text = $"Address: {selectedStudent.Address}";

                if (selectedStudent.ImageData != null)
                {
                    using (var ms = new System.IO.MemoryStream(selectedStudent.ImageData))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void lbn6_Click(object sender, EventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {
           
            StudentRegistration editForm = new StudentRegistration(_selectedStudent);
            editForm.Show();
            this.Close();
        }

        private void StudentInformation_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void lbn7_Click(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            this.Hide();
            StudentList f = new StudentList();
            f.Show();
        }
    }
}