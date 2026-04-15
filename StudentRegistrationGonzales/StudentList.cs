using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace StudentRegistrationGonzales
{
    public partial class StudentList : Form
    {
        private object dataGridview1;

        public StudentList()
        {
            InitializeComponent();
        }

        private void StudentList_Load(object sender, EventArgs e)
        {
            
            dataGridView2.AutoGenerateColumns = false;

            
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = Form1.StudentList;

           
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.ReadOnly = true;


        }


        private void btn1_Click(object sender, EventArgs e)
        {
            {
                this.Hide();
            }
            Form1 f = new Form1();
            f.Show();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dataGridView2_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            {
                
                if (e.RowIndex >= 0)
                {
                    
                    Student selectedStudent = dataGridView2.Rows[e.RowIndex].DataBoundItem as Student;

                    if (selectedStudent != null)
                    {
                        
                        StudentInformation infoForm = new StudentInformation(selectedStudent);
                        infoForm.ShowDialog();
                    }
                }
            }


        }
        private void StudentList_Activated(object sender, EventArgs e)
        {
            
            dataGridView2.DataSource = null;
            dataGridView2.DataSource = Form1.StudentList;
        }


    }

}
