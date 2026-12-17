namespace Assignment
{
    partial class OwnerForm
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
            WelOwn = new Label();
            LogOut = new Button();
            SuspendLayout();
            //
            // WelOwn
            //
            WelOwn.AutoSize = true;
            WelOwn.BackColor = SystemColors.ActiveCaption;
            WelOwn.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            WelOwn.Location = new Point(30, 33);
            WelOwn.Name = "WelOwn";
            WelOwn.Size = new Size(185, 31);
            WelOwn.TabIndex = 0;
            WelOwn.Text = "Welcome Owner";
            //
            // LogOut
            //
            LogOut.BackColor = SystemColors.ActiveBorder;
            LogOut.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            LogOut.ForeColor = Color.Black;
            LogOut.Location = new Point(30, 120);
            LogOut.Name = "LogOut";
            LogOut.Size = new Size(147, 61);
            LogOut.TabIndex = 1;
            LogOut.Text = "Log Out";
            LogOut.UseVisualStyleBackColor = false;
            LogOut.Click += LogOut_Click;
            //
            // OwnerForm
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(LogOut);
            Controls.Add(WelOwn);
            ForeColor = Color.Black;
            Name = "OwnerForm";
            Text = "Owner Form";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label WelOwn;
        private Button LogOut;
    }
}
