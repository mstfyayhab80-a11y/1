
namespace ehab.mm
{
    partial class student_form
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
            System.Windows.Forms.Label studentidLabel;
            System.Windows.Forms.Label studentnameLabel;
            System.Windows.Forms.Label aggLabel;
            System.Windows.Forms.Label haweiLabel;
            System.Windows.Forms.Label makaknozohLabel;
            System.Windows.Forms.Label address_idLabel;
            System.Windows.Forms.Label major_idLabel;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(student_form));
            this.student_TableBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.bindingNavigatorAddNewItem = new System.Windows.Forms.ToolStripButton();
            this.student_TableBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.student_DataSet = new ehab.mm.student_DataSet();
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
            this.student_TableBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.studentidTextBox = new System.Windows.Forms.TextBox();
            this.studentnameTextBox = new System.Windows.Forms.TextBox();
            this.aggTextBox = new System.Windows.Forms.TextBox();
            this.haweiTextBox = new System.Windows.Forms.TextBox();
            this.makaknozohTextBox = new System.Windows.Forms.TextBox();
            this.student_TableDataGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.addressTableBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.address_DataSet = new ehab.mm.address_DataSet();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.majorTableBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.major_DataSet = new ehab.mm.major_DataSet();
            this.student_TableTableAdapter = new ehab.mm.student_DataSetTableAdapters.student_TableTableAdapter();
            this.tableAdapterManager = new ehab.mm.student_DataSetTableAdapters.TableAdapterManager();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.address_TableTableAdapter = new ehab.mm.address_DataSetTableAdapters.address_TableTableAdapter();
            this.major_TableTableAdapter = new ehab.mm.major_DataSetTableAdapters.major_TableTableAdapter();
            this.up = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.x = new System.Windows.Forms.TextBox();
            studentidLabel = new System.Windows.Forms.Label();
            studentnameLabel = new System.Windows.Forms.Label();
            aggLabel = new System.Windows.Forms.Label();
            haweiLabel = new System.Windows.Forms.Label();
            makaknozohLabel = new System.Windows.Forms.Label();
            address_idLabel = new System.Windows.Forms.Label();
            major_idLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.student_TableBindingNavigator)).BeginInit();
            this.student_TableBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.student_TableBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.student_DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.student_TableDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.addressTableBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.address_DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.majorTableBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.major_DataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // studentidLabel
            // 
            studentidLabel.AutoSize = true;
            studentidLabel.Location = new System.Drawing.Point(12, 37);
            studentidLabel.Name = "studentidLabel";
            studentidLabel.Size = new System.Drawing.Size(61, 13);
            studentidLabel.TabIndex = 1;
            studentidLabel.Text = "رقم الطالب:";
            // 
            // studentnameLabel
            // 
            studentnameLabel.AutoSize = true;
            studentnameLabel.Location = new System.Drawing.Point(12, 63);
            studentnameLabel.Name = "studentnameLabel";
            studentnameLabel.Size = new System.Drawing.Size(66, 13);
            studentnameLabel.TabIndex = 3;
            studentnameLabel.Text = "اسم الطالب:";
            // 
            // aggLabel
            // 
            aggLabel.AutoSize = true;
            aggLabel.Location = new System.Drawing.Point(12, 89);
            aggLabel.Name = "aggLabel";
            aggLabel.Size = new System.Drawing.Size(35, 13);
            aggLabel.TabIndex = 5;
            aggLabel.Text = "العمر:";
            // 
            // haweiLabel
            // 
            haweiLabel.AutoSize = true;
            haweiLabel.Location = new System.Drawing.Point(12, 115);
            haweiLabel.Name = "haweiLabel";
            haweiLabel.Size = new System.Drawing.Size(57, 13);
            haweiLabel.TabIndex = 7;
            haweiLabel.Text = "رقم الهوية:";
            // 
            // makaknozohLabel
            // 
            makaknozohLabel.AutoSize = true;
            makaknozohLabel.Location = new System.Drawing.Point(12, 141);
            makaknozohLabel.Name = "makaknozohLabel";
            makaknozohLabel.Size = new System.Drawing.Size(63, 13);
            makaknozohLabel.TabIndex = 9;
            makaknozohLabel.Text = "مكان النزوح:";
            // 
            // address_idLabel
            // 
            address_idLabel.AutoSize = true;
            address_idLabel.Font = new System.Drawing.Font("Tahoma", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            address_idLabel.ForeColor = System.Drawing.SystemColors.Highlight;
            address_idLabel.Location = new System.Drawing.Point(12, 167);
            address_idLabel.Name = "address_idLabel";
            address_idLabel.Size = new System.Drawing.Size(47, 13);
            address_idLabel.TabIndex = 11;
            address_idLabel.Text = "العنوان:";
            address_idLabel.Click += new System.EventHandler(this.address_idLabel_Click);
            // 
            // major_idLabel
            // 
            major_idLabel.AutoSize = true;
            major_idLabel.Font = new System.Drawing.Font("Tahoma", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            major_idLabel.ForeColor = System.Drawing.SystemColors.HotTrack;
            major_idLabel.Location = new System.Drawing.Point(12, 193);
            major_idLabel.Name = "major_idLabel";
            major_idLabel.Size = new System.Drawing.Size(57, 13);
            major_idLabel.TabIndex = 13;
            major_idLabel.Text = "التخصص:";
            major_idLabel.Click += new System.EventHandler(this.major_idLabel_Click);
            // 
            // student_TableBindingNavigator
            // 
            this.student_TableBindingNavigator.AddNewItem = this.bindingNavigatorAddNewItem;
            this.student_TableBindingNavigator.BindingSource = this.student_TableBindingSource;
            this.student_TableBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.student_TableBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.student_TableBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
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
            this.student_TableBindingNavigatorSaveItem});
            this.student_TableBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.student_TableBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.student_TableBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.student_TableBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.student_TableBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.student_TableBindingNavigator.Name = "student_TableBindingNavigator";
            this.student_TableBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.student_TableBindingNavigator.Size = new System.Drawing.Size(921, 25);
            this.student_TableBindingNavigator.TabIndex = 0;
            this.student_TableBindingNavigator.Text = "bindingNavigator1";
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
            // student_TableBindingSource
            // 
            this.student_TableBindingSource.DataMember = "student_Table";
            this.student_TableBindingSource.DataSource = this.student_DataSet;
            // 
            // student_DataSet
            // 
            this.student_DataSet.DataSetName = "student_DataSet";
            this.student_DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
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
            // student_TableBindingNavigatorSaveItem
            // 
            this.student_TableBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.student_TableBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("student_TableBindingNavigatorSaveItem.Image")));
            this.student_TableBindingNavigatorSaveItem.Name = "student_TableBindingNavigatorSaveItem";
            this.student_TableBindingNavigatorSaveItem.Size = new System.Drawing.Size(23, 22);
            this.student_TableBindingNavigatorSaveItem.Text = "Save Data";
            this.student_TableBindingNavigatorSaveItem.Click += new System.EventHandler(this.student_TableBindingNavigatorSaveItem_Click);
            // 
            // studentidTextBox
            // 
            this.studentidTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.student_TableBindingSource, "studentid", true));
            this.studentidTextBox.Location = new System.Drawing.Point(92, 34);
            this.studentidTextBox.Name = "studentidTextBox";
            this.studentidTextBox.Size = new System.Drawing.Size(100, 20);
            this.studentidTextBox.TabIndex = 2;
            // 
            // studentnameTextBox
            // 
            this.studentnameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.student_TableBindingSource, "studentname", true));
            this.studentnameTextBox.Location = new System.Drawing.Point(92, 60);
            this.studentnameTextBox.Name = "studentnameTextBox";
            this.studentnameTextBox.Size = new System.Drawing.Size(100, 20);
            this.studentnameTextBox.TabIndex = 4;
            // 
            // aggTextBox
            // 
            this.aggTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.student_TableBindingSource, "agg", true));
            this.aggTextBox.Location = new System.Drawing.Point(92, 86);
            this.aggTextBox.Name = "aggTextBox";
            this.aggTextBox.Size = new System.Drawing.Size(100, 20);
            this.aggTextBox.TabIndex = 6;
            // 
            // haweiTextBox
            // 
            this.haweiTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.student_TableBindingSource, "hawei", true));
            this.haweiTextBox.Location = new System.Drawing.Point(92, 112);
            this.haweiTextBox.Name = "haweiTextBox";
            this.haweiTextBox.Size = new System.Drawing.Size(100, 20);
            this.haweiTextBox.TabIndex = 8;
            // 
            // makaknozohTextBox
            // 
            this.makaknozohTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.student_TableBindingSource, "makaknozoh", true));
            this.makaknozohTextBox.Location = new System.Drawing.Point(92, 138);
            this.makaknozohTextBox.Name = "makaknozohTextBox";
            this.makaknozohTextBox.Size = new System.Drawing.Size(100, 20);
            this.makaknozohTextBox.TabIndex = 10;
            // 
            // student_TableDataGridView
            // 
            this.student_TableDataGridView.AutoGenerateColumns = false;
            this.student_TableDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.student_TableDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5,
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7});
            this.student_TableDataGridView.DataSource = this.student_TableBindingSource;
            this.student_TableDataGridView.Location = new System.Drawing.Point(198, 122);
            this.student_TableDataGridView.Name = "student_TableDataGridView";
            this.student_TableDataGridView.Size = new System.Drawing.Size(723, 241);
            this.student_TableDataGridView.TabIndex = 15;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "studentid";
            this.dataGridViewTextBoxColumn1.HeaderText = "رقم الطالب";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "studentname";
            this.dataGridViewTextBoxColumn2.HeaderText = "اسم الطالب";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "agg";
            this.dataGridViewTextBoxColumn3.HeaderText = "العمر";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "hawei";
            this.dataGridViewTextBoxColumn4.HeaderText = "رقم الهوية";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.DataPropertyName = "makaknozoh";
            this.dataGridViewTextBoxColumn5.HeaderText = "مكان النزوح";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.DataPropertyName = "address_id";
            this.dataGridViewTextBoxColumn6.DataSource = this.addressTableBindingSource;
            this.dataGridViewTextBoxColumn6.DisplayMember = "address_name";
            this.dataGridViewTextBoxColumn6.HeaderText = "العنوان";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn6.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn6.ValueMember = "address_id";
            // 
            // addressTableBindingSource
            // 
            this.addressTableBindingSource.DataMember = "address_Table";
            this.addressTableBindingSource.DataSource = this.address_DataSet;
            // 
            // address_DataSet
            // 
            this.address_DataSet.DataSetName = "address_DataSet";
            this.address_DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.DataPropertyName = "major_id";
            this.dataGridViewTextBoxColumn7.DataSource = this.majorTableBindingSource;
            this.dataGridViewTextBoxColumn7.DisplayMember = "major_name";
            this.dataGridViewTextBoxColumn7.HeaderText = "التخصص";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            this.dataGridViewTextBoxColumn7.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridViewTextBoxColumn7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.dataGridViewTextBoxColumn7.ValueMember = "major_id";
            // 
            // majorTableBindingSource
            // 
            this.majorTableBindingSource.DataMember = "major_Table";
            this.majorTableBindingSource.DataSource = this.major_DataSet;
            // 
            // major_DataSet
            // 
            this.major_DataSet.DataSetName = "major_DataSet";
            this.major_DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // student_TableTableAdapter
            // 
            this.student_TableTableAdapter.ClearBeforeFill = true;
            // 
            // tableAdapterManager
            // 
            this.tableAdapterManager.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager.student_TableTableAdapter = this.student_TableTableAdapter;
            this.tableAdapterManager.UpdateOrder = ehab.mm.student_DataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // comboBox1
            // 
            this.comboBox1.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.student_TableBindingSource, "address_id", true));
            this.comboBox1.DataSource = this.addressTableBindingSource;
            this.comboBox1.DisplayMember = "address_name";
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(71, 164);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 16;
            this.comboBox1.ValueMember = "address_id";
            // 
            // comboBox2
            // 
            this.comboBox2.DataBindings.Add(new System.Windows.Forms.Binding("SelectedValue", this.student_TableBindingSource, "major_id", true));
            this.comboBox2.DataSource = this.majorTableBindingSource;
            this.comboBox2.DisplayMember = "major_name";
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(71, 193);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(121, 21);
            this.comboBox2.TabIndex = 17;
            this.comboBox2.ValueMember = "major_id";
            this.comboBox2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // address_TableTableAdapter
            // 
            this.address_TableTableAdapter.ClearBeforeFill = true;
            // 
            // major_TableTableAdapter
            // 
            this.major_TableTableAdapter.ClearBeforeFill = true;
            // 
            // up
            // 
            this.up.Location = new System.Drawing.Point(599, 60);
            this.up.Name = "up";
            this.up.Size = new System.Drawing.Size(75, 23);
            this.up.TabIndex = 18;
            this.up.Text = "تحديث البينات";
            this.up.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(402, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 13);
            this.label1.TabIndex = 19;
            this.label1.Text = "بحث باسم الطالب";
            // 
            // x
            // 
            this.x.Location = new System.Drawing.Point(322, 63);
            this.x.Name = "x";
            this.x.Size = new System.Drawing.Size(227, 20);
            this.x.TabIndex = 20;
            this.x.TextChanged += new System.EventHandler(this.x_TextChanged);
            // 
            // student_form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(921, 362);
            this.Controls.Add(this.x);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.up);
            this.Controls.Add(this.comboBox2);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.student_TableDataGridView);
            this.Controls.Add(studentidLabel);
            this.Controls.Add(this.studentidTextBox);
            this.Controls.Add(studentnameLabel);
            this.Controls.Add(this.studentnameTextBox);
            this.Controls.Add(aggLabel);
            this.Controls.Add(this.aggTextBox);
            this.Controls.Add(haweiLabel);
            this.Controls.Add(this.haweiTextBox);
            this.Controls.Add(makaknozohLabel);
            this.Controls.Add(this.makaknozohTextBox);
            this.Controls.Add(address_idLabel);
            this.Controls.Add(major_idLabel);
            this.Controls.Add(this.student_TableBindingNavigator);
            this.MinimizeBox = false;
            this.Name = "student_form";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "شاشة الطالب";
            this.Load += new System.EventHandler(this.student_form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.student_TableBindingNavigator)).EndInit();
            this.student_TableBindingNavigator.ResumeLayout(false);
            this.student_TableBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.student_TableBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.student_DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.student_TableDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.addressTableBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.address_DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.majorTableBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.major_DataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private student_DataSet student_DataSet;
        private System.Windows.Forms.BindingSource student_TableBindingSource;
        private student_DataSetTableAdapters.student_TableTableAdapter student_TableTableAdapter;
        private student_DataSetTableAdapters.TableAdapterManager tableAdapterManager;
        private System.Windows.Forms.BindingNavigator student_TableBindingNavigator;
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
        private System.Windows.Forms.ToolStripButton student_TableBindingNavigatorSaveItem;
        private System.Windows.Forms.TextBox studentidTextBox;
        private System.Windows.Forms.TextBox studentnameTextBox;
        private System.Windows.Forms.TextBox aggTextBox;
        private System.Windows.Forms.TextBox haweiTextBox;
        private System.Windows.Forms.TextBox makaknozohTextBox;
        private System.Windows.Forms.DataGridView student_TableDataGridView;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ComboBox comboBox2;
        private address_DataSet address_DataSet;
        private System.Windows.Forms.BindingSource addressTableBindingSource;
        private address_DataSetTableAdapters.address_TableTableAdapter address_TableTableAdapter;
        private major_DataSet major_DataSet;
        private System.Windows.Forms.BindingSource majorTableBindingSource;
        private major_DataSetTableAdapters.major_TableTableAdapter major_TableTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewComboBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.Button up;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox x;
    }
}

