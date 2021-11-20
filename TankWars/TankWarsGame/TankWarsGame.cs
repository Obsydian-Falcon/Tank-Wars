using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TankWars
{
    public partial class TankGameWindow : Form
    {
        // The controller object that handles communication and logic
        GameController controller;

        public TankGameWindow()
        {
            InitializeComponent();
            controller = new GameController();

            // register handlers for the controller's events
            //controller.MessagesArrived += DisplayMessages;
            //controller.Error += ShowError;
            //controller.Connected += HandleConnected;
        }

        private void NameText_TextChanged(object sender, EventArgs e)
        {
            // Don't allow players to connect with default name
            if (NameText.Text == "Insert Player Name")
            {
                //DialogResult message = MessageBox.Show("Please Enter a Player Name", "Error");
            }
        }

        private void Connect_Click(object sender, EventArgs e)
        {

        }

        private void ControlsButton_Click(object sender, EventArgs e)
        {

        }

        private void AboutButton_Click(object sender, EventArgs e)
        {

        }
    }
}