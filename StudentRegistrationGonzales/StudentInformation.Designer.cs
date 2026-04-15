namespace StudentRegistrationGonzales
{
    partial class StudentInformation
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
            lbn6 = new Label();
            pictureBox1 = new PictureBox();
            lbn7 = new Label();
            btn1 = new Button();
            btn2 = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lbn1
            // 
            lbn1.AutoSize = true;
            lbn1.Font = new Font("Book Antiqua", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbn1.Location = new Point(234, 29);
            lbn1.Name = "lbn1";
            lbn1.Size = new Size(325, 40);
            lbn1.TabIndex = 1;
            lbn1.Text = "Student Information";
            // 
            // lbn2
            // 
            lbn2.AutoSize = true;
            lbn2.Font = new Font("Book Antiqua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbn2.Location = new Point(318, 98);
            lbn2.Name = "lbn2";
            lbn2.Size = new Size(70, 24);
            lbn2.TabIndex = 2;
            lbn2.Text = "Name:";
            // 
            // lbn3
            // 
            lbn3.AutoSize = true;
            lbn3.Font = new Font("Book Antiqua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbn3.Location = new Point(318, 139);
            lbn3.Name = "lbn3";
            lbn3.Size = new Size(52, 24);
            lbn3.TabIndex = 4;
            lbn3.Text = "Age:";
            // 
            // lbn4
            // 
            lbn4.AutoSize = true;
            lbn4.Font = new Font("Book Antiqua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbn4.Location = new Point(318, 179);
            lbn4.Name = "lbn4";
            lbn4.Size = new Size(82, 24);
            lbn4.TabIndex = 6;
            lbn4.Text = "Gender:";
            // 
            // lbn6
            // 
            lbn6.AutoSize = true;
            lbn6.Font = new Font("Book Antiqua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbn6.Location = new Point(318, 258);
            lbn6.Name = "lbn6";
            lbn6.Size = new Size(56, 24);
            lbn6.TabIndex = 11;
            lbn6.Text = "Year:";
            lbn6.Click += lbn6_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(131, 98);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(168, 184);
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // lbn7
            // 
            lbn7.AutoSize = true;
            lbn7.Font = new Font("Book Antiqua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbn7.Location = new Point(318, 292);
            lbn7.Name = "lbn7";
            lbn7.Size = new Size(89, 24);
            lbn7.TabIndex = 14;
            lbn7.Text = "Address:";
            lbn7.Click += lbn7_Click;
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn1.Location = new Point(663, 387);
            btn1.Name = "btn1";
            btn1.Size = new Size(94, 29);
            btn1.TabIndex = 16;
            btn1.Text = "Edit";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // btn2
            // 
            btn2.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn2.Location = new Point(49, 387);
            btn2.Name = "btn2";
            btn2.Size = new Size(94, 29);
            btn2.TabIndex = 17;
            btn2.Text = "Back";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += btn2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Book Antiqua", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(318, 217);
            label1.Name = "label1";
            label1.Size = new Size(78, 24);
            label1.TabIndex = 18;
            label1.Text = "Course:";
            label1.Click += label1_Click_1;
            // 
            // StudentInformation
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSteelBlue;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(lbn7);
            Controls.Add(pictureBox1);
            Controls.Add(lbn6);
            Controls.Add(lbn4);
            Controls.Add(lbn3);
            Controls.Add(lbn2);
            Controls.Add(lbn1);
            Name = "StudentInformation";
            Text = "StudentInformation";
            Load += StudentInformation_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lbn1;
        private Label lbn2;
        private Label lbn3;
        private Label lbn4;

        public Label lbn5 { get; private set; }
        private Label lbn6;
        private PictureBox pictureBox1;
        private Label lbn7;
        private Button btn1;
        private Button btn2;
        private Label label1;
    }
}