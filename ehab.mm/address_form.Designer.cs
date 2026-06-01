
namespace ehab.mm
{
    partial class address_form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(address_form));
            System.Windows.Forms.Label address_idLabel;
            System.Windows.Forms.Label address_nameLabel;
            this.address_DataSet = new ehab.mm.address_DataSet();
            this.address_TableBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.address_TableTableAdapter = new ehab.mm.address_DataSetTableAdapters.address_TableTableAdapter();
            this.tableAdapterManager = new ehab.mm.address_DataSetTableAdapters.TableAdapterManager();
            this.address_TableBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.address_TableBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.address_TableDataGridView = new System.Windows.Forms.DataGridView();
            this.address_idTextBox = new System.Windows.Forms.TextBox();
            this.address_nameTextBox = new System.Windows.Forms.TextBox();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            address_idLabel = new System.Windows.Forms.Label();
            address_nameLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.address_DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.address_TableBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.address_TableBindingNavigator)).BeginInit();
            this.address_TableBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.address_TableDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // address_DataSet
            // 
            this.address_DataSet.DataSetName = "address_DataSet";
            this.address_DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // address_TableBindingSource
            // 
            this.address_TableBindingSource.DataMember = "address_Table";
            this.address_TableBindingSource.DataSource = this.address_DataSet;
            // 
            // address_TableTableAdapter
            // 
            this.address_TableTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.address_TableTableAdapter = this.address_TableTableAdapter;
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.UpdateOrder = ehab.mm.address_DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // address_TableBindingNavigator
            // 
            this.address_TableBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.address_TableBindingNavigator.BindingSource = this.address_TableBindingSource;
            this.address_TableBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.address_TableBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.address_TableBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.address_TableBindingNavigatorSaveItem});
            this.address_TableBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.address_TableBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.address_TableBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.address_TableBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.address_TableBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.address_TableBindingNavigator.Name = "address_TableBindingNavigator";
            this.address_TableBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.address_TableBindingNavigator.Size = new System.Drawing.Size(532, 25);
            this.address_TableBindingNavigator.TabIndex = 0;
            this.address_TableBindingNavigator.Text = "bindingNavigator1";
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
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 23);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Current position";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(35, 15);
            this.bindingNavigatorCountItem.Text = "of {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Total number of items";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 6);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(23, 20);
            this.bindingNavigatorMoveNextItem.Text = "Move next";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(23, 20);
            this.bindingNavigatorMoveLastItem.Text = "Move last";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 6);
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
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(23, 20);
            this.bindingNavigatorDeleteItem.Text = "Delete";
            // 
            // address_TableBindingNavigatorSaveItem
            // 
            this.address_TableBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.address_TableBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("address_TableBindingNavigatorSaveItem.Image")));
            this.address_TableBindingNavigatorSaveItem.Name = "address_TableBindingNavigatorSaveItem";
            this.address_TableBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 23);
            this.address_TableBindingNavigatorSaveItem.Text = "Save Data";
            this.address_TableBindingNavigatorSaveItem.Click += new System.EventHandler(this.address_TableBindingNavigatorSaveItem_Click);
            // 
            // address_TableDataGridView
            // 
            this.address_TableDataGridView.AutoGenerateColumns = false;
            this.address_TableDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.address_TableDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2});
            this.address_TableDataGridView.DataSource = this.address_TableBindingSource;
            this.address_TableDataGridView.Location = new System.Drawing.Point(115, 157);
            this.address_TableDataGridView.Name = "address_TableDataGridView";
            this.address_TableDataGridView.Size = new System.Drawing.Size(242, 87);
            this.address_TableDataGridView.TabIndex = 1;
            // 
            // address_idLabel
            // 
            address_idLabel.AutoSize = true;
            address_idLabel.Location = new System.Drawing.Point(147, 92);
            address_idLabel.Name = "address_idLabel";
            address_idLabel.Size = new System.Drawing.Size(62, 13);
            address_idLabel.TabIndex = 2;
            address_idLabel.Text = "رقم العنوان:";
            // 
            // address_idTextBox
            // 
            this.address_idTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.address_TableBindingSource, "address_id", true));
            this.address_idTextBox.Location = new System.Drawing.Point(231, 89);
            this.address_idTextBox.Name = "address_idTextBox";
            this.address_idTextBox.Size = new System.Drawing.Size(100, 20);
            this.address_idTextBox.TabIndex = 3;
            // 
            // address_nameLabel
            // 
            address_nameLabel.AutoSize = true;
            address_nameLabel.Location = new System.Drawing.Point(147, 118);
            address_nameLabel.Name = "address_nameLabel";
            address_nameLabel.Size = new System.Drawing.Size(67, 13);
            address_nameLabel.TabIndex = 4;
            address_nameLabel.Text = "اسم العنوان:";
            // 
            // address_nameTextBox
            // 
            this.address_nameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.address_TableBindingSource, "address_name", true));
            this.address_nameTextBox.Location = new System.Drawing.Point(231, 115);
            this.address_nameTextBox.Name = "address_nameTextBox";
            this.address_nameTextBox.Size = new System.Drawing.Size(100, 20);
            this.address_nameTextBox.TabIndex = 5;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "address_id";
            this.dataGridViewTextBoxColumn1.HeaderText = "رقم العنوان";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "address_name";
            this.dataGridViewTextBoxColumn2.HeaderText = "اسم العنوان";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // address_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(532, 277);
            this.Controls.Add(address_idLabel);
            this.Controls.Add(this.address_idTextBox);
            this.Controls.Add(address_nameLabel);
            this.Controls.Add(this.address_nameTextBox);
            this.Controls.Add(this.address_TableDataGridView);
            this.Controls.Add(this.address_TableBindingNavigator);
            this.MinimizeBox = false;
            this.Name = "address_form";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "شاشة العناوين";
            this.Load += new System.EventHandler(this.address_form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.address_DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.address_TableBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.address_TableBindingNavigator)).EndInit();
            this.address_TableBindingNavigator.ResumeLayout(false);
            this.address_TableBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.address_TableDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private address_DataSet address_DataSet;
        private System.Windows.Forms.BindingSource address_TableBindingSource;
        private address_DataSetTableAdapters.address_TableTableAdapter address_TableTableAdapter;
        private address_DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator address_TableBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton address_TableBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView address_TableDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.TextBox address_idTextBox;
        private System.Windows.Forms.TextBox address_nameTextBox;
    }
}