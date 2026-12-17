namespace Assignment
{
    partial class CustomerForm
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
            label1 = new Label();
            Idbox = new TextBox();
            lblName = new Label();
            Namebox = new TextBox();
            Num = new Label();
            Numbox = new TextBox();
            Destination = new Label();
            Destibox = new TextBox();
            Create = new Button();
            Update = new Button();
            Delete = new Button();
            Clear = new Button();
            LogOut = new Button();
            SuspendLayout();
            //
            // label1
            //
            label1.BackColor = Color.Transparent;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(46, 51);
            label1.Name = "label1";
            label1.Size = new Size(79, 38);
            label1.TabIndex = 0;
            label1.Text = "Id";
            //
            // Idbox
            //
            Idbox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Idbox.ForeColor = Color.Black;
            Idbox.Location = new Point(247, 51);
            Idbox.Name = "Idbox";
            Idbox.ReadOnly = true;
            Idbox.Size = new Size(179, 34);
            Idbox.TabIndex = 1;
            Idbox.TabStop = false;
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.BackColor = Color.Transparent;
            lblName.BorderStyle = BorderStyle.Fixed3D;
            lblName.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblName.ForeColor = Color.Black;
            lblName.Location = new Point(46, 126);
            lblName.Name = "lblName";
            lblName.Size = new Size(79, 33);
            lblName.TabIndex = 2;
            lblName.Text = "Name";
            //
            // Namebox
            //
            Namebox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Namebox.ForeColor = Color.Black;
            Namebox.Location = new Point(247, 126);
            Namebox.Name = "Namebox";
            Namebox.Size = new Size(179, 34);
            Namebox.TabIndex = 3;
            //
            // Num
            //
            Num.AutoSize = true;
            Num.BackColor = Color.Transparent;
            Num.BorderStyle = BorderStyle.Fixed3D;
            Num.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Num.ForeColor = Color.Black;
            Num.Location = new Point(46, 199);
            Num.Name = "Num";
            Num.Size = new Size(178, 33);
            Num.TabIndex = 4;
            Num.Text = "Phone Number";
            //
            // Numbox
            //
            Numbox.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Numbox.ForeColor = Color.Black;
            Numbox.Location = new Point(247, 200);
            Numbox.Name = "Numbox";
            Numbox.Size = new Size(179, 31);
            Numbox.TabIndex = 5;
            //
            // Destination
            //
            Destination.AutoSize = true;
            Destination.BackColor = Color.Transparent;
            Destination.BorderStyle = BorderStyle.Fixed3D;
            Destination.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Destination.ForeColor = Color.Black;
            Destination.Location = new Point(46, 277);
            Destination.Name = "Destination";
            Destination.Size = new Size(141, 33);
            Destination.TabIndex = 6;
            Destination.Text = "Destination";
            //
            // Destibox
            //
            Destibox.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Destibox.ForeColor = Color.Black;
            Destibox.Location = new Point(247, 276);
            Destibox.Name = "Destibox";
            Destibox.Size = new Size(179, 31);
            Destibox.TabIndex = 7;
            //
            // Create
            //
            Create.BackColor = SystemColors.ActiveBorder;
            Create.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Create.ForeColor = Color.Black;
            Create.Location = new Point(46, 365);
            Create.Name = "Create";
            Create.Size = new Size(94, 52);
            Create.TabIndex = 8;
            Create.Text = "Create";
            Create.UseVisualStyleBackColor = false;
            Create.Click += Create_Click;
            //
            // Update
            //
            Update.BackColor = SystemColors.ActiveBorder;
            Update.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Update.ForeColor = Color.Black;
            Update.Location = new Point(163, 365);
            Update.Name = "Update";
            Update.Size = new Size(94, 52);
            Update.TabIndex = 9;
            Update.Text = "Update";
            Update.UseVisualStyleBackColor = false;
            Update.Click += Update_Click;
            //
            // Delete
            //
            Delete.BackColor = SystemColors.ActiveBorder;
            Delete.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Delete.ForeColor = Color.Black;
            Delete.Location = new Point(283, 365);
            Delete.Name = "Delete";
            Delete.Size = new Size(84, 52);
            Delete.TabIndex = 10;
            Delete.Text = "Delete";
            Delete.UseVisualStyleBackColor = false;
            Delete.Click += Delete_Click;
            //
            // Clear
            //
            Clear.BackColor = SystemColors.ActiveBorder;
            Clear.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            Clear.ForeColor = Color.Black;
            Clear.Location = new Point(392, 365);
            Clear.Name = "Clear";
            Clear.Size = new Size(93, 52);
            Clear.TabIndex = 11;
            Clear.Text = "Clear";
            Clear.UseVisualStyleBackColor = false;
            Clear.Click += Clear_Click;
            //
            // LogOut
            //
            LogOut.BackColor = SystemColors.ActiveBorder;
            LogOut.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            LogOut.ForeColor = Color.Black;
            LogOut.Location = new Point(46, 450);
            LogOut.Name = "LogOut";
            LogOut.Size = new Size(124, 52);
            LogOut.TabIndex = 12;
            LogOut.Text = "Log Out";
            LogOut.UseVisualStyleBackColor = false;
            LogOut.Click += LogOut_Click;
            //
            // CustomerForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.NavajoWhite;
            ClientSize = new Size(540, 540);
            Controls.Add(LogOut);
            Controls.Add(Clear);
            Controls.Add(Delete);
            Controls.Add(Update);
            Controls.Add(Create);
            Controls.Add(Destibox);
            Controls.Add(Destination);
            Controls.Add(Numbox);
            Controls.Add(Num);
            Controls.Add(Namebox);
            Controls.Add(lblName);
            Controls.Add(Idbox);
            Controls.Add(label1);
            ForeColor = Color.Black;
            Name = "CustomerForm";
            Text = "Home Page";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox Idbox;
        private Label lblName;
        private TextBox Namebox;
        private Label Num;
        private TextBox Numbox;
        private Label Destination;
        private TextBox Destibox;
        private Button Create;
        private Button Update;
        private Button Delete;
        private Button Clear;
        private Button LogOut;
    }
}
