namespace Project1
{
    partial class signupForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(signupForm));
            close = new Button();
            signup_btn = new Button();
            signup_showPassword = new CheckBox();
            signup_password = new TextBox();
            signup_username = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            pictureBox1 = new PictureBox();
            signup_confirmPassword = new TextBox();
            label5 = new Label();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // close
            // 
            close.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            close.BackColor = Color.Firebrick;
            close.FlatAppearance.BorderSize = 0;
            close.FlatStyle = FlatStyle.Flat;
            close.ForeColor = Color.White;
            close.ImageAlign = ContentAlignment.TopRight;
            close.Location = new Point(278, 3);
            close.Name = "close";
            close.Size = new Size(59, 42);
            close.TabIndex = 0;
            close.Text = "X";
            close.UseVisualStyleBackColor = false;
            close.Click += close_Click;
            // 
            // signup_btn
            // 
            signup_btn.BackColor = Color.FromArgb(78, 65, 46);
            signup_btn.FlatAppearance.BorderSize = 0;
            signup_btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(109, 76, 65);
            signup_btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(109, 76, 65);
            signup_btn.FlatStyle = FlatStyle.Flat;
            signup_btn.ForeColor = Color.White;
            signup_btn.Location = new Point(5, 438);
            signup_btn.Name = "signup_btn";
            signup_btn.Size = new Size(319, 49);
            signup_btn.TabIndex = 19;
            signup_btn.Text = "REGISTER";
            signup_btn.UseVisualStyleBackColor = false;
            signup_btn.Click += signup_btn_Click;
            // 
            // signup_showPassword
            // 
            signup_showPassword.AutoSize = true;
            signup_showPassword.Location = new Point(6, 393);
            signup_showPassword.Name = "signup_showPassword";
            signup_showPassword.Size = new Size(132, 24);
            signup_showPassword.TabIndex = 18;
            signup_showPassword.Text = "Show Password";
            signup_showPassword.UseVisualStyleBackColor = true;
            signup_showPassword.CheckedChanged += signup_showPassword_CheckedChanged;
            // 
            // signup_password
            // 
            signup_password.Location = new Point(6, 282);
            signup_password.Name = "signup_password";
            signup_password.Size = new Size(318, 27);
            signup_password.TabIndex = 17;
            // 
            // signup_username
            // 
            signup_username.Location = new Point(6, 213);
            signup_username.Name = "signup_username";
            signup_username.Size = new Size(318, 27);
            signup_username.TabIndex = 16;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(45, 504);
            label4.Name = "label4";
            label4.Size = new Size(263, 20);
            label4.TabIndex = 15;
            label4.Text = "Already Have an account? Sign in here";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(5, 190);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 14;
            label3.Text = "Username";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 259);
            label2.Name = "label2";
            label2.Size = new Size(70, 20);
            label2.TabIndex = 13;
            label2.Text = "Password";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(93, 157);
            label1.Name = "label1";
            label1.Size = new Size(147, 25);
            label1.TabIndex = 12;
            label1.Text = "Hello new user !";
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tableLayoutPanel1.BackColor = Color.White;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Controls.Add(close, 0, 0);
            tableLayoutPanel1.Location = new Point(1, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(340, 48);
            tableLayoutPanel1.TabIndex = 11;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(120, 54);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(95, 100);
            pictureBox1.TabIndex = 10;
            pictureBox1.TabStop = false;
            // 
            // signup_confirmPassword
            // 
            signup_confirmPassword.Location = new Point(6, 345);
            signup_confirmPassword.Name = "signup_confirmPassword";
            signup_confirmPassword.Size = new Size(318, 27);
            signup_confirmPassword.TabIndex = 21;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(8, 322);
            label5.Name = "label5";
            label5.Size = new Size(127, 20);
            label5.TabIndex = 20;
            label5.Text = "Confirm Password";
            // 
            // signupForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(343, 621);
            Controls.Add(signup_confirmPassword);
            Controls.Add(label5);
            Controls.Add(signup_btn);
            Controls.Add(signup_showPassword);
            Controls.Add(signup_password);
            Controls.Add(signup_username);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "signupForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "signupForm";
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        protected internal Button close;
        private Button signup_btn;
        private CheckBox signup_showPassword;
        private TextBox signup_password;
        private TextBox signup_username;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
        private PictureBox pictureBox1;
        private TextBox signup_confirmPassword;
        private Label label5;
    }
}