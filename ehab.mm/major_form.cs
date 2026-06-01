using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ehab.mm
{
    public partial class major_form : Form
    {
        public major_form()
        {
            InitializeComponent();
        }

        private void major_TableBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.major_TableBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.major_DataSet);

        }

        private void major_form_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'major_DataSet.major_Table' table. You can move, or remove it, as needed.
            this.major_TableTableAdapter.Fill(this.major_DataSet.major_Table);

        }
    }
}
