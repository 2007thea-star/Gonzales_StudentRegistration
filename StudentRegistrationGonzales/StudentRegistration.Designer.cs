namespace StudentRegistrationGonzales
{
    partial class StudentRegistration
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbn1 = new Label();
            lbn2 = new Label();
            lbn3 = new Label();
            lbn4 = new Label();
            lbn5 = new Label();
            lbn6 = new Label();
            lbn7 = new Label();
            lbn8 = new Label();
            lbn9 = new Label();
            lbn10 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            comboBox1 = new ComboBox();
            textBox4 = new TextBox();
            comboBox2 = new ComboBox();
            pictureBox1 = new PictureBox();
            btn1 = new Button();
            btn2 = new Button();
            textBox5 = new ComboBox();
            back = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lbn1
            // 
            lbn1.AutoSize = true;
            lbn1.Font = new Font("Book Antiqua", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbn1.Location = new Point(235, 25);
            lbn1.Name = "lbn1";
            lbn1.Size = new Size(327, 40);
            lbn1.TabIndex = 0;
            lbn1.Text = "Student Registration";
            // 
            // lbn2
            // 
            lbn2.AutoSize = true;
            lbn2.Font = new Font("Book Antiqua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbn2.Location = new Point(135, 99);
            lbn2.Name = "lbn2";
            lbn2.Size = new Size(115, 24);
            lbn2.TabIndex = 1;
            lbn2.Text = "First Name:";
            // 
            // lbn3
            // 
            lbn3.AutoSize = true;
            lbn3.Font = new Font("Book Antiqua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbn3.Location = new Point(135, 138);
            lbn3.Name = "lbn3";
            lbn3.Size = new Size(112, 24);
            lbn3.TabIndex = 2;
            lbn3.Text = "Last Name:";
            // 
            // lbn4
            // 
            lbn4.AutoSize = true;
            lbn4.Font = new Font("Book Antiqua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbn4.Location = new Point(135, 174);
            lbn4.Name = "lbn4";
            lbn4.Size = new Size(139, 24);
            lbn4.TabIndex = 3;
            lbn4.Text = "Middle Initial:";
            // 
            // lbn5
            // 
            lbn5.AutoSize = true;
            lbn5.Font = new Font("Book Antiqua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbn5.Location = new Point(135, 213);
            lbn5.Name = "lbn5";
            lbn5.Size = new Size(99, 24);
            lbn5.TabIndex = 4;
            lbn5.Text = "Birthdate:";
            lbn5.Click += lbn5_Click;
            // 
            // lbn6
            // 
            lbn6.AutoSize = true;
            lbn6.Font = new Font("Book Antiqua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbn6.Location = new Point(135, 252);
            lbn6.Name = "lbn6";
            lbn6.Size = new Size(82, 24);
            lbn6.TabIndex = 5;
            lbn6.Text = "Gender:";
            lbn6.Click += lbn6_Click;
            // 
            // lbn7
            // 
            lbn7.AutoSize = true;
            lbn7.Font = new Font("Book Antiqua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbn7.Location = new Point(135, 288);
            lbn7.Name = "lbn7";
            lbn7.Size = new Size(89, 24);
            lbn7.TabIndex = 6;
            lbn7.Text = "Address:";
            // 
            // lbn8
            // 
            lbn8.AutoSize = true;
            lbn8.Font = new Font("Book Antiqua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbn8.Location = new Point(135, 328);
            lbn8.Name = "lbn8";
            lbn8.Size = new Size(78, 24);
            lbn8.TabIndex = 7;
            lbn8.Text = "Course:";
            // 
            // lbn9
            // 
            lbn9.AutoSize = true;
            lbn9.Font = new Font("Book Antiqua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbn9.Location = new Point(135, 368);
            lbn9.Name = "lbn9";
            lbn9.Size = new Size(56, 24);
            lbn9.TabIndex = 8;
            lbn9.Text = "Year:";
            // 
            // lbn10
            // 
            lbn10.AutoSize = true;
            lbn10.Font = new Font("Book Antiqua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbn10.Location = new Point(135, 403);
            lbn10.Name = "lbn10";
            lbn10.Size = new Size(71, 24);
            lbn10.TabIndex = 9;
            lbn10.Text = "Image:";
            lbn10.Click += label1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(291, 96);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(327, 27);
            textBox1.TabIndex = 10;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(291, 135);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(327, 27);
            textBox2.TabIndex = 11;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(291, 171);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(327, 27);
            textBox3.TabIndex = 12;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(291, 211);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(327, 27);
            dateTimePicker1.TabIndex = 13;
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Female", "Male" });
            comboBox1.Location = new Point(291, 248);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(327, 28);
            comboBox1.TabIndex = 14;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(291, 285);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(327, 27);
            textBox4.TabIndex = 15;
            // 
            // comboBox2
            // 
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "BSIT", "BSME", "BTVTED", "BSN" });
            comboBox2.Location = new Point(291, 324);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(327, 28);
            comboBox2.TabIndex = 16;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(291, 403);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(187, 155);
            pictureBox1.TabIndex = 18;
            pictureBox1.TabStop = false;
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn1.Location = new Point(681, 520);
            btn1.Name = "btn1";
            btn1.Size = new Size(84, 33);
            btn1.TabIndex = 19;
            btn1.Text = "Save";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // btn2
            // 
            btn2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn2.Location = new Point(339, 575);
            btn2.Name = "btn2";
            btn2.Size = new Size(84, 33);
            btn2.TabIndex = 20;
            btn2.Text = "Browse";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += btn2_Click;
            // 
            // textBox5
            // 
            textBox5.DropDownStyle = ComboBoxStyle.DropDownList;
            textBox5.FormattingEnabled = true;
            textBox5.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
            textBox5.Location = new Point(290, 361);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(327, 28);
            textBox5.TabIndex = 21;
            // 
            // back
            // 
            back.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            back.Location = new Point(58, 520);
            back.Name = "back";
            back.Size = new Size(84, 33);
            back.TabIndex = 22;
            back.Text = "Back";
            back.UseVisualStyleBackColor = true;
            back.Click += browse_Click;
            // 
            // StudentRegistration
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(800, 634);
            Controls.Add(back);
            Controls.Add(textBox5);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(pictureBox1);
            Controls.Add(comboBox2);
            Controls.Add(textBox4);
            Controls.Add(comboBox1);
            Controls.Add(dateTimePicker1);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(lbn10);
            Controls.Add(lbn9);
            Controls.Add(lbn8);
            Controls.Add(lbn7);
            Controls.Add(lbn6);
            Controls.Add(lbn5);
            Controls.Add(lbn4);
            Controls.Add(lbn3);
            Controls.Add(lbn2);
            Controls.Add(lbn1);
            Name = "StudentRegistration";
            Text = "StudentRegistration";
            Load += StudentRegistration_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbn1;
        private Label lbn2;
        private Label lbn3;
        private Label lbn4;
        private Label lbn5;
        private Label lbn6;
        private Label lbn7;
        private Label label1;
        private Label lbn8;
        private Label lbn9;
        private Label lbn10;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private DateTimePicker dateTimePicker1;
        private ComboBox comboBox1;
        private TextBox textBox4;
        private ComboBox comboBox2;
        private PictureBox pictureBox1;
        private Button btn1;
        private Button btn2;
        private ComboBox textBox5;
        private Button back;
    }
}