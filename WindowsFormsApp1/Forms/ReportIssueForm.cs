using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormApp1
{
    // Form for reporting an issue to the municipality system
    public partial class ReportIssueForm : Form
    {
        // Path of any attached file (image/video)
        private string _attachedFilePath;

        // Reference to the main form, used to navigate back
        private Form1 _parentForm;

        // Constructor, takes reference to parent form
        public ReportIssueForm(Form1 parent)
        {
            InitializeComponent();

            // Set form appearance
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.FromArgb(250, 250, 255);
            this.Font = new Font("Segoe UI", 10, FontStyle.Regular);

            _parentForm = parent;
        }

        // Load event initializes the category dropdown and progress bar
        private void ReportIssueForm_Load(object sender, EventArgs e)
        {
            comboBoxCategory.Items.Clear();

            // Populate category dropdown from repository
            foreach (var cat in IssueRepository.ByCategory.CategoriesInOrder())
            {
                comboBoxCategory.Items.Add(System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(cat));
            }

            // Fallback if no categories exist
            if (comboBoxCategory.Items.Count == 0)
            {
                comboBoxCategory.Items.AddRange(new object[] { "Roads", "Water", "Electricity", "Sanitation", "Other" });
            }

            comboBoxCategory.SelectedIndex = 0;
            UpdateProgressBar();
        }

        // Button click to attach media file
        private void btnAttachMedia_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Filter = "Images and Video|*.jpg;*.jpeg;*.png;*.bmp;*.mp4;*.mov|All files|*.*";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    _attachedFilePath = dlg.FileName;
                    lblAttachment.Text = Path.GetFileName(_attachedFilePath);
                }
            }
        }

        // Button click to submit issue
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            var location = txtLocation.Text?.Trim();
            var category = (comboBoxCategory.SelectedItem ?? "").ToString().Trim();
            var description = richTextBoxDescription.Text?.Trim();

            // Validate required fields
            if (string.IsNullOrEmpty(location) || string.IsNullOrEmpty(category) || string.IsNullOrEmpty(description))
            {
                MessageBox.Show("Please complete Location, Category and Description before submitting.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Create new issue object
            var issue = new IssueReport()
            {
                Location = location,
                Category = category,
                Description = description,
                MediaPath = _attachedFilePath,
                SubmittedAt = DateTime.Now
            };

            // Add issue to repository
            IssueRepository.Add(issue);

            UpdateProgressBar();

            // Confirmation message
            MessageBox.Show("Your issue has been submitted. Thank you.", "Submitted", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Clear form fields for new entry
            txtLocation.Text = "";
            richTextBoxDescription.Text = "";
            _attachedFilePath = null;
            lblAttachment.Text = "No file attached";
        }

        // Button click to go back to welcome screen
        private void btnBack_Click(object sender, EventArgs e)
        {
            _parentForm.ShowWelcomeScreen();
        }

        // Update progress bar based on total submitted issues
        private void UpdateProgressBar()
        {
            int total = IssueRepository.AllIssues.Count;
            var value = Math.Min(10, total); // Max progress is 10
            progressBarEngagement.Value = value;
        }
    }
}
