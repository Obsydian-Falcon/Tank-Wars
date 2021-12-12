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
        // The model of the game world
        private World theWorld;
        // The panel to draw objects on
        private DrawingPanel drawingPanel;
        // Size of the camera view
        private const int viewSize = 900;
        // Boolean flags for disabling the connect button
        private bool nameTextIsEmpty = false;
        private bool serverTextIsEmpty = false;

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
            // The multipliers are some stupid scaling error
            this.Size = new Size((int)(viewSize * 1.018), (int)(viewSize * 1.035) + 60);
            this.Icon = Icon.ExtractAssociatedIcon("..\\..\\..\\Resources\\Images\\TankGame.ico");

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

        /// <summary>
        /// Helper for showing an error message
        /// </summary>
        /// <param name="error"></param>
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

        /// <summary>
        /// Handler for when the connect button has been clicked
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Connect_Click(object sender, EventArgs e)
        {
            // Don't allow players to connect with default name or no name
            if (NameText.Text == "Insert Name Here" || NameText.Text == "")
            {
                DialogResult message = MessageBox.Show("Please Enter a Player Name", "Error");
                return;
            }

            // Disable the form controls
            Connect.Enabled = false;
            NameText.Enabled = false;
            ServerText.Enabled = false;

            // Attempt a connection
            theController.Connect(ServerText.Text);
        }

        /// <summary>
        /// Handler for when the controller has established a network connection
        /// </summary>
        private void HandleConnected()
        {
            theController.SendToServer(NameText.Text);

            // Enable the global form to capture key presses
            KeyPreview = true;
        }

        /// <summary>
        /// Handler for the controller's UpdateArrived event
        /// </summary>
        private void OnFrame()
        {
            // Invalidate this form and all its children
            // This will cause the form to redraw as soon as it can
            try { this.Invoke(new MethodInvoker(delegate { this.Invalidate(true); })); }
            catch { Application.Exit(); }
        }

        private void ControlsButton_Click(object sender, EventArgs e)
        {
            // Display the list of controls
            string controls = System.IO.File.ReadAllText("..\\..\\..\\Resources\\controls.txt");
            DialogResult message = MessageBox.Show(controls, "Game Controls");
        }

        private void AboutButton_Click(object sender, EventArgs e)
        {
            // Display the 'about' info
            string about = System.IO.File.ReadAllText("..\\..\\..\\Resources\\about.txt");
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
            theWorld.MousePosition = aimDir;
            aimDir.Normalize();

            theController.HandleMouseMovement(aimDir);
        }

        private void NameText_TextChanged(object sender, EventArgs e)
        {
            if (NameText.Text == "")
                nameTextIsEmpty = true;
            else
                nameTextIsEmpty = false;

            if (nameTextIsEmpty && serverTextIsEmpty)
                Connect.Enabled = false;
            else
                Connect.Enabled = true;
        }

        private void ServerText_TextChanged(object sender, EventArgs e)
        {
            if (ServerText.Text == "")
                serverTextIsEmpty = true;
            else
                serverTextIsEmpty = false;

            if (nameTextIsEmpty && serverTextIsEmpty)
                Connect.Enabled = false;
            else
                Connect.Enabled = true;
        }
    }
}