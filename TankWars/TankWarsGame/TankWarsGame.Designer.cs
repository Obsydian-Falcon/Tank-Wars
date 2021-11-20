
namespace TankWars
{
    partial class TankGameWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TankGameWindow));
            this.ControlPanel = new System.Windows.Forms.Panel();
            this.ServerLabel = new System.Windows.Forms.Label();
            this.ServerText = new System.Windows.Forms.TextBox();
            this.NameText = new System.Windows.Forms.TextBox();
            this.NameLabel = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.HelpButton = new System.Windows.Forms.ToolStripMenuItem();
            this.ControlsButton = new System.Windows.Forms.ToolStripMenuItem();
            this.AboutButton = new System.Windows.Forms.ToolStripMenuItem();
            this.Connect = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ControlPanel
            // 
            this.ControlPanel.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ControlPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ControlPanel.Location = new System.Drawing.Point(0, 60);
            this.ControlPanel.Name = "ControlPanel";
            this.ControlPanel.Size = new System.Drawing.Size(800, 800);
            this.ControlPanel.TabIndex = 0;
            // 
            // ServerLabel
            // 
            this.ServerLabel.AutoSize = true;
            this.ServerLabel.Location = new System.Drawing.Point(12, 9);
            this.ServerLabel.Name = "ServerLabel";
            this.ServerLabel.Size = new System.Drawing.Size(54, 17);
            this.ServerLabel.TabIndex = 1;
            this.ServerLabel.Text = "Server:";
            // 
            // ServerText
            // 
            this.ServerText.Location = new System.Drawing.Point(65, 6);
            this.ServerText.Name = "ServerText";
            this.ServerText.Size = new System.Drawing.Size(100, 22);
            this.ServerText.TabIndex = 2;
            this.ServerText.Text = "localhost";
            // 
            // NameText
            // 
            this.NameText.Location = new System.Drawing.Point(271, 6);
            this.NameText.Name = "NameText";
            this.NameText.Size = new System.Drawing.Size(183, 22);
            this.NameText.TabIndex = 3;
            this.NameText.Text = "Insert Player Name";
            this.NameText.TextChanged += new System.EventHandler(this.NameText_TextChanged);
            // 
            // NameLabel
            // 
            this.NameLabel.AutoSize = true;
            this.NameLabel.Location = new System.Drawing.Point(178, 9);
            this.NameLabel.Name = "NameLabel";
            this.NameLabel.Size = new System.Drawing.Size(93, 17);
            this.NameLabel.TabIndex = 4;
            this.NameLabel.Text = "Player Name:";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.menuStrip1);
            this.panel1.Location = new System.Drawing.Point(728, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(72, 48);
            this.panel1.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.Transparent;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.HelpButton});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(72, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // HelpButton
            // 
            this.HelpButton.BackColor = System.Drawing.Color.Salmon;
            this.HelpButton.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ControlsButton,
            this.AboutButton});
            this.HelpButton.Name = "HelpButton";
            this.HelpButton.Size = new System.Drawing.Size(55, 24);
            this.HelpButton.Text = "Help";
            // 
            // ControlsButton
            // 
            this.ControlsButton.Name = "ControlsButton";
            this.ControlsButton.Size = new System.Drawing.Size(147, 26);
            this.ControlsButton.Text = "Controls";
            // 
            // AboutButton
            // 
            this.AboutButton.Name = "AboutButton";
            this.AboutButton.Size = new System.Drawing.Size(147, 26);
            this.AboutButton.Text = "About";
            // 
            // Connect
            // 
            this.Connect.BackColor = System.Drawing.Color.Salmon;
            this.Connect.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Connect.Cursor = System.Windows.Forms.Cursors.Cross;
            this.Connect.Location = new System.Drawing.Point(460, 6);
            this.Connect.Name = "Connect";
            this.Connect.Size = new System.Drawing.Size(97, 32);
            this.Connect.TabIndex = 5;
            this.Connect.Text = "Connect";
            this.Connect.UseVisualStyleBackColor = false;
            // 
            // TankGameWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 859);
            this.Controls.Add(this.Connect);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.NameLabel);
            this.Controls.Add(this.NameText);
            this.Controls.Add(this.ServerText);
            this.Controls.Add(this.ServerLabel);
            this.Controls.Add(this.ControlPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "TankGameWindow";
            this.Text = "Tank Wars";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel ControlPanel;
        private System.Windows.Forms.Label ServerLabel;
        private System.Windows.Forms.TextBox ServerText;
        private System.Windows.Forms.TextBox NameText;
        private System.Windows.Forms.Label NameLabel;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem HelpButton;
        private System.Windows.Forms.ToolStripMenuItem ControlsButton;
        private System.Windows.Forms.ToolStripMenuItem AboutButton;
        private System.Windows.Forms.Button Connect;
    }
}

