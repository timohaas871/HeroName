using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EnterName
{
    public partial class Form1 : Form
    {

        String heroName;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void nameLabel_Click(object sender, EventArgs e)
        {

        }

        private void nameButton_Click(object sender, EventArgs e)
        {
            heroName = nameInput.Text;
            outputLabel.Visible = true;
            outputLabel.Text = "Welcome " + heroName + ". Venture forth on your glorious adventure.";
        }




        private void outputLabel_Click(object sender, EventArgs e)
        { }
            
    }
}
