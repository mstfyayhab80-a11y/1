
namespace ehab.mm
{
    partial class major_form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(major_form));
            System.Windows.Forms.Label major_idLabel;
            System.Windows.Forms.Label major_nameLabel;
            System.Windows.Forms.Label name_teetchLabel;
            System.Windows.Forms.Label almstahaLabel;
            this.major_DataSet = new ehab.mm.major_DataSet();
            this.major_TableBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.major_TableTableAdapter = new ehab.mm.major_DataSetTableAdapters.major_TableTableAdapter();
            this.tableAdapterManager = new ehab.mm.major_DataSetTableAdapters.TableAdapterManager();
            this.major_TableBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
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
            this.major_TableBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.major_TableDataGridView = new System.Windows.Forms.DataGridView();
            this.major_idTextBox = new System.Windows.Forms.TextBox();
            this.major_nameTextBox = new System.Windows.Forms.TextBox();
            this.name_teetchTextBox = new System.Windows.Forms.TextBox();
            this.almstahaTextBox = new System.Windows.Forms.TextBox();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            major_idLabel = new System.Windows.Forms.Label();
            major_nameLabel = new System.Windows.Forms.Label();
            name_teetchLabel = new System.Windows.Forms.Label();
            almstahaLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.major_DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.major_TableBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.major_TableBindingNavigator)).BeginInit();
            this.major_TableBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.major_TableDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // major_DataSet
            // 
            this.major_DataSet.DataSetName = "major_DataSet";
            this.major_DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // major_TableBindingSource
            // 
            this.major_TableBindingSource.DataMember = "major_Table";
            this.major_TableBindingSource.DataSource = this.major_DataSet;
            // 
            // major_TableTableAdapter
            // 
            this.major_TableTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.major_TableTableAdapter = this.major_TableTableAdapter;
            this.tableAdapterManager.UpdateOrder = ehab.mm.major_DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // major_TableBindingNavigator
            // 
            this.major_TableBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.major_TableBindingNavigator.BindingSource = this.major_TableBindingSource;
            this.major_TableBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.major_TableBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.major_TableBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.major_TableBindingNavigatorSaveItem});
            this.major_TableBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.major_TableBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.major_TableBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.major_TableBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.major_TableBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.major_TableBindingNavigator.Name = "major_TableBindingNavigator";
            this.major_TableBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.major_TableBindingNavigator.Size = new System.Drawing.Size(737, 25);
            this.major_TableBindingNavigator.TabIndex = 0;
            this.major_TableBindingNavigator.Text = "bindingNavigator1";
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
            // major_TableBindingNavigatorSaveItem
            // 
            this.major_TableBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.major_TableBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("major_TableBindingNavigatorSaveItem.Image")));
            this.major_TableBindingNavigatorSaveItem.Name = "major_TableBindingNavigatorSaveItem";
            this.major_TableBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 23);
            this.major_TableBindingNavigatorSaveItem.Text = "Save Data";
            this.major_TableBindingNavigatorSaveItem.Click += new System.EventHandler(this.major_TableBindingNavigatorSaveItem_Click);
            // 
            // major_TableDataGridView
            // 
            this.major_TableDataGridView.AutoGenerateColumns = false;
            this.major_TableDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.major_TableDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4});
            this.major_TableDataGridView.DataSource = this.major_TableBindingSource;
            this.major_TableDataGridView.Location = new System.Drawing.Point(61, 201);
            this.major_TableDataGridView.Name = "major_TableDataGridView";
            this.major_TableDataGridView.Size = new System.Drawing.Size(437, 220);
            this.major_TableDataGridView.TabIndex = 1;
            // 
            // major_idLabel
            // 
            major_idLabel.AutoSize = true;
            major_idLabel.Location = new System.Drawing.Point(203, 89);
            major_idLabel.Name = "major_idLabel";
            major_idLabel.Size = new System.Drawing.Size(70, 13);
            major_idLabel.TabIndex = 2;
            major_idLabel.Text = "رقم التخصص:";
            // 
            // major_idTextBox
            // 
            this.major_idTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.major_TableBindingSource, "major_id", true));
            this.major_idTextBox.Location = new System.Drawing.Point(280, 86);
            this.major_idTextBox.Name = "major_idTextBox";
            this.major_idTextBox.Size = new System.Drawing.Size(100, 20);
            this.major_idTextBox.TabIndex = 3;
            // 
            // major_nameLabel
            // 
            major_nameLabel.AutoSize = true;
            major_nameLabel.Location = new System.Drawing.Point(203, 115);
            major_nameLabel.Name = "major_nameLabel";
            major_nameLabel.Size = new System.Drawing.Size(75, 13);
            major_nameLabel.TabIndex = 4;
            major_nameLabel.Text = "اسم التخصص:";
            // 
            // major_nameTextBox
            // 
            this.major_nameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.major_TableBindingSource, "major_name", true));
            this.major_nameTextBox.Location = new System.Drawing.Point(280, 112);
            this.major_nameTextBox.Name = "major_nameTextBox";
            this.major_nameTextBox.Size = new System.Drawing.Size(100, 20);
            this.major_nameTextBox.TabIndex = 5;
            // 
            // name_teetchLabel
            // 
            name_teetchLabel.AutoSize = true;
            name_teetchLabel.Location = new System.Drawing.Point(203, 141);
            name_teetchLabel.Name = "name_teetchLabel";
            name_teetchLabel.Size = new System.Drawing.Size(67, 13);
            name_teetchLabel.TabIndex = 6;
            name_teetchLabel.Text = "اسم المعلم:";
            // 
            // name_teetchTextBox
            // 
            this.name_teetchTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.major_TableBindingSource, "name_teetch", true));
            this.name_teetchTextBox.Location = new System.Drawing.Point(280, 138);
            this.name_teetchTextBox.Name = "name_teetchTextBox";
            this.name_teetchTextBox.Size = new System.Drawing.Size(100, 20);
            this.name_teetchTextBox.TabIndex = 7;
            // 
            // almstahaLabel
            // 
            almstahaLabel.AutoSize = true;
            almstahaLabel.Location = new System.Drawing.Point(203, 167);
            almstahaLabel.Name = "almstahaLabel";
            almstahaLabel.Size = new System.Drawing.Size(55, 13);
            almstahaLabel.TabIndex = 8;
            almstahaLabel.Text = "المستوى:";
            // 
            // almstahaTextBox
            // 
            this.almstahaTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.major_TableBindingSource, "almstaha", true));
            this.almstahaTextBox.Location = new System.Drawing.Point(280, 164);
            this.almstahaTextBox.Name = "almstahaTextBox";
            this.almstahaTextBox.Size = new System.Drawing.Size(100, 20);
            this.almstahaTextBox.TabIndex = 9;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "major_id";
            this.dataGridViewTextBoxColumn1.HeaderText = "رقم التخصص";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "major_name";
            this.dataGridViewTextBoxColumn2.HeaderText = "اسم التخصص";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "name_teetch";
            this.dataGridViewTextBoxColumn3.HeaderText = "اسم المعلم";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "almstaha";
            this.dataGridViewTextBoxColumn4.HeaderText = "المستوى";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // major_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(737, 444);
            this.Controls.Add(major_idLabel);
            this.Controls.Add(this.major_idTextBox);
            this.Controls.Add(major_nameLabel);
            this.Controls.Add(this.major_nameTextBox);
            this.Controls.Add(name_teetchLabel);
            this.Controls.Add(this.name_teetchTextBox);
            this.Controls.Add(almstahaLabel);
            this.Controls.Add(this.almstahaTextBox);
            this.Controls.Add(this.major_TableDataGridView);
            this.Controls.Add(this.major_TableBindingNavigator);
            this.MinimizeBox = false;
            this.Name = "major_form";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "شاشة التخصصات";
            this.Load += new System.EventHandler(this.major_form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.major_DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.major_TableBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.major_TableBindingNavigator)).EndInit();
            this.major_TableBindingNavigator.ResumeLayout(false);
            this.major_TableBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.major_TableDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private major_DataSet major_DataSet;
        private System.Windows.Forms.BindingSource major_TableBindingSource;
        private major_DataSetTableAdapters.major_TableTableAdapter major_TableTableAdapter;
        private major_DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator major_TableBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton major_TableBindingNavigatorSaveItem;
        private System.Windows.Forms.DataGridView major_TableDataGridView;
        private System.Windows.Forms.TextBox major_idTextBox;
        private System.Windows.Forms.TextBox major_nameTextBox;
        private System.Windows.Forms.TextBox name_teetchTextBox;
        private System.Windows.Forms.TextBox almstahaTextBox;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    }
}