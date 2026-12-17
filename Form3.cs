using Microsoft.Data.SqlClient;
using Assignment.Data;
using Assignment.Models;

namespace Assignment
{
    /// <summary>
    /// The Admin dashboard: sees ALL users and all customer information,
    /// can search, filter by role, approve and suspend.
    /// </summary>
    public partial class AdminForm : Form
    {
        private readonly UserRepository userRepository = new UserRepository();

        public AdminForm(Admin admin)
        {
            InitializeComponent();
            Welcome.Text = "Welcome Admin, " + admin.FullName;

            // Setting SelectedIndex here also loads the grid (SelectedIndexChanged -> LoadUsers)
            cmbRoleFilter.SelectedIndex = 0;
        }

        // Fills the grid using the search box and the role filter
        private void LoadUsers()
        {
            string role = cmbRoleFilter.SelectedIndex <= 0 ? "All" : cmbRoleFilter.Text;
            try
            {
                InfoView.DataSource = userRepository.GetUsers(SearchCusBox.Text.Trim(), role);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message,
                    "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Pending users in yellow, suspended users in pink
        private void InfoView_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in InfoView.Rows)
            {
                string status = row.Cells["Status"].Value?.ToString() ?? "";
                if (status == "Pending")
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                else if (status == "Suspended")
                    row.DefaultCellStyle.BackColor = Color.MistyRose;
            }
        }

        // Search happens while typing, and also when the button is pressed
        private void SearchCusBox_TextChanged(object? sender, EventArgs e)
        {
            LoadUsers();
        }

        private void SearCus_Click(object? sender, EventArgs e)
        {
            LoadUsers();
        }

        private void cmbRoleFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadUsers();
        }

        // "Show All Users": clear the search box and the filter
        private void CustomerList_Click(object? sender, EventArgs e)
        {
            SearchCusBox.TextChanged -= SearchCusBox_TextChanged;
            cmbRoleFilter.SelectedIndexChanged -= cmbRoleFilter_SelectedIndexChanged;

            SearchCusBox.Clear();
            cmbRoleFilter.SelectedIndex = 0;

            SearchCusBox.TextChanged += SearchCusBox_TextChanged;
            cmbRoleFilter.SelectedIndexChanged += cmbRoleFilter_SelectedIndexChanged;

            LoadUsers();
        }

        private void ApproCus_Click(object? sender, EventArgs e)
        {
            ChangeStatus("Active");
        }

        private void SuspendCus_Click(object? sender, EventArgs e)
        {
            ChangeStatus("Suspended");
        }

        // Changes the status of the selected row after asking for confirmation
        private void ChangeStatus(string newStatus)
        {
            DataGridViewRow? row = InfoView.CurrentRow;
            if (row == null)
            {
                MessageBox.Show("Select a user first.", "No selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(row.Cells["Id"].Value);
            string name = row.Cells["Name"].Value?.ToString() ?? "";
            string role = row.Cells["Role"].Value?.ToString() ?? "";
            string status = row.Cells["Status"].Value?.ToString() ?? "";

            if (role == "Admin")
            {
                MessageBox.Show("The Admin account cannot be changed.", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (status == newStatus)
            {
                MessageBox.Show(name + " is already " + newStatus + ".", "No change",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string verb = newStatus == "Active" ? "Approve" : "Suspend";
            DialogResult answer = MessageBox.Show(
                verb + " " + name + " (" + role + ")?\n\nTheir status will become '" + newStatus + "'.",
                "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
                return;

            try
            {
                if (userRepository.ChangeStatus(id, newStatus))
                {
                    LoadUsers();
                    SelectUser(id);
                }
                else
                {
                    MessageBox.Show("The Admin account cannot be changed.", "Not allowed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Database error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // After reloading, keep the same user selected
        private void SelectUser(int id)
        {
            foreach (DataGridViewRow row in InfoView.Rows)
            {
                if (Convert.ToInt32(row.Cells["Id"].Value) == id)
                {
                    InfoView.CurrentCell = row.Cells[0];
                    row.Selected = true;
                    return;
                }
            }
        }

        // Closing the form fires FormClosed, which the Login page uses to
        // clear the session and show itself again
        private void LogOut_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
