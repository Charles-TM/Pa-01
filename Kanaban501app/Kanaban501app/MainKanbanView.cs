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
    public partial class MainKanbanView : Form
    {
        public MainKanbanView()
        {
            InitializeComponent();
        }

        public List<Tasks>

        private void button1_Click(object sender, EventArgs e)
        {
            AddEdit thing = new AddEdit();
            thing.Show();   
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
