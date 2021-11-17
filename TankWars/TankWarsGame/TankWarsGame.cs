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
        public TankGameWindow()
        {
            InitializeComponent();
        }

        private void NameText_TextChanged(object sender, EventArgs e)
        {
            // Don't allow players to connect with default name
            if (NameText.Text == "Insert Player Name")
            {
                //DialogResult message = MessageBox.Show("Please Enter a Player Name", "Error");
            }
        }
    }
}
