namespace FoodHub_Management_System
{
    partial class frmDashboard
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
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnNewOrder = new System.Windows.Forms.Button();
            this.btnRiderAssignment = new System.Windows.Forms.Button();
            this.btnDeliveryReturn = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvPendingOrders = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvMotorcycles = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvActiveRiders = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblUser = new System.Windows.Forms.Label();
            this.btnCustomerSearch = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingOrders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMotorcycles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveRiders)).BeginInit();
            this.SuspendLayout();
            // 
            // btnDashboard
            // 
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.Location = new System.Drawing.Point(20, 20);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(150, 40);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.UseVisualStyleBackColor = true;
            // 
            // btnNewOrder
            // 
            this.btnNewOrder.Location = new System.Drawing.Point(180, 20);
            this.btnNewOrder.Name = "btnNewOrder";
            this.btnNewOrder.Size = new System.Drawing.Size(150, 40);
            this.btnNewOrder.TabIndex = 1;
            this.btnNewOrder.Text = "New Order";
            this.btnNewOrder.UseVisualStyleBackColor = true;
            this.btnNewOrder.Click += new System.EventHandler(this.btnNewOrder_Click);
            // 
            // btnRiderAssignment
            // 
            this.btnRiderAssignment.Location = new System.Drawing.Point(340, 20);
            this.btnRiderAssignment.Name = "btnRiderAssignment";
            this.btnRiderAssignment.Size = new System.Drawing.Size(150, 40);
            this.btnRiderAssignment.TabIndex = 2;
            this.btnRiderAssignment.Text = "Rider Assignment";
            this.btnRiderAssignment.UseVisualStyleBackColor = true;
            this.btnRiderAssignment.Click += new System.EventHandler(this.btnRiderAssignment_Click);
            // 
            // btnDeliveryReturn
            // 
            this.btnDeliveryReturn.Location = new System.Drawing.Point(500, 20);
            this.btnDeliveryReturn.Name = "btnDeliveryReturn";
            this.btnDeliveryReturn.Size = new System.Drawing.Size(150, 40);
            this.btnDeliveryReturn.TabIndex = 3;
            this.btnDeliveryReturn.Text = "Delivery Return";
            this.btnDeliveryReturn.UseVisualStyleBackColor = true;
            this.btnDeliveryReturn.Click += new System.EventHandler(this.btnDeliveryReturn_Click);
            // 
            // btnReports
            // 
            this.btnReports.Location = new System.Drawing.Point(812, 20);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(93, 40);
            this.btnReports.TabIndex = 4;
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(1050, 20);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(100, 40);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(20, 80);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(163, 25);
            this.label1.TabIndex = 6;
            this.label1.Text = "Pending Orders";
            // 
            // dgvPendingOrders
            // 
            this.dgvPendingOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPendingOrders.Location = new System.Drawing.Point(20, 110);
            this.dgvPendingOrders.Name = "dgvPendingOrders";
            this.dgvPendingOrders.RowHeadersWidth = 51;
            this.dgvPendingOrders.RowTemplate.Height = 24;
            this.dgvPendingOrders.Size = new System.Drawing.Size(550, 200);
            this.dgvPendingOrders.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(620, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(223, 25);
            this.label2.TabIndex = 8;
            this.label2.Text = "Available Motorcycles";
            // 
            // dgvMotorcycles
            // 
            this.dgvMotorcycles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMotorcycles.Location = new System.Drawing.Point(620, 110);
            this.dgvMotorcycles.Name = "dgvMotorcycles";
            this.dgvMotorcycles.RowHeadersWidth = 51;
            this.dgvMotorcycles.RowTemplate.Height = 24;
            this.dgvMotorcycles.Size = new System.Drawing.Size(530, 200);
            this.dgvMotorcycles.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(20, 330);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(139, 25);
            this.label3.TabIndex = 10;
            this.label3.Text = "Active Riders";
            // 
            // dgvActiveRiders
            // 
            this.dgvActiveRiders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActiveRiders.Location = new System.Drawing.Point(20, 360);
            this.dgvActiveRiders.Name = "dgvActiveRiders";
            this.dgvActiveRiders.RowHeadersWidth = 51;
            this.dgvActiveRiders.RowTemplate.Height = 24;
            this.dgvActiveRiders.Size = new System.Drawing.Size(550, 200);
            this.dgvActiveRiders.TabIndex = 11;
            // 
            // btnRefresh
            // 
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.WaitCursor;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
            this.btnRefresh.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI Emoji", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Location = new System.Drawing.Point(992, 9);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(50, 51);
            this.btnRefresh.TabIndex = 12;
            this.btnRefresh.Text = "🔄";
            this.btnRefresh.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.btnRefresh.UseMnemonic = false;
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.UseWaitCursor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUser.Location = new System.Drawing.Point(998, -1);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(152, 18);
            this.lblUser.TabIndex = 13;
            this.lblUser.Text = "User : FoodHub_Staff";
            this.lblUser.Click += new System.EventHandler(this.lblUser_Click);
            // 
            // btnCustomerSearch
            // 
            this.btnCustomerSearch.Location = new System.Drawing.Point(656, 20);
            this.btnCustomerSearch.Name = "btnCustomerSearch";
            this.btnCustomerSearch.Size = new System.Drawing.Size(150, 40);
            this.btnCustomerSearch.TabIndex = 14;
            this.btnCustomerSearch.Text = "Customer Search";
            this.btnCustomerSearch.UseVisualStyleBackColor = true;
            this.btnCustomerSearch.Click += new System.EventHandler(this.btnCustomerSearch_Click);
            // 
            // frmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.ClientSize = new System.Drawing.Size(1182, 653);
            this.Controls.Add(this.btnCustomerSearch);
            this.Controls.Add(this.lblUser);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.dgvActiveRiders);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvMotorcycles);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvPendingOrders);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.btnDeliveryReturn);
            this.Controls.Add(this.btnRiderAssignment);
            this.Controls.Add(this.btnNewOrder);
            this.Controls.Add(this.btnDashboard);
            this.Name = "frmDashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FoodHub Dashboard";
            this.Load += new System.EventHandler(this.frmDashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPendingOrders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMotorcycles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveRiders)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnNewOrder;
        private System.Windows.Forms.Button btnRiderAssignment;
        private System.Windows.Forms.Button btnDeliveryReturn;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvPendingOrders;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvMotorcycles;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvActiveRiders;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Button btnCustomerSearch;
    }
}