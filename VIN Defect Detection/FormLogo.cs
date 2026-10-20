using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VIN_Defect_Detection
{
    public partial class FormLogo : Form
    {
        public FormLogo()
        {
            InitializeComponent();
        }
        public DateTime time = DateTime.Now;
        private void FormLogo_Load(object sender, EventArgs e)
        {
            time = DateTime.Now;
        }

        public void CloseForm()
        {
            Invoke(new Action(() => { Close(); }));
        }
    }
}
