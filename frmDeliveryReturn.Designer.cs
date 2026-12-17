namespace FoodHub_Management_System
{
    partial class frmDeliveryReturn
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbRider = new System.Windows.Forms.ComboBox();
            this.txtBike = new System.Windows.Forms.TextBox();
            this.txtShiftDate = new System.Windows.Forms.TextBox();
            this.txtStartMeter = new System.Windows.Forms.TextBox();
            this.txtEndMeter = new System.Windows.Forms.TextBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnCompleteReturn = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.dgvAssignment = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssignment)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select Rider:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Assigned Bike:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 70);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(67, 16);
            this.label3.TabIndex = 2;
            this.label3.Text = "Shift Date:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 95);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(129, 16);
            this.label4.TabIndex = 3;
            this.label4.Text = "Start Meter Reading:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 120);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(126, 16);
            this.label5.TabIndex = 4;
            this.label5.Text = "End Meter Reading:";
            // 
            // cmbRider
            // 
            this.cmbRider.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRider.FormattingEnabled = true;
            this.cmbRider.Location = new System.Drawing.Point(177, 11);
            this.cmbRider.Name = "cmbRider";
            this.cmbRider.Size = new System.Drawing.Size(121, 24);
            this.cmbRider.TabIndex = 5;
            // 
            // txtBike
            // 
            this.txtBike.Location = new System.Drawing.Point(177, 38);
            this.txtBike.Name = "txtBike";
            this.txtBike.Size = new System.Drawing.Size(100, 22);
            this.txtBike.TabIndex = 6;
            // 
            // txtShiftDate
            // 
            this.txtShiftDate.Location = new System.Drawing.Point(177, 64);
            this.txtShiftDate.Name = "txtShiftDate";
            this.txtShiftDate.Size = new System.Drawing.Size(100, 22);
            this.txtShiftDate.TabIndex = 7;
            // 
            // txtStartMeter
            // 
            this.txtStartMeter.Location = new System.Drawing.Point(177, 89);
            this.txtStartMeter.Name = "txtStartMeter";
            this.txtStartMeter.Size = new System.Drawing.Size(100, 22);
            this.txtStartMeter.TabIndex = 8;
            // 
            // txtEndMeter
            // 
            this.txtEndMeter.Location = new System.Drawing.Point(177, 114);
            this.txtEndMeter.Name = "txtEndMeter";
            this.txtEndMeter.Size = new System.Drawing.Size(100, 22);
            this.txtEndMeter.TabIndex = 9;
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(333, 12);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(137, 23);
            this.btnLoad.TabIndex = 10;
            this.btnLoad.Text = "Load Assignment";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnCompleteReturn
            // 
            this.btnCompleteReturn.Location = new System.Drawing.Point(23, 381);
            this.btnCompleteReturn.Name = "btnCompleteReturn";
            this.btnCompleteReturn.Size = new System.Drawing.Size(137, 23);
            this.btnCompleteReturn.TabIndex = 11;
            this.btnCompleteReturn.Text = "Complete Return";
            this.btnCompleteReturn.UseVisualStyleBackColor = true;
            this.btnCompleteReturn.Click += new System.EventHandler(this.btnCompleteReturn_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(476, 381);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 12;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // dgvAssignment
            // 
            this.dgvAssignment.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAssignment.Location = new System.Drawing.Point(23, 169);
            this.dgvAssignment.Name = "dgvAssignment";
            this.dgvAssignment.RowHeadersWidth = 51;
            this.dgvAssignment.RowTemplate.Height = 24;
            this.dgvAssignment.Size = new System.Drawing.Size(528, 150);
            this.dgvAssignment.TabIndex = 13;
            // 
            // frmDeliveryReturn
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(582, 433);
            this.Controls.Add(this.dgvAssignment);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnCompleteReturn);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.txtEndMeter);
            this.Controls.Add(this.txtStartMeter);
            this.Controls.Add(this.txtShiftDate);
            this.Controls.Add(this.txtBike);
            this.Controls.Add(this.cmbRider);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MinimizeBox = false;
            this.Name = "frmDeliveryReturn";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FoodHub - Delivery Return";
            this.Load += new System.EventHandler(this.frmDeliveryReturn_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssignment)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbRider;
        private System.Windows.Forms.TextBox txtBike;
        private System.Windows.Forms.TextBox txtShiftDate;
        private System.Windows.Forms.TextBox txtStartMeter;
        private System.Windows.Forms.TextBox txtEndMeter;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnCompleteReturn;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridView dgvAssignment;
    }
}