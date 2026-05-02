namespace FASTsocieties_Project_SMM
{
    partial class CheckStatusHeadSociety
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.societyIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.societyNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descriptionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.societiesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.fAST_SOCIETY_DATABASEDataSet = new FASTsocieties_Project_SMM.FAST_SOCIETY_DATABASEDataSet();
            this.societiesTableAdapter = new FASTsocieties_Project_SMM.FAST_SOCIETY_DATABASEDataSetTableAdapters.SocietiesTableAdapter();
            this.label1 = new System.Windows.Forms.Label();
            this.Back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.societiesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fAST_SOCIETY_DATABASEDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.societyIDDataGridViewTextBoxColumn,
            this.societyNameDataGridViewTextBoxColumn,
            this.descriptionDataGridViewTextBoxColumn,
            this.statusDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.societiesBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(128, 157);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(531, 163);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // societyIDDataGridViewTextBoxColumn
            // 
            this.societyIDDataGridViewTextBoxColumn.DataPropertyName = "SocietyID";
            this.societyIDDataGridViewTextBoxColumn.HeaderText = "SocietyID";
            this.societyIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.societyIDDataGridViewTextBoxColumn.Name = "societyIDDataGridViewTextBoxColumn";
            this.societyIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.societyIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // societyNameDataGridViewTextBoxColumn
            // 
            this.societyNameDataGridViewTextBoxColumn.DataPropertyName = "SocietyName";
            this.societyNameDataGridViewTextBoxColumn.HeaderText = "SocietyName";
            this.societyNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.societyNameDataGridViewTextBoxColumn.Name = "societyNameDataGridViewTextBoxColumn";
            this.societyNameDataGridViewTextBoxColumn.ReadOnly = true;
            this.societyNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // descriptionDataGridViewTextBoxColumn
            // 
            this.descriptionDataGridViewTextBoxColumn.DataPropertyName = "Description";
            this.descriptionDataGridViewTextBoxColumn.HeaderText = "Description";
            this.descriptionDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.descriptionDataGridViewTextBoxColumn.Name = "descriptionDataGridViewTextBoxColumn";
            this.descriptionDataGridViewTextBoxColumn.ReadOnly = true;
            this.descriptionDataGridViewTextBoxColumn.Width = 125;
            // 
            // statusDataGridViewTextBoxColumn
            // 
            this.statusDataGridViewTextBoxColumn.DataPropertyName = "Status";
            this.statusDataGridViewTextBoxColumn.HeaderText = "Status";
            this.statusDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.statusDataGridViewTextBoxColumn.Name = "statusDataGridViewTextBoxColumn";
            this.statusDataGridViewTextBoxColumn.ReadOnly = true;
            this.statusDataGridViewTextBoxColumn.Width = 125;
            // 
            // societiesBindingSource
            // 
            this.societiesBindingSource.DataMember = "Societies";
            this.societiesBindingSource.DataSource = this.fAST_SOCIETY_DATABASEDataSet;
            // 
            // fAST_SOCIETY_DATABASEDataSet
            // 
            this.fAST_SOCIETY_DATABASEDataSet.DataSetName = "FAST_SOCIETY_DATABASEDataSet";
            this.fAST_SOCIETY_DATABASEDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // societiesTableAdapter
            // 
            this.societiesTableAdapter.ClearBeforeFill = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(137, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(504, 51);
            this.label1.TabIndex = 3;
            this.label1.Text = "Society Approval Status";
            // 
            // Back
            // 
            this.Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.Back.Location = new System.Drawing.Point(28, 12);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(87, 31);
            this.Back.TabIndex = 6;
            this.Back.Text = "Back";
            this.Back.UseVisualStyleBackColor = false;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // CheckStatusHeadSociety
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Name = "CheckStatusHeadSociety";
            this.Text = "CheckStatusHeadSociety";
            this.Load += new System.EventHandler(this.CheckStatusHeadSociety_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.societiesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fAST_SOCIETY_DATABASEDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private FAST_SOCIETY_DATABASEDataSet fAST_SOCIETY_DATABASEDataSet;
        private System.Windows.Forms.BindingSource societiesBindingSource;
        private FAST_SOCIETY_DATABASEDataSetTableAdapters.SocietiesTableAdapter societiesTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn societyIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn societyNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn descriptionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statusDataGridViewTextBoxColumn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Back;
    }
}