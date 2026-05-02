namespace FASTsocieties_Project_SMM
{
    partial class StudentDashboard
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
            this.btnsociety = new System.Windows.Forms.Button();
            this.btnEvents = new System.Windows.Forms.Button();
            this.btnMembership = new System.Windows.Forms.Button();
            this.btnCheckTasks = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnsociety
            // 
            this.btnsociety.BackColor = System.Drawing.Color.Red;
            this.btnsociety.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsociety.ForeColor = System.Drawing.Color.White;
            this.btnsociety.Location = new System.Drawing.Point(145, 161);
            this.btnsociety.Name = "btnsociety";
            this.btnsociety.Size = new System.Drawing.Size(151, 86);
            this.btnsociety.TabIndex = 0;
            this.btnsociety.Text = "Societies";
            this.btnsociety.UseVisualStyleBackColor = false;
            this.btnsociety.Click += new System.EventHandler(this.btnsociety_Click);
            // 
            // btnEvents
            // 
            this.btnEvents.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnEvents.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEvents.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnEvents.Location = new System.Drawing.Point(310, 161);
            this.btnEvents.Name = "btnEvents";
            this.btnEvents.Size = new System.Drawing.Size(153, 86);
            this.btnEvents.TabIndex = 1;
            this.btnEvents.Text = "Events";
            this.btnEvents.UseVisualStyleBackColor = false;
            this.btnEvents.Click += new System.EventHandler(this.btnEvents_Click);
            // 
            // btnMembership
            // 
            this.btnMembership.BackColor = System.Drawing.Color.Lime;
            this.btnMembership.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMembership.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnMembership.Location = new System.Drawing.Point(479, 161);
            this.btnMembership.Name = "btnMembership";
            this.btnMembership.Size = new System.Drawing.Size(193, 86);
            this.btnMembership.TabIndex = 2;
            this.btnMembership.Text = "Membership";
            this.btnMembership.UseVisualStyleBackColor = false;
            this.btnMembership.Click += new System.EventHandler(this.btnMembership_Click);
            // 
            // btnCheckTasks
            // 
            this.btnCheckTasks.BackColor = System.Drawing.Color.Cyan;
            this.btnCheckTasks.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheckTasks.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnCheckTasks.Location = new System.Drawing.Point(252, 291);
            this.btnCheckTasks.Name = "btnCheckTasks";
            this.btnCheckTasks.Size = new System.Drawing.Size(280, 73);
            this.btnCheckTasks.TabIndex = 3;
            this.btnCheckTasks.Text = "Check Assigned Tasks";
            this.btnCheckTasks.UseVisualStyleBackColor = false;
            this.btnCheckTasks.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(186, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(410, 51);
            this.label1.TabIndex = 4;
            this.label1.Text = "Student Dashboard";
            // 
            // StudentDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCheckTasks);
            this.Controls.Add(this.btnMembership);
            this.Controls.Add(this.btnEvents);
            this.Controls.Add(this.btnsociety);
            this.Name = "StudentDashboard";
            this.Text = "StudentDashboard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnsociety;
        private System.Windows.Forms.Button btnEvents;
        private System.Windows.Forms.Button btnMembership;
        private System.Windows.Forms.Button btnCheckTasks;
        private System.Windows.Forms.Label label1;
    }
}