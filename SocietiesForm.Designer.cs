namespace FASTsocieties_Project_SMM
{
    partial class SocietiesForm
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
            this.dgvSocieties = new System.Windows.Forms.DataGridView();
            this.societyID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SocietyName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.societiesBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.fAST_SOCIETY_DATABASEDataSet = new FASTsocieties_Project_SMM.FAST_SOCIETY_DATABASEDataSet();
            this.societiesTableAdapter = new FASTsocieties_Project_SMM.FAST_SOCIETY_DATABASEDataSetTableAdapters.SocietiesTableAdapter();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnJoin = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.Back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSocieties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.societiesBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fAST_SOCIETY_DATABASEDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvSocieties
            // 
            this.dgvSocieties.AutoGenerateColumns = false;
            this.dgvSocieties.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSocieties.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.societyID,
            this.SocietyName,
            this.Description,
            this.Status});
            this.dgvSocieties.DataSource = this.societiesBindingSource;
            this.dgvSocieties.Location = new System.Drawing.Point(123, 176);
            this.dgvSocieties.Name = "dgvSocieties";
            this.dgvSocieties.RowHeadersWidth = 51;
            this.dgvSocieties.RowTemplate.Height = 24;
            this.dgvSocieties.Size = new System.Drawing.Size(553, 150);
            this.dgvSocieties.TabIndex = 0;
            // 
            // societyID
            // 
            this.societyID.DataPropertyName = "SocietyID";
            this.societyID.HeaderText = "SocietyID";
            this.societyID.MinimumWidth = 6;
            this.societyID.Name = "societyID";
            this.societyID.ReadOnly = true;
            this.societyID.Width = 125;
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
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoad.Location = new System.Drawing.Point(156, 359);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(217, 65);
            this.btnLoad.TabIndex = 1;
            this.btnLoad.Text = "load Societies";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnJoin
            // 
            this.btnJoin.BackColor = System.Drawing.Color.Lime;
            this.btnJoin.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnJoin.Location = new System.Drawing.Point(420, 359);
            this.btnJoin.Name = "btnJoin";
            this.btnJoin.Size = new System.Drawing.Size(221, 65);
            this.btnJoin.TabIndex = 2;
            this.btnJoin.Text = "Join Society";
            this.btnJoin.UseVisualStyleBackColor = false;
            this.btnJoin.Click += new System.EventHandler(this.btnJoin_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(269, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(208, 51);
            this.label1.TabIndex = 3;
            this.label1.Text = "Societies";
            // 
            // Back
            // 
            this.Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.Back.Location = new System.Drawing.Point(37, 28);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(87, 31);
            this.Back.TabIndex = 4;
            this.Back.Text = "Back";
            this.Back.UseVisualStyleBackColor = false;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // SocietiesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnJoin);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.dgvSocieties);
            this.Name = "SocietiesForm";
            this.Text = "SocietiesForm";
            this.Load += new System.EventHandler(this.SocietiesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSocieties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.societiesBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fAST_SOCIETY_DATABASEDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvSocieties;
        private FAST_SOCIETY_DATABASEDataSet fAST_SOCIETY_DATABASEDataSet;
        private System.Windows.Forms.BindingSource societiesBindingSource;
        private FAST_SOCIETY_DATABASEDataSetTableAdapters.SocietiesTableAdapter societiesTableAdapter;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnJoin;
        private System.Windows.Forms.DataGridViewTextBoxColumn societyID;
        private System.Windows.Forms.DataGridViewTextBoxColumn SocietyName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Description;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Back;
    }
}