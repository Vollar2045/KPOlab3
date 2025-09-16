namespace KPOlab3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtName = new TextBox();
            txtGroup = new TextBox();
            txtGrade1 = new TextBox();
            txtGrade2 = new TextBox();
            txtGrade3 = new TextBox();
            txtGrade4 = new TextBox();
            txtGrade5 = new TextBox();
            btnAddStudent = new Button();
            btnSortByAverage = new Button();
            btnShowGoodStudents = new Button();
            lblName = new Label();
            lblGroup = new Label();
            lblGrades = new Label();
            lblGrade1 = new Label();
            lblGrade2 = new Label();
            lblGrade3 = new Label();
            lblGrade4 = new Label();
            lblGrade5 = new Label();
            lblResult = new Label();
            lstStudents = new ListBox();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top;
            txtName.Location = new Point(299, 74);
            txtName.Name = "txtName";
            txtName.Size = new Size(224, 23);
            txtName.TabIndex = 0;
            // 
            // txtGroup
            // 
            txtGroup.Anchor = AnchorStyles.Top;
            txtGroup.Location = new Point(299, 117);
            txtGroup.Name = "txtGroup";
            txtGroup.Size = new Size(224, 23);
            txtGroup.TabIndex = 1;
            // 
            // txtGrade1
            // 
            txtGrade1.Anchor = AnchorStyles.Top;
            txtGrade1.Location = new Point(299, 164);
            txtGrade1.Name = "txtGrade1";
            txtGrade1.Size = new Size(40, 23);
            txtGrade1.TabIndex = 2;
            // 
            // txtGrade2
            // 
            txtGrade2.Anchor = AnchorStyles.Top;
            txtGrade2.Location = new Point(345, 164);
            txtGrade2.Name = "txtGrade2";
            txtGrade2.Size = new Size(40, 23);
            txtGrade2.TabIndex = 3;
            // 
            // txtGrade3
            // 
            txtGrade3.Anchor = AnchorStyles.Top;
            txtGrade3.Location = new Point(391, 164);
            txtGrade3.Name = "txtGrade3";
            txtGrade3.Size = new Size(40, 23);
            txtGrade3.TabIndex = 4;
            // 
            // txtGrade4
            // 
            txtGrade4.Anchor = AnchorStyles.Top;
            txtGrade4.Location = new Point(437, 164);
            txtGrade4.Name = "txtGrade4";
            txtGrade4.Size = new Size(40, 23);
            txtGrade4.TabIndex = 5;
            // 
            // txtGrade5
            // 
            txtGrade5.Anchor = AnchorStyles.Top;
            txtGrade5.Location = new Point(483, 164);
            txtGrade5.Name = "txtGrade5";
            txtGrade5.Size = new Size(40, 23);
            txtGrade5.TabIndex = 6;
            // 
            // btnAddStudent
            // 
            btnAddStudent.Anchor = AnchorStyles.Top;
            btnAddStudent.Location = new Point(197, 240);
            btnAddStudent.Name = "btnAddStudent";
            btnAddStudent.Size = new Size(142, 45);
            btnAddStudent.TabIndex = 7;
            btnAddStudent.Text = "Добавить студента";
            btnAddStudent.UseVisualStyleBackColor = true;
            btnAddStudent.Click += btnAddStudent_Click;
            // 
            // btnSortByAverage
            // 
            btnSortByAverage.Anchor = AnchorStyles.Top;
            btnSortByAverage.Location = new Point(345, 240);
            btnSortByAverage.Name = "btnSortByAverage";
            btnSortByAverage.Size = new Size(142, 44);
            btnSortByAverage.TabIndex = 8;
            btnSortByAverage.Text = "Сортировать по среднему баллу";
            btnSortByAverage.UseVisualStyleBackColor = true;
            btnSortByAverage.Click += btnSortByAverage_Click;
            // 
            // btnShowGoodStudents
            // 
            btnShowGoodStudents.Anchor = AnchorStyles.Top;
            btnShowGoodStudents.Location = new Point(493, 240);
            btnShowGoodStudents.Name = "btnShowGoodStudents";
            btnShowGoodStudents.Size = new Size(142, 44);
            btnShowGoodStudents.TabIndex = 9;
            btnShowGoodStudents.Text = "Показать хорошистов";
            btnShowGoodStudents.UseVisualStyleBackColor = true;
            btnShowGoodStudents.Click += btnShowGoodStudents_Click;
            // 
            // lblName
            // 
            lblName.Anchor = AnchorStyles.Top;
            lblName.AutoSize = true;
            lblName.Location = new Point(247, 77);
            lblName.Name = "lblName";
            lblName.Size = new Size(43, 15);
            lblName.TabIndex = 10;
            lblName.Text = "Ф.И.О.";
            // 
            // lblGroup
            // 
            lblGroup.Anchor = AnchorStyles.Top;
            lblGroup.AutoSize = true;
            lblGroup.Location = new Point(243, 120);
            lblGroup.Name = "lblGroup";
            lblGroup.Size = new Size(46, 15);
            lblGroup.TabIndex = 11;
            lblGroup.Text = "Группа";
            // 
            // lblGrades
            // 
            lblGrades.Anchor = AnchorStyles.Top;
            lblGrades.AutoSize = true;
            lblGrades.Location = new Point(244, 167);
            lblGrades.Name = "lblGrades";
            lblGrades.Size = new Size(49, 15);
            lblGrades.TabIndex = 12;
            lblGrades.Text = "Оценки";
            // 
            // lblGrade1
            // 
            lblGrade1.Anchor = AnchorStyles.Top;
            lblGrade1.AutoSize = true;
            lblGrade1.Location = new Point(312, 190);
            lblGrade1.Name = "lblGrade1";
            lblGrade1.Size = new Size(13, 15);
            lblGrade1.TabIndex = 13;
            lblGrade1.Text = "1";
            // 
            // lblGrade2
            // 
            lblGrade2.Anchor = AnchorStyles.Top;
            lblGrade2.AutoSize = true;
            lblGrade2.Location = new Point(358, 190);
            lblGrade2.Name = "lblGrade2";
            lblGrade2.Size = new Size(13, 15);
            lblGrade2.TabIndex = 14;
            lblGrade2.Text = "2";
            // 
            // lblGrade3
            // 
            lblGrade3.Anchor = AnchorStyles.Top;
            lblGrade3.AutoSize = true;
            lblGrade3.Location = new Point(403, 190);
            lblGrade3.Name = "lblGrade3";
            lblGrade3.Size = new Size(13, 15);
            lblGrade3.TabIndex = 15;
            lblGrade3.Text = "3";
            // 
            // lblGrade4
            // 
            lblGrade4.Anchor = AnchorStyles.Top;
            lblGrade4.AutoSize = true;
            lblGrade4.Location = new Point(450, 190);
            lblGrade4.Name = "lblGrade4";
            lblGrade4.Size = new Size(13, 15);
            lblGrade4.TabIndex = 16;
            lblGrade4.Text = "4";
            // 
            // lblGrade5
            // 
            lblGrade5.Anchor = AnchorStyles.Top;
            lblGrade5.AutoSize = true;
            lblGrade5.Location = new Point(496, 190);
            lblGrade5.Name = "lblGrade5";
            lblGrade5.Size = new Size(13, 15);
            lblGrade5.TabIndex = 17;
            lblGrade5.Text = "5";
            // 
            // lblResult
            // 
            lblResult.Anchor = AnchorStyles.Top;
            lblResult.AutoSize = true;
            lblResult.Location = new Point(197, 549);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(154, 15);
            lblResult.TabIndex = 18;
            lblResult.Text = "Добавлено студентов: 0/10";
            // 
            // lstStudents
            // 
            lstStudents.Anchor = AnchorStyles.Top;
            lstStudents.FormattingEnabled = true;
            lstStudents.ItemHeight = 15;
            lstStudents.Location = new Point(197, 302);
            lstStudents.Name = "lstStudents";
            lstStudents.Size = new Size(438, 229);
            lstStudents.TabIndex = 20;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 611);
            Controls.Add(lstStudents);
            Controls.Add(lblResult);
            Controls.Add(lblGrade5);
            Controls.Add(lblGrade4);
            Controls.Add(lblGrade3);
            Controls.Add(lblGrade2);
            Controls.Add(lblGrade1);
            Controls.Add(lblGrades);
            Controls.Add(lblGroup);
            Controls.Add(lblName);
            Controls.Add(btnShowGoodStudents);
            Controls.Add(btnSortByAverage);
            Controls.Add(btnAddStudent);
            Controls.Add(txtGrade5);
            Controls.Add(txtGrade4);
            Controls.Add(txtGrade3);
            Controls.Add(txtGrade2);
            Controls.Add(txtGrade1);
            Controls.Add(txtGroup);
            Controls.Add(txtName);
            MinimumSize = new Size(800, 650);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private TextBox txtGroup;
        private TextBox txtGrade1;
        private TextBox txtGrade2;
        private TextBox txtGrade3;
        private TextBox txtGrade4;
        private TextBox txtGrade5;
        private Button btnAddStudent;
        private Button btnSortByAverage;
        private Button btnShowGoodStudents;
        private Label lblName;
        private Label lblGroup;
        private Label lblGrades;
        private Label lblGrade1;
        private Label lblGrade2;
        private Label lblGrade3;
        private Label lblGrade4;
        private Label lblGrade5;
        private Label lblResult;
        private ListBox lstStudents;
    }
}
