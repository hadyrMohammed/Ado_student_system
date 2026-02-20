namespace ADO
{
    partial class student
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
            DGV = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            name = new TextBox();
            age = new TextBox();
            gpa = new TextBox();
            department = new ComboBox();
            button1 = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)DGV).BeginInit();
            SuspendLayout();
            // 
            // DGV
            // 
            DGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV.Location = new Point(3, 308);
            DGV.Name = "DGV";
            DGV.RowHeadersWidth = 62;
            DGV.Size = new Size(905, 225);
            DGV.TabIndex = 0;
            DGV.RowHeaderMouseDoubleClick += DGV_RowHeaderMouseDoubleClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(67, 67);
            label1.Name = "label1";
            label1.Size = new Size(56, 25);
            label1.TabIndex = 1;
            label1.Text = "name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(67, 156);
            label2.Name = "label2";
            label2.Size = new Size(41, 25);
            label2.TabIndex = 2;
            label2.Text = "age";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(67, 254);
            label3.Name = "label3";
            label3.Size = new Size(43, 25);
            label3.TabIndex = 3;
            label3.Text = "gpa";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(483, 67);
            label4.Name = "label4";
            label4.Size = new Size(105, 25);
            label4.TabIndex = 4;
            label4.Text = "department";
            // 
            // name
            // 
            name.Location = new Point(150, 67);
            name.Name = "name";
            name.Size = new Size(214, 31);
            name.TabIndex = 5;
            // 
            // age
            // 
            age.Location = new Point(150, 150);
            age.Name = "age";
            age.Size = new Size(214, 31);
            age.TabIndex = 6;
            // 
            // gpa
            // 
            gpa.Location = new Point(150, 248);
            gpa.Name = "gpa";
            gpa.Size = new Size(214, 31);
            gpa.TabIndex = 7;
            // 
            // department
            // 
            department.FormattingEnabled = true;
            department.Location = new Point(605, 67);
            department.Name = "department";
            department.Size = new Size(214, 33);
            department.TabIndex = 8;
            // 
            // button1
            // 
            button1.Location = new Point(707, 137);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 9;
            button1.Text = "add";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(707, 217);
            button2.Name = "button2";
            button2.Size = new Size(112, 34);
            button2.TabIndex = 10;
            button2.Text = "update";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // student
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 535);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(department);
            Controls.Add(gpa);
            Controls.Add(age);
            Controls.Add(name);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(DGV);
            Name = "student";
            Text = "student";
            Load += student_Load;
            ((System.ComponentModel.ISupportInitialize)DGV).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView DGV;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox name;
        private TextBox age;
        private TextBox gpa;
        private ComboBox department;
        private Button button1;
        private Button button2;
    }
}