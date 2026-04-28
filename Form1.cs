namespace CitizenProfile
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); // <<-- MUST be first

            // Ensure combo box items exist and default selection
            cmbCitizenship.Items.Clear();
            cmbCitizenship.Items.AddRange(new string[] { "Citizen", "Permanent Resident", "Visitor" });
            if (cmbCitizenship.Items.Count > 0) cmbCitizenship.SelectedIndex = 0;

            // Configure results textbox
            txtResults.ReadOnly = true;
            txtResults.Multiline = true;
            txtResults.ScrollBars = ScrollBars.Vertical;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbCitizenship_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string id = txtID.Text.Trim();
            string citizenship = cmbCitizenship.Text;

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a name.", "Missing Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Please enter an ID number.", "Missing ID", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var profile = new CitizenProfileModel(name, id, citizenship);
            string validation = profile.ValidateID();

            lblStatus.Text = validation;
            txtResults.Text = validation;
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string id = txtID.Text.Trim();
            string citizenship = cmbCitizenship.Text;

            if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Please enter name and ID before generating a profile.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var profile = new CitizenProfileModel(name, id, citizenship);
            string validation = profile.ValidateID();

            string summary =
                "DIGITAL CITIZEN SUMMARY" + Environment.NewLine +
                $"Name: {profile.FullName}" + Environment.NewLine +
                $"ID Number: {profile.IDNumber}" + Environment.NewLine +
                $"Age: {(profile.Age >= 0 ? profile.Age.ToString() : "Unknown")}" + Environment.NewLine +
                $"Citizenship: {profile.CitizenshipStatus}" + Environment.NewLine +
                $"Validation: {validation}" + Environment.NewLine +
                "Processed at: Home Affairs Data Desk" + Environment.NewLine +
                $"Timestamp: {DateTime.Now:yyyy/MM/dd/HH:mm:ss}";

            txtResults.Text = summary;
            lblStatus.Text = "Profile generated.";
        }

        private void txtResults_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
