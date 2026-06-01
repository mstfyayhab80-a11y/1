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
    public partial class address_form : Form
    {
        public address_form()
        {
            InitializeComponent();
        }

        private void address_TableBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.address_TableBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.address_DataSet);

        }

        private void address_form_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'address_DataSet.address_Table' table. You can move, or remove it, as needed.
            this.address_TableTableAdapter.Fill(this.address_DataSet.address_Table);

        }
    }
}
