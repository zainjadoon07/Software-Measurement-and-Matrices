namespace FASTsocieties_Project_SMM
{
    partial class AdminReportForm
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
            this.lblStudents = new System.Windows.Forms.Label();
            this.lblEvents = new System.Windows.Forms.Label();
            this.lblSocieties = new System.Windows.Forms.Label();
            this.lblTasks = new System.Windows.Forms.Label();
            this.dgvSocieties = new System.Windows.Forms.DataGridView();
            this.dgvEvents = new System.Windows.Forms.DataGridView();
            this.btnLoad = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.Back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSocieties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).BeginInit();
            this.SuspendLayout();
            // 
            // lblStudents
            // 
            this.lblStudents.AutoSize = true;
            this.lblStudents.Location = new System.Drawing.Point(118, 334);
            this.lblStudents.Name = "lblStudents";
            this.lblStudents.Size = new System.Drawing.Size(44, 16);
            this.lblStudents.TabIndex = 0;
            this.lblStudents.Text = "label1";
            // 
            // lblEvents
            // 
            this.lblEvents.AutoSize = true;
            this.lblEvents.Location = new System.Drawing.Point(118, 376);
            this.lblEvents.Name = "lblEvents";
            this.lblEvents.Size = new System.Drawing.Size(44, 16);
            this.lblEvents.TabIndex = 1;
            this.lblEvents.Text = "label1";
            // 
            // lblSocieties
            // 
            this.lblSocieties.AutoSize = true;
            this.lblSocieties.Location = new System.Drawing.Point(464, 334);
            this.lblSocieties.Name = "lblSocieties";
            this.lblSocieties.Size = new System.Drawing.Size(44, 16);
            this.lblSocieties.TabIndex = 2;
            this.lblSocieties.Text = "label1";
            // 
            // lblTasks
            // 
            this.lblTasks.AutoSize = true;
            this.lblTasks.Location = new System.Drawing.Point(464, 379);
            this.lblTasks.Name = "lblTasks";
            this.lblTasks.Size = new System.Drawing.Size(44, 16);
            this.lblTasks.TabIndex = 3;
            this.lblTasks.Text = "label1";
            // 
            // dgvSocieties
            // 
            this.dgvSocieties.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSocieties.Location = new System.Drawing.Point(77, 104);
            this.dgvSocieties.Name = "dgvSocieties";
            this.dgvSocieties.RowHeadersWidth = 51;
            this.dgvSocieties.RowTemplate.Height = 24;
            this.dgvSocieties.Size = new System.Drawing.Size(621, 100);
            this.dgvSocieties.TabIndex = 4;
            this.dgvSocieties.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSocieties_CellContentClick);
            // 
            // dgvEvents
            // 
            this.dgvEvents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEvents.Location = new System.Drawing.Point(77, 210);
            this.dgvEvents.Name = "dgvEvents";
            this.dgvEvents.RowHeadersWidth = 51;
            this.dgvEvents.RowTemplate.Height = 24;
            this.dgvEvents.Size = new System.Drawing.Size(621, 100);
            this.dgvEvents.TabIndex = 5;
            // 
            // btnLoad
            // 
            this.btnLoad.BackColor = System.Drawing.Color.Lime;
            this.btnLoad.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoad.Location = new System.Drawing.Point(580, 406);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(157, 42);
            this.btnLoad.TabIndex = 6;
            this.btnLoad.Text = "Load";
            this.btnLoad.UseVisualStyleBackColor = false;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(273, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(206, 51);
            this.label1.TabIndex = 7;
            this.label1.Text = "Analytics";
            // 
            // Back
            // 
            this.Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.Back.Location = new System.Drawing.Point(34, 30);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(87, 31);
            this.Back.TabIndex = 8;
            this.Back.Text = "Back";
            this.Back.UseVisualStyleBackColor = false;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // AdminReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Silver;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.dgvEvents);
            this.Controls.Add(this.dgvSocieties);
            this.Controls.Add(this.lblTasks);
            this.Controls.Add(this.lblSocieties);
            this.Controls.Add(this.lblEvents);
            this.Controls.Add(this.lblStudents);
            this.Name = "AdminReportForm";
            this.Text = "AdminReportForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvSocieties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStudents;
        private System.Windows.Forms.Label lblEvents;
        private System.Windows.Forms.Label lblSocieties;
        private System.Windows.Forms.Label lblTasks;
        private System.Windows.Forms.DataGridView dgvSocieties;
        private System.Windows.Forms.DataGridView dgvEvents;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Back;
    }
}