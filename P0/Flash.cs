using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace P0
{
    public partial class Flash : Form
    {
        public Flash()
        {
            InitializeComponent();
            textBox1.Select(0, 0);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Enabled = false;
            this.Close();
        }

        public Flash(bool bAutoClose)
        {
            InitializeComponent();
            textBox1.Select(0, 0);
            if (bAutoClose)
            {
                // AutoClose -- Por el Timer
                timer1.Enabled = true;
                button1.Visible = false;
            }
            else
            {
                // Close -- Por el boton
                button1.Visible = true;
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void Flash_Click(object sender, EventArgs e)
        {
            Flash f = new Flash(false);
            f.ShowDialog();
        }
    }
}
   