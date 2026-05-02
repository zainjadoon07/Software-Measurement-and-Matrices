namespace FASTsocieties_Project_SMM
{
    partial class AdminSocietyStatus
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
            this.societiesDataGridView = new System.Windows.Forms.DataGridView();
            this.SocietyID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SocietyName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.societiesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.fASTSOCIETYDATABASEDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.fAST_SOCIETY_DATABASEDataSet = new FASTsocieties_Project_SMM.FAST_SOCIETY_DATABASEDataSet();
            this.societiesTableAdapter = new FASTsocieties_Project_SMM.FAST_SOCIETY_DATABASEDataSetTableAdapters.SocietiesTableAdapter();
            this.btnApprove = new System.Windows.Forms.Button();
            this.btnReject = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.Back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.societiesDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.societiesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fASTSOCIETYDATABASEDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fAST_SOCIETY_DATABASEDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // societiesDataGridView
            // 
            this.societiesDataGridView.AutoGenerateColumns = false;
            this.societiesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.societiesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SocietyID,
            this.SocietyName,
            this.Description,
            this.Status});
            this.societiesDataGridView.DataSource = this.societiesBindingSource;
            this.societiesDataGridView.Location = new System.Drawing.Point(129, 152);
            this.societiesDataGridView.Name = "societiesDataGridView";
            this.societiesDataGridView.RowHeadersWidth = 51;
            this.societiesDataGridView.RowTemplate.Height = 24;
            this.societiesDataGridView.Size = new System.Drawing.Size(555, 150);
            this.societiesDataGridView.TabIndex = 0;
            // 
            // SocietyID
            // 
            this.SocietyID.DataPropertyName = "SocietyID";
            this.SocietyID.HeaderText = "SocietyID";
            this.SocietyID.MinimumWidth = 6;
            this.SocietyID.Name = "SocietyID";
            this.SocietyID.ReadOnly = true;
            this.SocietyID.Width = 125;
            // 
            // SocietyName
            // 
            this.SocietyName.DataPropertyName = "SocietyName";
            this.SocietyName.HeaderText = "SocietyName";
            this.SocietyName.MinimumWidth = 6;
            this.SocietyName.Name = "SocietyName";
            this.SocietyName.Width = 125;
            // 
            // Description
            // 
            this.Description.DataPropertyName = "Description";
            this.Description.HeaderText = "Description";
            this.Description.MinimumWidth = 6;
            this.Description.Name = "Description";
            this.Description.Width = 125;
            // 
            // Status
            // 
            this.Status.DataPropertyName = "Status";
            this.Status.HeaderText = "Status";
            this.Status.MinimumWidth = 6;
            this.Status.Name = "Status";
            this.Status.Width = 125;
            // 
            // societiesBindingSource
            // 
            this.societiesBindingSource.DataMember = "Societies";
            this.societiesBindingSource.DataSource = this.fASTSOCIETYDATABASEDataSetBindingSource;
            // 
            // fASTSOCIETYDATABASEDataSetBindingSource
            // 
            this.fASTSOCIETYDATABASEDataSetBindingSource.DataSource = this.fAST_SOCIETY_DATABASEDataSet;
            this.fASTSOCIETYDATABASEDataSetBindingSource.Position = 0;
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
            // btnApprove
            // 
            this.btnApprove.BackColor = System.Drawing.Color.Lime;
            this.btnApprove.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApprove.Location = new System.Drawing.Point(163, 339);
            this.btnApprove.Name = "btnApprove";
            this.btnApprove.Size = new System.Drawing.Size(193, 88);
            this.btnApprove.TabIndex = 1;
            this.btnApprove.Text = "Approve Society";
            this.btnApprove.UseVisualStyleBackColor = false;
            this.btnApprove.Click += new System.EventHandler(this.btnApprove_Click);
            // 
            // btnReject
            // 
            this.btnReject.BackColor = System.Drawing.Color.Red;
            this.btnReject.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReject.Location = new System.Drawing.Point(437, 339);
            this.btnReject.Name = "btnReject";
            this.btnReject.Size = new System.Drawing.Size(193, 88);
            this.btnReject.TabIndex = 2;
            this.btnReject.Text = "Reject Society";
            this.btnReject.UseVisualStyleBackColor = false;
            this.btnReject.Click += new System.EventHandler(this.btnReject_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(232, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(327, 51);
            this.label1.TabIndex = 3;
            this.label1.Text = "Access Control";
            // 
            // Back
            // 
            this.Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.Back.Location = new System.Drawing.Point(41, 29);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(87, 31);
            this.Back.TabIndex = 6;
            this.Back.Text = "Back";
            this.Back.UseVisualStyleBackColor = false;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // AdminSocietyStatus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnReject);
            this.Controls.Add(this.btnApprove);
            this.Controls.Add(this.societiesDataGridView);
            this.Name = "AdminSocietyStatus";
            this.Text = "AdminSocietyStatus";
            this.Load += new System.EventHandler(this.AdminSocietyStatus_Load);
            ((System.ComponentModel.ISupportInitialize)(this.societiesDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.societiesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fASTSOCIETYDATABASEDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fAST_SOCIETY_DATABASEDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView societiesDataGridView;
        private System.Windows.Forms.BindingSource fASTSOCIETYDATABASEDataSetBindingSource;
        private FAST_SOCIETY_DATABASEDataSet fAST_SOCIETY_DATABASEDataSet;
        private System.Windows.Forms.BindingSource societiesBindingSource;
        private FAST_SOCIETY_DATABASEDataSetTableAdapters.SocietiesTableAdapter societiesTableAdapter;
        private System.Windows.Forms.Button btnApprove;
        private System.Windows.Forms.Button btnReject;
        private System.Windows.Forms.DataGridViewTextBoxColumn SocietyID;
        private System.Windows.Forms.DataGridViewTextBoxColumn SocietyName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Description;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Back;
    }
}