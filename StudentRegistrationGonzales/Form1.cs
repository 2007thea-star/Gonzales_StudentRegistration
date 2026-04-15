namespace StudentRegistrationGonzales
{
    public partial class Form1 : Form
    {
        public static List<Student> StudentList = new List<Student>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            {
                this.Hide();
            }
            StudentList f = new StudentList();
            f.Show();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            {
                this.Hide();

            }
            StudentRegistration f = new StudentRegistration();
            f.Show();
        }   
    }
}
