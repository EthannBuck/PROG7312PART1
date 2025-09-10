using System;
using System.Windows.Forms;

namespace WindowsFormApp1
{
    public partial class LocalEventsForm : Form
    {
        public LocalEventsForm()
        {
            InitializeComponent();
        }

        private ListBox listBoxEvents;

        private void LocalEventsForm_Load(object sender, EventArgs e)
        {
            this.Text = "Local Events & Announcements";

            // Create ListBox dynamically
            listBoxEvents = new ListBox
            {
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(300, 200)
            };

            this.Controls.Add(listBoxEvents);

            // Populate with example events
            listBoxEvents.Items.Add("Community Cleanup - Sept 5");
            listBoxEvents.Items.Add("Town Hall Meeting - Sept 10");
            listBoxEvents.Items.Add("Charity Run - Sept 15");
        }

    }
}
