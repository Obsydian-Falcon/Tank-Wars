using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Models;

namespace TankWars
{
    public partial class TankGameWindow : Form
    {
        // The controller object that handles communication and logic
        private GameController theController;

        private World theWorld;

        private DrawingPanel drawingPanel;

        private const int viewSize = 900;

        public TankGameWindow(GameController ctrl)
        {
            InitializeComponent();
            theController = ctrl;
            theWorld = theController.GetWorld();

            // Place and add the drawing panel
            drawingPanel = new DrawingPanel(theWorld);
            drawingPanel.Location = new Point(0, 60);
            drawingPanel.Size = new Size(viewSize, viewSize);
            this.Controls.Add(drawingPanel);

            // register handlers for the controller's events
            theController.Connected += HandleConnected;
            theController.UpdateArrived += OnFrame;
            theController.Error += ShowError;
        }

        private void ShowError(string error)
        {
            // Disconnect? Display error message
            DialogResult message = MessageBox.Show(error, "Error");
            theController.Close();
        }

        private void Connect_Click(object sender, EventArgs e)
        {
            // potentially add no duplicate checking

            // Don't allow players to connect with default name or no name
            if (NameText.Text == "Insert Name Here" || NameText.Text == "")
            {
                DialogResult message = MessageBox.Show("Please Enter a Player Name", "Error");
            }

            // Disable the form controls
            Connect.Enabled = false;
            NameText.Enabled = false;
            ServerText.Enabled = false;

            // Enable the global form to capture key presses
            KeyPreview = true;

            // Attempt a connection
            theController.Connect(ServerText.Text);
        }

        /// <summary>
        /// Handler for when the controller has established a network connection
        /// </summary>
        private void HandleConnected()
        {
            theController.SendToServer(NameText.Text);
        }

        /// <summary>
        /// Handler for the controller's UpdateArrived event
        /// </summary>
        private void OnFrame()
        {
            // Invalidate this form and all its children
            // This will cause the form to redraw as soon as it can
            this.Invoke(new MethodInvoker(delegate { this.Invalidate(true); }));
        }


        private void ControlsButton_Click(object sender, EventArgs e)
        {
            // Display the list of controls
            string controls = "";
            DialogResult message = MessageBox.Show(controls, "Game Controls");
        }

        private void AboutButton_Click(object sender, EventArgs e)
        {
            // Display the 'about' info
            string controls = "";
            DialogResult message = MessageBox.Show(controls, "About Tank Wars");
        }

        private void TempButton_Click(object sender, EventArgs e)
        {
            OnFrame();
        }
    }
}