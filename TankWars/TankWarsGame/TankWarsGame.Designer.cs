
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
            this.components = new System.ComponentModel.Container();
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
            this.PlayerNameTooltip = new System.Windows.Forms.ToolTip(this.components);
            this.ServerTooltip = new System.Windows.Forms.ToolTip(this.components);
            this.ConnectTooltip = new System.Windows.Forms.ToolTip(this.components);
            this.panel1.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ControlPanel
            // 
            this.ControlPanel.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ControlPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ControlPanel.Location = new System.Drawing.Point(0, 49);
            this.ControlPanel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ControlPanel.Name = "ControlPanel";
            this.ControlPanel.Size = new System.Drawing.Size(600, 650);
            this.ControlPanel.TabIndex = 0;
            // 
            // ServerLabel
            // 
            this.ServerLabel.AutoSize = true;
            this.ServerLabel.Font = new System.Drawing.Font("Elephant", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ServerLabel.Location = new System.Drawing.Point(0, 14);
            this.ServerLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ServerLabel.Name = "ServerLabel";
            this.ServerLabel.Size = new System.Drawing.Size(73, 21);
            this.ServerLabel.TabIndex = 1;
            this.ServerLabel.Text = "Server:";
            // 
            // ServerText
            // 
            this.ServerText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ServerText.Location = new System.Drawing.Point(78, 14);
            this.ServerText.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.ServerText.Name = "ServerText";
            this.ServerText.Size = new System.Drawing.Size(90, 23);
            this.ServerText.TabIndex = 2;
            this.ServerText.Text = "localhost";
            this.ServerTooltip.SetToolTip(this.ServerText, "Type your desired server to connect to.");
            // 
            // NameText
            // 
            this.NameText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NameText.Location = new System.Drawing.Point(303, 14);
            this.NameText.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.NameText.MaxLength = 16;
            this.NameText.Name = "NameText";
            this.NameText.Size = new System.Drawing.Size(135, 23);
            this.NameText.TabIndex = 3;
            this.NameText.Text = "Insert Name Here";
            this.PlayerNameTooltip.SetToolTip(this.NameText, "Type your desired player name here. Max 16 characters.");
            this.NameText.TextChanged += new System.EventHandler(this.NameText_TextChanged);
            // 
            // NameLabel
            // 
            this.NameLabel.AutoSize = true;
            this.NameLabel.Font = new System.Drawing.Font("Elephant", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NameLabel.Location = new System.Drawing.Point(172, 15);
            this.NameLabel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.NameLabel.Name = "NameLabel";
            this.NameLabel.Size = new System.Drawing.Size(128, 21);
            this.NameLabel.TabIndex = 4;
            this.NameLabel.Text = "Player Name:";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.menuStrip1);
            this.panel1.Location = new System.Drawing.Point(534, 13);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(59, 36);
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
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(59, 27);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // HelpButton
            // 
            this.HelpButton.AutoToolTip = true;
            this.HelpButton.BackColor = System.Drawing.Color.Salmon;
            this.HelpButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.HelpButton.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ControlsButton,
            this.AboutButton});
            this.HelpButton.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.HelpButton.Name = "HelpButton";
            this.HelpButton.Size = new System.Drawing.Size(53, 23);
            this.HelpButton.Text = "Help";
            this.HelpButton.ToolTipText = "The help menu.";
            // 
            // ControlsButton
            // 
            this.ControlsButton.AutoToolTip = true;
            this.ControlsButton.BackColor = System.Drawing.Color.MistyRose;
            this.ControlsButton.Name = "ControlsButton";
            this.ControlsButton.Size = new System.Drawing.Size(180, 24);
            this.ControlsButton.Text = "Controls";
            this.ControlsButton.ToolTipText = "Learn the controls.";
            this.ControlsButton.Click += new System.EventHandler(this.ControlsButton_Click);
            // 
            // AboutButton
            // 
            this.AboutButton.AutoToolTip = true;
            this.AboutButton.BackColor = System.Drawing.Color.MistyRose;
            this.AboutButton.Name = "AboutButton";
            this.AboutButton.Size = new System.Drawing.Size(180, 24);
            this.AboutButton.Text = "About";
            this.AboutButton.ToolTipText = "Information about the game.";
            this.AboutButton.Click += new System.EventHandler(this.AboutButton_Click);
            // 
            // Connect
            // 
            this.Connect.BackColor = System.Drawing.Color.Salmon;
            this.Connect.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Connect.Cursor = System.Windows.Forms.Cursors.Cross;
            this.Connect.FlatAppearance.BorderSize = 0;
            this.Connect.FlatAppearance.MouseDownBackColor = System.Drawing.Color.IndianRed;
            this.Connect.FlatAppearance.MouseOverBackColor = System.Drawing.Color.LightSalmon;
            this.Connect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Connect.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Connect.Location = new System.Drawing.Point(449, 14);
            this.Connect.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Connect.Name = "Connect";
            this.Connect.Size = new System.Drawing.Size(75, 25);
            this.Connect.TabIndex = 5;
            this.Connect.Text = "Connect";
            this.ConnectTooltip.SetToolTip(this.Connect, "Click to connect!");
            this.Connect.UseVisualStyleBackColor = false;
            this.Connect.Click += new System.EventHandler(this.Connect_Click);
            // 
            // PlayerNameTooltip
            // 
            this.PlayerNameTooltip.ToolTipTitle = "Player Name";
            // 
            // ServerTooltip
            // 
            this.ServerTooltip.ToolTipTitle = "Server";
            // 
            // TankGameWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 698);
            this.Controls.Add(this.Connect);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.NameLabel);
            this.Controls.Add(this.NameText);
            this.Controls.Add(this.ServerText);
            this.Controls.Add(this.ServerLabel);
            this.Controls.Add(this.ControlPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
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
        private System.Windows.Forms.ToolTip ServerTooltip;
        private System.Windows.Forms.ToolTip PlayerNameTooltip;
        private System.Windows.Forms.ToolTip ConnectTooltip;
    }
}

