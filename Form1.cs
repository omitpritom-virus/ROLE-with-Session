using Microsoft.Data.SqlClient;
using Assignment.Data;
using Assignment.Models;
using Assignment.Utils;

namespace Assignment
{
    /// <summary>The Login page.</summary>
    public partial class Form1 : Form
    {
        private const int MaxAttempts = 3;

        private readonly UserRepository userRepository = new UserRepository();
        private int failedAttempts = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
        }

        private void usernamebox_TextChanged(object? sender, EventArgs e)
        {
        }

        private void Login_Click(object? sender, EventArgs e)
        {
            // 1) Validate the input BEFORE touching the database
            if (InputValidator.IsEmpty(usernamebox.Text) || InputValidator.IsEmpty(Passbox.Text))
            {
                MessageBox.Show("Please enter both Username and Password.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2) Ask the database (parameterized query inside UserRepository)
                User? user = userRepository.Login(usernamebox.Text.Trim(), Passbox.Text, out string error);

                if (user == null)
                {
                    if (error == UserRepository.WrongCredentialsMessage)
                    {
                        // Only wrong username/password counts as a failed attempt
                        failedAttempts++;
                        if (failedAttempts >= MaxAttempts)
                        {
                            Login.Enabled = false;
                            MessageBox.Show("Too many failed attempts. Please restart the application.",
                                "Login disabled", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show(error + "\n\nAttempt " + failedAttempts + " of " + MaxAttempts + ".",
                                "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        // Pending or Suspended account: tell the user clearly why
                        MessageBox.Show(error, "Login refused",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    Passbox.Clear();
                    Passbox.Focus();
                    return;
                }

                // 3) Success: remember the user and open HIS dashboard
                failedAttempts = 0;
                Session.CurrentUser = user;

                Form dashboard = user.CreateDashboard(); // polymorphism decides which form
                dashboard.FormClosed += Dashboard_FormClosed; // come back here after logout
                dashboard.Show();
                this.Hide();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Cannot reach the database.\n\n" + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Runs when the dashboard is closed (Log Out button or the X button)
        private void Dashboard_FormClosed(object? sender, FormClosedEventArgs e)
        {
            Session.Logout();
            usernamebox.Clear();
            Passbox.Clear();
            Show();
            usernamebox.Focus();
        }

        private void Register_Click(object? sender, EventArgs e)
        {
            using (Regipage registerForm = new Regipage())
            {
                if (registerForm.ShowDialog(this) == DialogResult.OK)
                {
                    // Fill in the new username so he only has to type his password
                    usernamebox.Text = registerForm.RegisteredUsername;
                    Passbox.Clear();
                    Passbox.Focus();
                }
            }
        }
    }
}
