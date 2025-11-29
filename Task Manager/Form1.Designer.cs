using System;
using System.Windows.Forms;

namespace TaskManagerApp
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private TextBox txtTask;
        private Button btnAddTask;
        private ListBox lstTasks;
        private Button btnRemoveSelected;
        private Button btnClearAll;
        private CheckBox chkConfirmDelete;
        private Label lblStatus;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtTask = new TextBox();
            btnAddTask = new Button();
            lstTasks = new ListBox();
            btnRemoveSelected = new Button();
            btnClearAll = new Button();
            chkConfirmDelete = new CheckBox();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // txtTask
            // 
            txtTask.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTask.Location = new Point(16, 20);
            txtTask.Name = "txtTask";
            txtTask.Size = new Size(420, 25);
            txtTask.TabIndex = 0;
            txtTask.TextChanged += txtTask_TextChanged;
            // 
            // btnAddTask
            // 
            btnAddTask.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddTask.Enabled = false;
            btnAddTask.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnAddTask.Location = new Point(454, 18);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(110, 28);
            btnAddTask.TabIndex = 1;
            btnAddTask.Text = "Add Task";
            btnAddTask.UseVisualStyleBackColor = true;
            btnAddTask.Click += btnAddTask_Click;
            // 
            // lstTasks
            // 
            lstTasks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstTasks.Font = new Font("Segoe UI", 10F);
            lstTasks.FormattingEnabled = true;
            lstTasks.ItemHeight = 17;
            lstTasks.Location = new Point(16, 64);
            lstTasks.Name = "lstTasks";
            lstTasks.Size = new Size(420, 259);
            lstTasks.TabIndex = 2;
            lstTasks.SelectedIndexChanged += lstTasks_SelectedIndexChanged;
            // 
            // btnRemoveSelected
            // 
            btnRemoveSelected.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRemoveSelected.Location = new Point(454, 64);
            btnRemoveSelected.Name = "btnRemoveSelected";
            btnRemoveSelected.Size = new Size(110, 30);
            btnRemoveSelected.TabIndex = 3;
            btnRemoveSelected.Text = "Remove Selected";
            btnRemoveSelected.UseVisualStyleBackColor = true;
            btnRemoveSelected.Click += btnRemoveSelected_Click;
            // 
            // btnClearAll
            // 
            btnClearAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClearAll.Location = new Point(454, 104);
            btnClearAll.Name = "btnClearAll";
            btnClearAll.Size = new Size(110, 30);
            btnClearAll.TabIndex = 4;
            btnClearAll.Text = "Clear All";
            btnClearAll.UseVisualStyleBackColor = true;
            btnClearAll.Click += btnClearAll_Click;
            // 
            // chkConfirmDelete
            // 
            chkConfirmDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkConfirmDelete.AutoSize = true;
            chkConfirmDelete.Checked = true;
            chkConfirmDelete.CheckState = CheckState.Checked;
            chkConfirmDelete.Location = new Point(440, 150);
            chkConfirmDelete.Name = "chkConfirmDelete";
            chkConfirmDelete.Size = new Size(134, 23);
            chkConfirmDelete.TabIndex = 5;
            chkConfirmDelete.Text = "Ask before delete";
            chkConfirmDelete.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblStatus.Location = new Point(16, 336);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(540, 28);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Ready.";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            AcceptButton = btnAddTask;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(600, 420);
            Controls.Add(lblStatus);
            Controls.Add(chkConfirmDelete);
            Controls.Add(btnClearAll);
            Controls.Add(btnRemoveSelected);
            Controls.Add(lstTasks);
            Controls.Add(btnAddTask);
            Controls.Add(txtTask);
            Font = new Font("Segoe UI", 10F);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Task Manager";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
