using Microsoft.Data.SqlClient;
using Assignment.Data;
using Assignment.Utils;

namespace Assignment
{
    /// <summary>The Registration page (opened as a dialog from the Login page).</summary>
    public partial class Regipage : Form
    {
        private readonly UserRepository userRepository = new UserRepository();

        // The Login page reads this to fill in the username after a successful registration
        public string RegisteredUsername { get; private set; } = "";

        public Regipage()
        {
            InitializeComponent();
            cmbRole.SelectedIndex = 0; // Customer
        }

        // Checks every field and puts a red icon (ErrorProvider) next to each wrong one
        private bool ValidateInputs()
        {
            errorProvider.Clear();
            bool ok = true;

            if (InputValidator.IsEmpty(RegiFullNameBox.Text))
            {
                errorProvider.SetError(RegiFullNameBox, "Full name is required.");
                ok = false;
            }

            if (!InputValidator.IsValidUsername(RegiUserBox.Text.Trim()))
            {
                errorProvider.SetError(RegiUserBox, "Username must be 4-20 letters, digits or _ .");
                ok = false;
            }

            if (!InputValidator.IsValidEmail(RegiEmailBox.Text.Trim()))
            {
                errorProvider.SetError(RegiEmailBox, "Enter a valid email, e.g. name@mail.com");
                ok = false;
            }

            if (RegiPassBox.Text.Length < 6)
            {
                errorProvider.SetError(RegiPassBox, "Password must be at least 6 characters.");
                ok = false;
            }

            if (ConfPassBox.Text != RegiPassBox.Text)
            {
                errorProvider.SetError(ConfPassBox, "Password and Confirm Password do not match.");
                ok = false;
            }

            if (cmbRole.SelectedIndex < 0)
            {
                errorProvider.SetError(cmbRole, "Choose Customer or Owner.");
                ok = false;
            }

            return ok;
        }

        private void RegiRegister_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            string username = RegiUserBox.Text.Trim();
            string email = RegiEmailBox.Text.Trim();
            string role = cmbRole.Text;

            try
            {
                // Duplicate checks BEFORE inserting
                if (userRepository.UsernameExists(username))
                {
                    errorProvider.SetError(RegiUserBox, "This username is already taken.");
                    return;
                }
                if (userRepository.EmailExists(email))
                {
                    errorProvider.SetError(RegiEmailBox, "This email is already registered.");
                    return;
                }

                userRepository.Register(RegiFullNameBox.Text.Trim(), username,
                    RegiPassBox.Text, email, role);

                string message = role == "Owner"
                    ? "Account created. The Admin must approve your account before you can log in."
                    : "Account created. You can log in now.";
                MessageBox.Show(message, "Registration successful",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                RegisteredUsername = username;
                DialogResult = DialogResult.OK; // closes this dialog
            }
            catch (SqlException ex)
            {
                // 2627 / 2601 = UNIQUE constraint hit (someone registered the same name a moment ago)
                if (ex.Number == 2627 || ex.Number == 2601)
                    MessageBox.Show("This username or email is already registered.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show("Database error: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
