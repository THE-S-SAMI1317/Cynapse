using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cynapse
{
    public partial class FormDashboard : Form
    {
        public FormDashboard()
        {
            InitializeComponent();
            MessageBox.Show($"WinSize {this.Size}\n" +
                             $"CSize {this.ClientSize}");
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {

        }
    }
}
