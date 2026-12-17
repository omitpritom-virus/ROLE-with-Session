namespace Assignment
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
            Username = new Label();
            Password = new Label();
            usernamebox = new TextBox();
            Passbox = new TextBox();
            Login = new Button();
            Register = new Button();
            SuspendLayout();
            // 
            // Username
            // 
            Username.BackColor = Color.Black;
            Username.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Username.ForeColor = Color.White;
            Username.Location = new Point(101, 129);
            Username.Name = "Username";
            Username.Size = new Size(125, 41);
            Username.TabIndex = 0;
            Username.Text = "Username";
            // 
            // Password
            // 
            Password.AutoEllipsis = true;
            Password.BackColor = Color.Black;
            Password.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Password.ForeColor = Color.White;
            Password.Location = new Point(101, 196);
            Password.Name = "Password";
            Password.Size = new Size(115, 38);
            Password.TabIndex = 1;
            Password.Text = "Password";
            // 
            // usernamebox
            // 
            usernamebox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            usernamebox.Location = new Point(332, 132);
            usernamebox.Multiline = true;
            usernamebox.Name = "usernamebox";
            usernamebox.Size = new Size(283, 34);
            usernamebox.TabIndex = 2;
            usernamebox.TextChanged += usernamebox_TextChanged;
            // 
            // Passbox
            // 
            Passbox.BackColor = SystemColors.Control;
            Passbox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Passbox.Location = new Point(332, 200);
            Passbox.UseSystemPasswordChar = true;
            Passbox.Name = "Passbox";
            Passbox.Size = new Size(283, 34);
            Passbox.TabIndex = 3;
            // 
            // Login
            // 
            Login.BackColor = SystemColors.ActiveBorder;
            Login.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Login.ForeColor = Color.Black;
            Login.Location = new Point(185, 320);
            Login.Name = "Login";
            Login.Size = new Size(94, 61);
            Login.TabIndex = 5;
            Login.Text = "Login";
            Login.UseVisualStyleBackColor = false;
            Login.Click += Login_Click;
            // 
            // Register
            // 
            Register.BackColor = SystemColors.ActiveBorder;
            Register.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Register.ForeColor = Color.Black;
            Register.Location = new Point(427, 320);
            Register.Name = "Register";
            Register.Size = new Size(147, 61);
            Register.TabIndex = 6;
            Register.Text = "Register";
            Register.UseVisualStyleBackColor = false;
            Register.Click += Register_Click;
            // 
            // Form1
            // 
            AcceptButton = Login;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(Register);
            Controls.Add(Login);
            Controls.Add(Passbox);
            Controls.Add(usernamebox);
            Controls.Add(Password);
            Controls.Add(Username);
            Name = "Form1";
            Text = "Login Page";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Username;
        private Label Password;
        private TextBox usernamebox;
        private TextBox Passbox;
        private Button Login;
        private Button Register;
    }
}
