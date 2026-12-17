namespace Assignment
{
    partial class AdminForm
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
            Welcome = new Label();
            SearCus = new Button();
            InfoView = new DataGridView();
            SearchCusBox = new TextBox();
            cmbRoleFilter = new ComboBox();
            CustomerList = new Button();
            ApproCus = new Button();
            SuspendCus = new Button();
            LogOut = new Button();
            ((System.ComponentModel.ISupportInitialize)InfoView).BeginInit();
            SuspendLayout();
            //
            // Welcome
            //
            Welcome.AutoSize = true;
            Welcome.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Welcome.Location = new Point(12, 9);
            Welcome.Name = "Welcome";
            Welcome.Size = new Size(191, 31);
            Welcome.TabIndex = 0;
            Welcome.Text = "Welcome Admin";
            //
            // SearCus
            //
            SearCus.BackColor = SystemColors.ActiveCaption;
            SearCus.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            SearCus.ForeColor = Color.Black;
            SearCus.Location = new Point(12, 336);
            SearCus.Name = "SearCus";
            SearCus.Size = new Size(163, 46);
            SearCus.TabIndex = 1;
            SearCus.Text = "Search User";
            SearCus.UseVisualStyleBackColor = false;
            SearCus.Click += SearCus_Click;
            //
            // InfoView
            //
            InfoView.AllowUserToAddRows = false;
            InfoView.AllowUserToDeleteRows = false;
            InfoView.AllowUserToOrderColumns = true;
            InfoView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            InfoView.BackgroundColor = SystemColors.Control;
            InfoView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            InfoView.Location = new Point(12, 43);
            InfoView.MultiSelect = false;
            InfoView.Name = "InfoView";
            InfoView.ReadOnly = true;
            InfoView.RowHeadersWidth = 51;
            InfoView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            InfoView.Size = new Size(876, 274);
            InfoView.TabIndex = 3;
            InfoView.DataBindingComplete += InfoView_DataBindingComplete;
            //
            // SearchCusBox
            //
            SearchCusBox.Location = new Point(190, 346);
            SearchCusBox.Name = "SearchCusBox";
            SearchCusBox.PlaceholderText = "name, username or email";
            SearchCusBox.Size = new Size(170, 31);
            SearchCusBox.TabIndex = 4;
            SearchCusBox.TextChanged += SearchCusBox_TextChanged;
            //
            // cmbRoleFilter
            //
            cmbRoleFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRoleFilter.FormattingEnabled = true;
            cmbRoleFilter.Items.AddRange(new object[] { "All roles", "Admin", "Owner", "Customer" });
            cmbRoleFilter.Location = new Point(375, 346);
            cmbRoleFilter.Name = "cmbRoleFilter";
            cmbRoleFilter.Size = new Size(135, 31);
            cmbRoleFilter.TabIndex = 5;
            cmbRoleFilter.SelectedIndexChanged += cmbRoleFilter_SelectedIndexChanged;
            //
            // CustomerList
            //
            CustomerList.BackColor = SystemColors.ActiveCaption;
            CustomerList.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            CustomerList.Location = new Point(525, 339);
            CustomerList.Name = "CustomerList";
            CustomerList.Size = new Size(215, 43);
            CustomerList.TabIndex = 6;
            CustomerList.Text = "Show All Users";
            CustomerList.UseVisualStyleBackColor = false;
            CustomerList.Click += CustomerList_Click;
            //
            // ApproCus
            //
            ApproCus.BackColor = SystemColors.ActiveCaption;
            ApproCus.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            ApproCus.Location = new Point(12, 433);
            ApproCus.Name = "ApproCus";
            ApproCus.Size = new Size(216, 44);
            ApproCus.TabIndex = 7;
            ApproCus.Text = "Approve User";
            ApproCus.UseVisualStyleBackColor = false;
            ApproCus.Click += ApproCus_Click;
            //
            // SuspendCus
            //
            SuspendCus.BackColor = SystemColors.ActiveCaption;
            SuspendCus.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            SuspendCus.Location = new Point(326, 433);
            SuspendCus.Name = "SuspendCus";
            SuspendCus.Size = new Size(193, 44);
            SuspendCus.TabIndex = 8;
            SuspendCus.Text = "Suspend User";
            SuspendCus.UseVisualStyleBackColor = false;
            SuspendCus.Click += SuspendCus_Click;
            //
            // LogOut
            //
            LogOut.BackColor = SystemColors.ActiveCaption;
            LogOut.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            LogOut.Location = new Point(625, 433);
            LogOut.Name = "LogOut";
            LogOut.Size = new Size(118, 44);
            LogOut.TabIndex = 9;
            LogOut.Text = "Log Out";
            LogOut.UseVisualStyleBackColor = false;
            LogOut.Click += LogOut_Click;
            //
            // AdminForm
            //
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(900, 517);
            Controls.Add(LogOut);
            Controls.Add(SuspendCus);
            Controls.Add(ApproCus);
            Controls.Add(CustomerList);
            Controls.Add(cmbRoleFilter);
            Controls.Add(SearchCusBox);
            Controls.Add(InfoView);
            Controls.Add(SearCus);
            Controls.Add(Welcome);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminForm";
            Text = "AdminForm";
            ((System.ComponentModel.ISupportInitialize)InfoView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Welcome;
        private Button SearCus;
        private DataGridView InfoView;
        private TextBox SearchCusBox;
        private ComboBox cmbRoleFilter;
        private Button CustomerList;
        private Button ApproCus;
        private Button SuspendCus;
        private Button LogOut;
    }
}
