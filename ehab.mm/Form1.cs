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
    public partial class student_form : Form
    {
        public student_form()
        {
            InitializeComponent();
        }

        private void student_TableBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.student_TableBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.student_DataSet);

        }

        private void student_form_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'major_DataSet.major_Table' table. You can move, or remove it, as needed.
            this.major_TableTableAdapter.Fill(this.major_DataSet.major_Table);
            // TODO: This line of code loads data into the 'address_DataSet.address_Table' table. You can move, or remove it, as needed.
            this.address_TableTableAdapter.Fill(this.address_DataSet.address_Table);
            // TODO: This line of code loads data into the 'student_DataSet.student_Table' table. You can move, or remove it, as needed.
            this.student_TableTableAdapter.Fill(this.student_DataSet.student_Table);

        }

        private void address_idLabel_Click(object sender, EventArgs e)
        {
            address_form frm = new address_form();
            frm.Show();

        }

        private void major_idLabel_Click(object sender, EventArgs e)
        {
            major_form frm = new major_form();
            frm.Show();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'major_DataSet.major_Table' table. You can move, or remove it, as needed.
            this.major_TableTableAdapter.Fill(this.major_DataSet.major_Table);
            // TODO: This line of code loads data into the 'address_DataSet.address_Table' table. You can move, or remove it, as needed.
            this.address_TableTableAdapter.Fill(this.address_DataSet.address_Table);
            // TODO: This line of code loads data into the 'student_DataSet.student_Table' table. You can move, or remove it, as needed.
            this.student_TableTableAdapter.Fill(this.student_DataSet.student_Table);
        }

        private void x_TextChanged(object sender, EventArgs e)
        {
            this.student_TableTableAdapter.FillByName(this.student_DataSet.student_Table,x.Text);

        }
    }
}
