namespace FASTsocieties_Project_SMM
{
    partial class StudentEventsForm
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
            this.dgvEvents = new System.Windows.Forms.DataGridView();
            this.EventID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SocietyID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EventName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.eventDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.description = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.eventsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.fAST_SOCIETY_DATABASEDataSet1 = new FASTsocieties_Project_SMM.FAST_SOCIETY_DATABASEDataSet1();
            this.eventsTableAdapter = new FASTsocieties_Project_SMM.FAST_SOCIETY_DATABASEDataSet1TableAdapters.EventsTableAdapter();
            this.btnLoadevent = new System.Windows.Forms.Button();
            this.btnregister = new System.Windows.Forms.Button();
            this.btnRegisteredEvents = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.Back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.eventsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fAST_SOCIETY_DATABASEDataSet1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvEvents
            // 
            this.dgvEvents.AutoGenerateColumns = false;
            this.dgvEvents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEvents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.EventID,
            this.SocietyID,
            this.EventName,
            this.eventDate,
            this.description});
            this.dgvEvents.DataSource = this.eventsBindingSource;
            this.dgvEvents.Location = new System.Drawing.Point(116, 148);
            this.dgvEvents.Name = "dgvEvents";
            this.dgvEvents.RowHeadersWidth = 51;
            this.dgvEvents.RowTemplate.Height = 24;
            this.dgvEvents.Size = new System.Drawing.Size(584, 150);
            this.dgvEvents.TabIndex = 0;
            // 
            // EventID
            // 
            this.EventID.DataPropertyName = "EventID";
            this.EventID.HeaderText = "EventID";
            this.EventID.MinimumWidth = 6;
            this.EventID.Name = "EventID";
            this.EventID.ReadOnly = true;
            this.EventID.Width = 125;
            // 
            // SocietyID
            // 
            this.SocietyID.DataPropertyName = "SocietyID";
            this.SocietyID.HeaderText = "SocietyID";
            this.SocietyID.MinimumWidth = 6;
            this.SocietyID.Name = "SocietyID";
            this.SocietyID.Width = 125;
            // 
            // EventName
            // 
            this.EventName.DataPropertyName = "EventName";
            this.EventName.HeaderText = "EventName";
            this.EventName.MinimumWidth = 6;
            this.EventName.Name = "EventName";
            this.EventName.Width = 125;
            // 
            // eventDate
            // 
            this.eventDate.DataPropertyName = "EventDate";
            this.eventDate.HeaderText = "EventDate";
            this.eventDate.MinimumWidth = 6;
            this.eventDate.Name = "eventDate";
            this.eventDate.Width = 125;
            // 
            // description
            // 
            this.description.DataPropertyName = "Description";
            this.description.HeaderText = "Description";
            this.description.MinimumWidth = 6;
            this.description.Name = "description";
            this.description.Width = 125;
            // 
            // eventsBindingSource
            // 
            this.eventsBindingSource.DataMember = "Events";
            this.eventsBindingSource.DataSource = this.fAST_SOCIETY_DATABASEDataSet1;
            // 
            // fAST_SOCIETY_DATABASEDataSet1
            // 
            this.fAST_SOCIETY_DATABASEDataSet1.DataSetName = "FAST_SOCIETY_DATABASEDataSet1";
            this.fAST_SOCIETY_DATABASEDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // eventsTableAdapter
            // 
            this.eventsTableAdapter.ClearBeforeFill = true;
            // 
            // btnLoadevent
            // 
            this.btnLoadevent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnLoadevent.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadevent.Location = new System.Drawing.Point(83, 328);
            this.btnLoadevent.Name = "btnLoadevent";
            this.btnLoadevent.Size = new System.Drawing.Size(181, 98);
            this.btnLoadevent.TabIndex = 1;
            this.btnLoadevent.Text = "Load Events";
            this.btnLoadevent.UseVisualStyleBackColor = false;
            // 
            // btnregister
            // 
            this.btnregister.BackColor = System.Drawing.Color.Lime;
            this.btnregister.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnregister.Location = new System.Drawing.Point(285, 328);
            this.btnregister.Name = "btnregister";
            this.btnregister.Size = new System.Drawing.Size(181, 98);
            this.btnregister.TabIndex = 2;
            this.btnregister.Text = "Register in event";
            this.btnregister.UseVisualStyleBackColor = false;
            this.btnregister.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnRegisteredEvents
            // 
            this.btnRegisteredEvents.BackColor = System.Drawing.Color.Cyan;
            this.btnRegisteredEvents.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegisteredEvents.Location = new System.Drawing.Point(488, 328);
            this.btnRegisteredEvents.Name = "btnRegisteredEvents";
            this.btnRegisteredEvents.Size = new System.Drawing.Size(237, 98);
            this.btnRegisteredEvents.TabIndex = 3;
            this.btnRegisteredEvents.Text = "My Registered Events";
            this.btnRegisteredEvents.UseVisualStyleBackColor = false;
            this.btnRegisteredEvents.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(253, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(257, 51);
            this.label1.TabIndex = 4;
            this.label1.Text = "Join Events";
            // 
            // Back
            // 
            this.Back.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.Back.Location = new System.Drawing.Point(46, 40);
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(87, 31);
            this.Back.TabIndex = 5;
            this.Back.Text = "Back";
            this.Back.UseVisualStyleBackColor = false;
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // StudentEventsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Back);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnRegisteredEvents);
            this.Controls.Add(this.btnregister);
            this.Controls.Add(this.btnLoadevent);
            this.Controls.Add(this.dgvEvents);
            this.Name = "StudentEventsForm";
            this.Text = "StudentEventsForm";
            this.Load += new System.EventHandler(this.StudentEventsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEvents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.eventsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fAST_SOCIETY_DATABASEDataSet1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvEvents;
        private FAST_SOCIETY_DATABASEDataSet1 fAST_SOCIETY_DATABASEDataSet1;
        private System.Windows.Forms.BindingSource eventsBindingSource;
        private FAST_SOCIETY_DATABASEDataSet1TableAdapters.EventsTableAdapter eventsTableAdapter;
        private System.Windows.Forms.Button btnLoadevent;
        private System.Windows.Forms.Button btnregister;
        private System.Windows.Forms.DataGridViewTextBoxColumn EventID;
        private System.Windows.Forms.DataGridViewTextBoxColumn SocietyID;
        private System.Windows.Forms.DataGridViewTextBoxColumn EventName;
        private System.Windows.Forms.DataGridViewTextBoxColumn eventDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn description;
        private System.Windows.Forms.Button btnRegisteredEvents;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button Back;
    }
}