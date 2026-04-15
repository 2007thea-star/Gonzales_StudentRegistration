using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using System.Drawing;  
using System.Drawing.Imaging;  

namespace StudentRegistrationGonzales
{
    public partial class StudentRegistration : Form
    {
        private List<Student> students;
        private readonly string filePath = @"C:\Users\Mary Althea Gonzales\source\repos\StudentRegistrationGonzales\students.json";
        private Student _editingStudent;
        private bool _isEditMode = false;

        public StudentRegistration()
        {
            InitializeComponent();
            students = new List<Student>();
            LoadStudents();
            btn1.Click += Save_Click;
            btn2.Click += btnBrowse_Click;

        }

        private void LoadStudents()
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                Form1.StudentList = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
            }
        }

        private void SaveStudents()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(Form1.StudentList, options);
                File.WriteAllText(filePath, json);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving students: {ex.Message}");
            }

        }

        private void Save_Click(object sender, EventArgs e)
        {
            string firstName = textBox1.Text.Trim();
            string lastName = textBox2.Text.Trim();
            string middleInitial = textBox3.Text.Trim();
            string birthdate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string gender = comboBox1.SelectedItem?.ToString() ?? "";
            string address = textBox4.Text.Trim();
            string course = comboBox2.SelectedItem?.ToString() ?? "";
            string year = textBox5.Text.Trim();

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("Please enter the First Name and Last Name.");
                return;
            }


            byte[] imageData = null;
            if (pictureBox1.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    pictureBox1.Image.Save(ms, ImageFormat.Jpeg);
                    imageData = ms.ToArray();
                }
            }

            Student student = new Student
            {
                FirstName = firstName,
                LastName = lastName,
                MiddleInitial = middleInitial,
                Birthdate = birthdate,
                Gender = gender,
                Address = address,
                Course = course,
                Year = year,
                ImageData = imageData
            };

            Form1.StudentList.Add(student);

            SaveStudents();

            MessageBox.Show("Student saved successfully!");


            ClearForm();

            if (string.IsNullOrWhiteSpace(textBox1.Text)) return;
            {
                MessageBox.Show("Please enter the First Name and Last Name.");
                return;
            }

            if (currentStudent != null)
            {

                currentStudent.FirstName = textBox1.Text;
                currentStudent.LastName = textBox2.Text;

                MessageBox.Show("Student updated successfully!");
            }
            else
            {

                Student studentdata = new Student
                {
                    FirstName = textBox1.Text,
                    LastName = textBox2.Text,
                    MiddleInitial = textBox3.Text,
                    Birthdate = dateTimePicker1.Value.ToString("yyyy-MM-dd"),
                    Gender = comboBox1.SelectedItem?.ToString() ?? "",
                    Address = textBox4.Text,
                    Course = comboBox2.SelectedItem?.ToString() ?? "",
                    Year = textBox5.Text,
                    ImageData = currentStudent?.ImageData
                };
                Form1.StudentList.Add(student);
                MessageBox.Show("Student saved successfully!");
            }


            SaveStudents();
            this.Close();
        }

        private void ClearForm()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            comboBox1.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
            pictureBox1.Image = null;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                openFileDialog.Title = "Select a Student Image";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void lbn6_Click(object sender, EventArgs e) { }
        private void lbn5_Click(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void btn1_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e) { }

        private void browse_Click(object sender, EventArgs e)
        {
            {
                this.Hide();
            }
            Form1 f = new Form1();
            f.Show();
        }

        private void StudentRegistration_Load(object sender, EventArgs e)
        {

        }


        public StudentRegistration(Student studentToEdit)
        {
            InitializeComponent();
            LoadStudents();


            textBox1.Text = studentToEdit.FirstName;
            textBox2.Text = studentToEdit.LastName;
            textBox3.Text = studentToEdit.MiddleInitial;
            textBox4.Text = studentToEdit.Address;
            textBox5.Text = studentToEdit.Year;
            comboBox1.SelectedItem = studentToEdit.Gender;
            comboBox2.SelectedItem = studentToEdit.Course;


            if (studentToEdit.ImageData != null)
            {
                using (MemoryStream ms = new MemoryStream(studentToEdit.ImageData))
                {
                    pictureBox1.Image = Image.FromStream(ms);
                }
            }


            btn1.Text = "Update";


            this.currentStudent = studentToEdit;
        }


        private Student currentStudent = null;

        private void btn2_Click(object sender, EventArgs e)
        {

        }
    }
}