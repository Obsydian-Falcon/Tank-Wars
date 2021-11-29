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

            this.Size = new Size(viewSize, viewSize + 60);

            // register handlers for the controller's events
            theController.Connected += HandleConnected;
            theController.UpdateArrived += OnFrame;
            theController.Error += ShowError;

            // Set up key and mouse handlers
            this.KeyDown += HandleKeyDown;
            this.KeyUp += HandleKeyUp;
            drawingPanel.MouseDown += HandleMouseDown;
            drawingPanel.MouseUp += HandleMouseUp;
            drawingPanel.MouseMove += HandleMouseMove;
            drawingPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
        }

        private void ShowError(string error)
        {
            // Disconnect? Display error message
            DialogResult message = MessageBox.Show(error, "Error");
            theController.Close();

            // Reenable the form controls
            this.Invoke(new MethodInvoker(delegate
            {
                Connect.Enabled = true;
                NameText.Enabled = true;
                ServerText.Enabled = true;
                KeyPreview = false;
            }));
        }

        private void Connect_Click(object sender, EventArgs e)
        {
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
            string about = "";
            DialogResult message = MessageBox.Show(about, "About Tank Wars");
        }

        /// <summary>
        /// Key down handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HandleKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W)
                theController.HandleMoveRequest("up");
            if (e.KeyCode == Keys.A)
                theController.HandleMoveRequest("left");
            if (e.KeyCode == Keys.S)
                theController.HandleMoveRequest("down");
            if (e.KeyCode == Keys.D)
                theController.HandleMoveRequest("right");
            if (e.KeyCode == Keys.Escape)
                Application.Exit();


            // Prevent other key handlers from running
            e.SuppressKeyPress = true;
            e.Handled = true;
        }


        /// <summary>
        /// Key up handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HandleKeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W)
                theController.CancelMoveRequest("up");
            if (e.KeyCode == Keys.A)
                theController.CancelMoveRequest("left");
            if (e.KeyCode == Keys.S)
                theController.CancelMoveRequest("down");
            if (e.KeyCode == Keys.D)
                theController.CancelMoveRequest("right");
        }

        /// <summary>
        /// Handle mouse down
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HandleMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                theController.HandleMouseRequest("main");
            if (e.Button == MouseButtons.Right)
                theController.HandleMouseRequest("alt");
        }

        /// <summary>
        /// Handle mouse up
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void HandleMouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left || e.Button == MouseButtons.Right)
                theController.CancelMouseRequest();
        }

        private void HandleMouseMove(object sender, MouseEventArgs e)
        {
            // Get mouse position and angle from center
            Vector2D aimDir = new Vector2D(e.X - (viewSize / 2), e.Y - (viewSize / 2));
            aimDir.Normalize();

            theController.HandleMouseMovement(aimDir);
        }
    }
}