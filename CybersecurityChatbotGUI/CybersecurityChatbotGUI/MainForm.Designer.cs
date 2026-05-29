namespace CybersecurityChatbotGUI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer? components = null;

        private System.Windows.Forms.RichTextBox chatBox = new();
        private System.Windows.Forms.TextBox inputBox = new();
        private System.Windows.Forms.Button sendButton = new();
        private System.Windows.Forms.Label headerLabel = new();
        private System.Windows.Forms.Label nameLabel = new();
        private System.Windows.Forms.Panel headerPanel = new();
        private System.Windows.Forms.Panel inputPanel = new();

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.headerPanel.SuspendLayout();
            this.inputPanel.SuspendLayout();
            this.SuspendLayout();

            // Form
            this.Text = "CyberBot — Cybersecurity Awareness Chatbot";
            this.Size = new System.Drawing.Size(800, 620);
            this.MinimumSize = new System.Drawing.Size(700, 500);
            this.BackColor = System.Drawing.Color.FromArgb(15, 15, 30);
            this.ForeColor = System.Drawing.Color.White;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.MainForm_Load);

            // Header Panel
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Height = 90;
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(10, 10, 25);
            this.headerPanel.Padding = new System.Windows.Forms.Padding(10);

            // ASCII Header Label
            this.headerLabel.Text = "  ██████╗██╗   ██╗██████╗ ███████╗██████╗\r\n ██╔════╝╚██╗ ██╔╝██╔══██╗██╔════╝██╔══██╗\r\n ██║      ╚████╔╝ ██████╔╝█████╗  ██████╔╝\r\n ╚██████╗   ██║   ██████╔╝███████╗██║  ██║\r\n  ╚═════╝   ╚═╝   ╚═════╝ ╚══════╝╚═╝  ╚═╝";
            this.headerLabel.Font = new System.Drawing.Font("Consolas", 7f, System.Drawing.FontStyle.Bold);
            this.headerLabel.ForeColor = System.Drawing.Color.LimeGreen;
            this.headerLabel.AutoSize = false;
            this.headerLabel.Dock = System.Windows.Forms.DockStyle.Left;
            this.headerLabel.Width = 420;
            this.headerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // Name Label
            this.nameLabel.Text = "  User: Guest";
            this.nameLabel.Font = new System.Drawing.Font("Consolas", 10f);
            this.nameLabel.ForeColor = System.Drawing.Color.Cyan;
            this.nameLabel.AutoSize = false;
            this.nameLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.nameLabel.Padding = new System.Windows.Forms.Padding(0, 0, 20, 0);

            this.headerPanel.Controls.Add(this.nameLabel);
            this.headerPanel.Controls.Add(this.headerLabel);

            // Chat Box
            this.chatBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chatBox.BackColor = System.Drawing.Color.FromArgb(15, 15, 30);
            this.chatBox.ForeColor = System.Drawing.Color.White;
            this.chatBox.Font = new System.Drawing.Font("Consolas", 10f);
            this.chatBox.ReadOnly = true;
            this.chatBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.chatBox.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.chatBox.Padding = new System.Windows.Forms.Padding(10);

            // Input Panel
            this.inputPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.inputPanel.Height = 55;
            this.inputPanel.BackColor = System.Drawing.Color.FromArgb(20, 20, 45);
            this.inputPanel.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);

            // Input Box
            this.inputBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inputBox.BackColor = System.Drawing.Color.FromArgb(30, 30, 60);
            this.inputBox.ForeColor = System.Drawing.Color.White;
            this.inputBox.Font = new System.Drawing.Font("Consolas", 11f);
            this.inputBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inputBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.inputBox_KeyDown);

            // Send Button
            this.sendButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.sendButton.Width = 90;
            this.sendButton.Text = "Send";
            this.sendButton.BackColor = System.Drawing.Color.FromArgb(0, 180, 180);
            this.sendButton.ForeColor = System.Drawing.Color.Black;
            this.sendButton.Font = new System.Drawing.Font("Consolas", 10f, System.Drawing.FontStyle.Bold);
            this.sendButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.sendButton.FlatAppearance.BorderSize = 0;
            this.sendButton.Click += new System.EventHandler(this.sendButton_Click);

            this.inputPanel.Controls.Add(this.inputBox);
            this.inputPanel.Controls.Add(this.sendButton);

            // Add to Form
            this.Controls.Add(this.chatBox);
            this.Controls.Add(this.inputPanel);
            this.Controls.Add(this.headerPanel);

            this.headerPanel.ResumeLayout(false);
            this.inputPanel.ResumeLayout(false);
            this.inputPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}