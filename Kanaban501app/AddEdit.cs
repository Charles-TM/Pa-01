using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kanaban501app
{
    public partial class AddEdit : Form
    {
        public AddEdit()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //stage changes
            //submit changes to comboboxes and main database
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //close the form early, doesnt save because it isnt requested
            this.Close();
        }
    }
}
