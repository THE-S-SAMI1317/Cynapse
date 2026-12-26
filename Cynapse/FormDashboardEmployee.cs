using System.Windows.Forms;

namespace Cynapse
{
    public partial class FormDashboardEmployee : Form
    {
        public FormDashboardEmployee()
        {
            InitializeComponent();
        }

        private void btnPOS_Click(object sender, System.EventArgs e)
        {
            pos posform = new pos();
            posform.Show();
            this.Close();
        }
    }
}
