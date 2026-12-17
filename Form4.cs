using Microsoft.Data.SqlClient;
using Assignment.Data;
using Assignment.Models;
using Assignment.Utils;

namespace Assignment
{
    /// <summary>
    /// The Customer page (Home Page). A customer sees and changes ONLY his own information:
    /// every query uses the UserId of the logged-in customer, and there is no list of other customers.
    /// </summary>
    public partial class CustomerForm : Form
    {
        private readonly CustomerRepository customerRepository = new CustomerRepository();
        private readonly Customer customer;

        // true when this customer has already saved his phone number and destination
        private bool hasRecord = false;

        public CustomerForm(Customer customer)
        {
            InitializeComponent();
            this.customer = customer;

            Idbox.Text = customer.UserId.ToString(); // read-only: it is HIS id
            Namebox.Text = customer.FullName;
            LoadMyInfo();
        }

        // Loads my own saved phone number and destination (if any)
        private void LoadMyInfo()
        {
            try
            {
                CustomerInfo? info = customerRepository.GetByUserId(customer.UserId);
                hasRecord = info != null;
                Numbox.Text = info?.PhoneNumber ?? "";
                Destibox.Text = info?.Destination ?? "";
                UpdateButtons();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error loading your information: " + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Create only when nothing is saved yet. Update and Delete only when something is saved.
        private void UpdateButtons()
        {
            Create.Enabled = !hasRecord;
            Update.Enabled = hasRecord;
            Delete.Enabled = hasRecord;
        }

        // Shows a message and returns false when something is wrong
        private bool ValidateInput()
        {
            if (InputValidator.IsEmpty(Namebox.Text) ||
                InputValidator.IsEmpty(Numbox.Text) ||
                InputValidator.IsEmpty(Destibox.Text))
            {
                MessageBox.Show("Please fill in Name, Phone Number and Destination.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!InputValidator.IsValidPhone(Numbox.Text.Trim()))
            {
                MessageBox.Show("Phone number must be 7 to 15 digits (an optional + at the start).",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ShowSqlError(SqlException ex)
        {
            // 2627 / 2601 = UNIQUE constraint: this phone number belongs to someone else
            if (ex.Number == 2627 || ex.Number == 2601)
                MessageBox.Show("This phone number is already used by another customer.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
                MessageBox.Show("Database Error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Save my information for the first time
        private void Create_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                string name = Namebox.Text.Trim();
                customerRepository.Create(customer.UserId, name,
                    Numbox.Text.Trim(), Destibox.Text.Trim());
                customer.ChangeName(name);

                MessageBox.Show("Your information has been saved.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMyInfo();
            }
            catch (SqlException ex)
            {
                ShowSqlError(ex);
            }
        }

        // Change my saved information
        private void Update_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                string name = Namebox.Text.Trim();
                customerRepository.Update(customer.UserId, name,
                    Numbox.Text.Trim(), Destibox.Text.Trim());
                customer.ChangeName(name);

                MessageBox.Show("Your information has been updated.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMyInfo();
            }
            catch (SqlException ex)
            {
                ShowSqlError(ex);
            }
        }

        // Delete my saved phone number and destination (my login account stays)
        private void Delete_Click(object? sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show(
                "Delete your saved phone number and destination?",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                customerRepository.Delete(customer.UserId);
                MessageBox.Show("Your information has been deleted.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMyInfo();
            }
            catch (SqlException ex)
            {
                ShowSqlError(ex);
            }
        }

        // Clear only empties the text boxes (nothing changes in the database)
        private void Clear_Click(object? sender, EventArgs e)
        {
            Namebox.Text = customer.FullName;
            Numbox.Clear();
            Destibox.Clear();
            Numbox.Focus();
        }

        // Closing the form fires FormClosed, which the Login page uses to
        // clear the session and show itself again
        private void LogOut_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
