namespace Assignment
{
    partial class Regipage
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
            components = new System.ComponentModel.Container();
            RegiFullNameLabel = new Label();
            RegiFullNameBox = new TextBox();
            Regiusername = new Label();
            RegiUserBox = new TextBox();
            RegiEmailLabel = new Label();
            RegiEmailBox = new TextBox();
            RegiPass = new Label();
            RegiPassBox = new TextBox();
            ConfPass = new Label();
            ConfPassBox = new TextBox();
            RegiRoleLabel = new Label();
            cmbRole = new ComboBox();
            RegiRegister = new Button();
            errorProvider = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            //
            // RegiFullNameLabel
            //
            RegiFullNameLabel.BackColor = SystemColors.Info;
            RegiFullNameLabel.BorderStyle = BorderStyle.FixedSingle;
            RegiFullNameLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            RegiFullNameLabel.ForeColor = Color.Black;
            RegiFullNameLabel.Location = new Point(95, 40);
            RegiFullNameLabel.Name = "RegiFullNameLabel";
            RegiFullNameLabel.Size = new Size(138, 38);
            RegiFullNameLabel.TabIndex = 0;
            RegiFullNameLabel.Text = "Full Name";
            //
            // RegiFullNameBox
            //
            RegiFullNameBox.BackColor = SystemColors.Control;
            RegiFullNameBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RegiFullNameBox.Location = new Point(388, 40);
            RegiFullNameBox.Name = "RegiFullNameBox";
            RegiFullNameBox.Size = new Size(242, 34);
            RegiFullNameBox.TabIndex = 1;
            //
            // Regiusername
            //
            Regiusername.BackColor = SystemColors.Info;
            Regiusername.BorderStyle = BorderStyle.FixedSingle;
            Regiusername.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Regiusername.ForeColor = Color.Black;
            Regiusername.Location = new Point(95, 108);
            Regiusername.Name = "Regiusername";
            Regiusername.Size = new Size(138, 38);
            Regiusername.TabIndex = 2;
            Regiusername.Text = "User Name";
            //
            // RegiUserBox
            //
            RegiUserBox.BackColor = SystemColors.Control;
            RegiUserBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RegiUserBox.Location = new Point(388, 108);
            RegiUserBox.Name = "RegiUserBox";
            RegiUserBox.Size = new Size(242, 34);
            RegiUserBox.TabIndex = 3;
            //
            // RegiEmailLabel
            //
            RegiEmailLabel.BackColor = SystemColors.Info;
            RegiEmailLabel.BorderStyle = BorderStyle.FixedSingle;
            RegiEmailLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            RegiEmailLabel.ForeColor = Color.Black;
            RegiEmailLabel.Location = new Point(95, 176);
            RegiEmailLabel.Name = "RegiEmailLabel";
            RegiEmailLabel.Size = new Size(138, 38);
            RegiEmailLabel.TabIndex = 4;
            RegiEmailLabel.Text = "Email";
            //
            // RegiEmailBox
            //
            RegiEmailBox.BackColor = SystemColors.Control;
            RegiEmailBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RegiEmailBox.Location = new Point(388, 176);
            RegiEmailBox.Name = "RegiEmailBox";
            RegiEmailBox.Size = new Size(242, 34);
            RegiEmailBox.TabIndex = 5;
            //
            // RegiPass
            //
            RegiPass.BackColor = SystemColors.Info;
            RegiPass.BorderStyle = BorderStyle.FixedSingle;
            RegiPass.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            RegiPass.ForeColor = Color.Black;
            RegiPass.Location = new Point(95, 244);
            RegiPass.Name = "RegiPass";
            RegiPass.Size = new Size(120, 38);
            RegiPass.TabIndex = 6;
            RegiPass.Text = "Password";
            //
            // RegiPassBox
            //
            RegiPassBox.BackColor = SystemColors.Control;
            RegiPassBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            RegiPassBox.Location = new Point(388, 244);
            RegiPassBox.Name = "RegiPassBox";
            RegiPassBox.Size = new Size(242, 34);
            RegiPassBox.TabIndex = 7;
            RegiPassBox.UseSystemPasswordChar = true;
            //
            // ConfPass
            //
            ConfPass.BackColor = SystemColors.Info;
            ConfPass.BorderStyle = BorderStyle.FixedSingle;
            ConfPass.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ConfPass.ForeColor = Color.Black;
            ConfPass.Location = new Point(95, 312);
            ConfPass.Name = "ConfPass";
            ConfPass.Size = new Size(210, 38);
            ConfPass.TabIndex = 8;
            ConfPass.Text = "Confirm Password";
            //
            // ConfPassBox
            //
            ConfPassBox.BackColor = SystemColors.Control;
            ConfPassBox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ConfPassBox.Location = new Point(388, 312);
            ConfPassBox.Name = "ConfPassBox";
            ConfPassBox.Size = new Size(242, 34);
            ConfPassBox.TabIndex = 9;
            ConfPassBox.UseSystemPasswordChar = true;
            //
            // RegiRoleLabel
            //
            RegiRoleLabel.BackColor = SystemColors.Info;
            RegiRoleLabel.BorderStyle = BorderStyle.FixedSingle;
            RegiRoleLabel.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            RegiRoleLabel.ForeColor = Color.Black;
            RegiRoleLabel.Location = new Point(95, 380);
            RegiRoleLabel.Name = "RegiRoleLabel";
            RegiRoleLabel.Size = new Size(138, 38);
            RegiRoleLabel.TabIndex = 10;
            RegiRoleLabel.Text = "Register as";
            //
            // cmbRole
            //
            cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRole.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Customer", "Owner" });
            cmbRole.Location = new Point(388, 380);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(242, 36);
            cmbRole.TabIndex = 11;
            //
            // RegiRegister
            //
            RegiRegister.BackColor = SystemColors.ActiveBorder;
            RegiRegister.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            RegiRegister.ForeColor = Color.Black;
            RegiRegister.Location = new Point(282, 456);
            RegiRegister.Name = "RegiRegister";
            RegiRegister.Size = new Size(172, 57);
            RegiRegister.TabIndex = 12;
            RegiRegister.Text = "Register";
            RegiRegister.UseVisualStyleBackColor = false;
            RegiRegister.Click += RegiRegister_Click;
            //
            // errorProvider
            //
            errorProvider.ContainerControl = this;
            //
            // Regipage
            //
            AcceptButton = RegiRegister;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 540);
            Controls.Add(RegiRegister);
            Controls.Add(cmbRole);
            Controls.Add(RegiRoleLabel);
            Controls.Add(ConfPassBox);
            Controls.Add(ConfPass);
            Controls.Add(RegiPassBox);
            Controls.Add(RegiPass);
            Controls.Add(RegiEmailBox);
            Controls.Add(RegiEmailLabel);
            Controls.Add(RegiUserBox);
            Controls.Add(Regiusername);
            Controls.Add(RegiFullNameBox);
            Controls.Add(RegiFullNameLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Regipage";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Registration Page";
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label RegiFullNameLabel;
        private TextBox RegiFullNameBox;
        private Label Regiusername;
        private TextBox RegiUserBox;
        private Label RegiEmailLabel;
        private TextBox RegiEmailBox;
        private Label RegiPass;
        private TextBox RegiPassBox;
        private Label ConfPass;
        private TextBox ConfPassBox;
        private Label RegiRoleLabel;
        private ComboBox cmbRole;
        private Button RegiRegister;
        private ErrorProvider errorProvider;
    }
}
