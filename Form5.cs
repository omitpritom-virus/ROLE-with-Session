using Assignment.Models;

namespace Assignment
{
    /// <summary>The Owner dashboard (more owner features can be added here later).</summary>
    public partial class OwnerForm : Form
    {
        public OwnerForm(Owner owner)
        {
            InitializeComponent();
            WelOwn.Text = "Welcome Owner, " + owner.FullName;
        }

        // Closing the form fires FormClosed, which the Login page uses to
        // clear the session and show itself again
        private void LogOut_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
