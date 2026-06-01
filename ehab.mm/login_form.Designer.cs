
namespace ehab.mm
{
    partial class login_form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label nameLabel;
            System.Windows.Forms.Label passLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(login_form));
            this.login_TableBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.login_TableBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.login_DataSet = new ehab.mm.login_DataSet();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.login_TableBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.x = new System.Windows.Forms.TextBox();
            this.y = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.t_t = new System.Windows.Forms.Button();
            this.login_TableTableAdapter = new ehab.mm.login_DataSetTableAdapters.login_TableTableAdapter();
            this.tableAdapterManager = new ehab.mm.login_DataSetTableAdapters.TableAdapterManager();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            nameLabel = new System.Windows.Forms.Label();
            passLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.login_TableBindingNavigator)).BeginInit();
            this.login_TableBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.login_TableBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.login_DataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // nameLabel
            // 
            nameLabel.AutoSize = true;
            nameLabel.Location = new System.Drawing.Point(213, 68);
            nameLabel.Name = "nameLabel";
            nameLabel.Size = new System.Drawing.Size(85, 13);
            nameLabel.TabIndex = 1;
            nameLabel.Text = "اسم المستخدم:";
            nameLabel.Click += new System.EventHandler(this.nameLabel_Click);
            // 
            // passLabel
            // 
            passLabel.AutoSize = true;
            passLabel.Location = new System.Drawing.Point(235, 123);
            passLabel.Name = "passLabel";
            passLabel.Size = new System.Drawing.Size(63, 13);
            passLabel.TabIndex = 3;
            passLabel.Text = "كلمة المرور:";
            // 
            // login_TableBindingNavigator
            // 
            this.login_TableBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.login_TableBindingNavigator.BindingSource = this.login_TableBindingSource;
            this.login_TableBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.login_TableBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.login_TableBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorAddNewItem,
            this.bindingNavigatorDeleteItem,
            this.login_TableBindingNavigatorSaveItem});
            this.login_TableBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.login_TableBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.login_TableBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.login_TableBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.login_TableBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.login_TableBindingNavigator.Name = "login_TableBindingNavigator";
            this.login_TableBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.login_TableBindingNavigator.Size = new System.Drawing.Size(649, 25);
            this.login_TableBindingNavigator.TabIndex = 0;
            this.login_TableBindingNavigator.Text = "bindingNavigator1";
            // 
            // bindingNavigatorAddNewItem
            // 
            this.bindingNavigatorAddNewItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorAddNewItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorAddNewItem.Image")));
            this.bindingNavigatorAddNewItem.Name = "bindingNavigatorAddNewItem";
            this.bindingNavigatorAddNewItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorAddNewItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorAddNewItem.Text = "Add new";
            // 
            // login_TableBindingSource
            // 
            this.login_TableBindingSource.DataMember = "login_Table";
            this.login_TableBindingSource.DataSource = this.login_DataSet;
            // 
            // login_DataSet
            // 
            this.login_DataSet.DataSetName = "login_DataSet";
            this.login_DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(35, 22);
            this.bindingNavigatorCountItem.Text = "of {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Total number of items";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorDeleteItem.Text = "Delete";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveFirstItem.Text = "Move first";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMovePreviousItem.Text = "Move previous";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Position";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Current position";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveNextItem.Text = "Move next";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 22);
            this.bindingNavigatorMoveLastItem.Text = "Move last";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 25);
            // 
            // login_TableBindingNavigatorSaveItem
            // 
            this.login_TableBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.login_TableBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("login_TableBindingNavigatorSaveItem.Image")));
            this.login_TableBindingNavigatorSaveItem.Name = "login_TableBindingNavigatorSaveItem";
            this.login_TableBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.login_TableBindingNavigatorSaveItem.Text = "Save Data";
            this.login_TableBindingNavigatorSaveItem.Click += new System.EventHandler(this.login_TableBindingNavigatorSaveItem_Click);
            // 
            // x
            // 
            this.x.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.login_TableBindingSource, "name", true));
            this.x.Location = new System.Drawing.Point(322, 61);
            this.x.Name = "x";
            this.x.Size = new System.Drawing.Size(100, 20);
            this.x.TabIndex = 2;
            // 
            // y
            // 
            this.y.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.login_TableBindingSource, "pass", true));
            this.y.Location = new System.Drawing.Point(322, 116);
            this.y.Name = "y";
            this.y.PasswordChar = '*';
            this.y.Size = new System.Drawing.Size(100, 20);
            this.y.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(384, 185);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "اغلاق";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // t_t
            // 
            this.t_t.Location = new System.Drawing.Point(216, 185);
            this.t_t.Name = "t_t";
            this.t_t.Size = new System.Drawing.Size(75, 23);
            this.t_t.TabIndex = 6;
            this.t_t.Text = "تسجيل الدخول";
            this.t_t.UseVisualStyleBackColor = true;
            this.t_t.Click += new System.EventHandler(this.t_t_Click);
            // 
            // login_TableTableAdapter
            // 
            this.login_TableTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.login_TableTableAdapter = this.login_TableTableAdapter;
            this.tableAdapterManager.UpdateOrder = ehab.mm.login_DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(428, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "اسم المستخدم (1)";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(441, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(85, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "كلمة المرور(123)";
            // 
            // login_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(649, 274);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.t_t);
            this.Controls.Add(this.button1);
            this.Controls.Add(nameLabel);
            this.Controls.Add(this.x);
            this.Controls.Add(passLabel);
            this.Controls.Add(this.y);
            this.Controls.Add(this.login_TableBindingNavigator);
            this.MaximizeBox = false;
            this.Name = "login_form";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "تسجيل الدخول";
            this.Load += new System.EventHandler(this.login_form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.login_TableBindingNavigator)).EndInit();
            this.login_TableBindingNavigator.ResumeLayout(false);
            this.login_TableBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.login_TableBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.login_DataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private login_DataSet login_DataSet;
        private System.Windows.Forms.BindingSource login_TableBindingSource;
        private login_DataSetTableAdapters.login_TableTableAdapter login_TableTableAdapter;
        private login_DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator login_TableBindingNavigator;
        private System.Windows.Forms.ToolStripButton bindingNavigatorAddNewItem;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton login_TableBindingNavigatorSaveItem;
        private System.Windows.Forms.TextBox x;
        private System.Windows.Forms.TextBox y;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button t_t;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}