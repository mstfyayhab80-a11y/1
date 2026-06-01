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
    public partial class login_form : Form
    {
        public login_form()
        {
            InitializeComponent();
        }

        private void login_TableBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.login_TableBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.login_DataSet);

        }

        private void login_form_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'login_DataSet.login_Table' table. You can move, or remove it, as needed.
           // this.login_TableTableAdapter.Fill(this.login_DataSet.login_Table);

        }

        private void nameLabel_Click(object sender, EventArgs e)
        {

        }

        private void t_t_Click(object sender, EventArgs e)
        {
            this.login_TableTableAdapter.FillBylogin(this.login_DataSet.login_Table,x.Text,y.Text);
            if (this.login_DataSet.login_Table.Rows.Count>0)
            {
                student_form frm  = new  student_form ();
                    frm.Show();
                this.Visible = false;
            }
            else
            {
                MessageBox.Show("خطأ في اسم المستخدم او كلمة المرور");

            }
        }
    }
}
