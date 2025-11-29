using System;
using System.Windows.Forms;

namespace TaskManagerApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); // defined in Designer
            lblStatus.Text = "Ready";
            btnAddTask.Enabled = false;
        }

        private void txtTask_TextChanged(object sender, EventArgs e)
        {
            btnAddTask.Enabled = !string.IsNullOrWhiteSpace(txtTask.Text);
            lblStatus.Text = string.IsNullOrWhiteSpace(txtTask.Text) ? "No task entered" : "Ready to add task";
        }

        private void btnAddTask_Click(object sender, EventArgs e)
        {
            var t = txtTask.Text.Trim();
            if (t.Length == 0)
            {
                MessageBox.Show("Enter a task first.", "Empty", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblStatus.Text = "No task entered";
                return;
            }

            lstTasks.Items.Add(t);
            txtTask.Clear();
            lblStatus.Text = $"Task added at {DateTime.Now:hh:mm tt}";
        }

        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            if (lstTasks.SelectedIndex == -1)
            {
                lblStatus.Text = "No task selected";
                return;
            }

            string selected = lstTasks.SelectedItem.ToString();

            if (chkConfirmDelete.Checked)
            {
                if (MessageBox.Show($"Remove \"{selected}\"?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                {
                    lblStatus.Text = "Deletion canceled";
                    return;
                }
            }

            lstTasks.Items.RemoveAt(lstTasks.SelectedIndex);
            lblStatus.Text = "Task removed";
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            if (lstTasks.Items.Count == 0)
            {
                lblStatus.Text = "Nothing to clear";
                return;
            }

            if (MessageBox.Show("Clear all tasks?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
            {
                lblStatus.Text = "Clear canceled";
                return;
            }

            lstTasks.Items.Clear();
            lblStatus.Text = "All tasks cleared";
        }

        private void lstTasks_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstTasks.SelectedIndex != -1)
                lblStatus.Text = $"Selected: {lstTasks.SelectedItem}";
            else
                lblStatus.Text = "No task selected";
        }
    }
}
