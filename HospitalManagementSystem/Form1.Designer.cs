namespace HospitalManagementSystem;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblConnString;
    private System.Windows.Forms.TextBox txtConnectionString;
    private System.Windows.Forms.Button btnTestConnection;
    private System.Windows.Forms.Button btnTestCRUD;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.DataGridView dgvTest;
    private System.Windows.Forms.ListBox lstLog;
    private System.Windows.Forms.Label lblGridTitle;
    private System.Windows.Forms.Label lblLogTitle;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblConnString = new System.Windows.Forms.Label();
        this.txtConnectionString = new System.Windows.Forms.TextBox();
        this.btnTestConnection = new System.Windows.Forms.Button();
        this.btnTestCRUD = new System.Windows.Forms.Button();
        this.lblStatus = new System.Windows.Forms.Label();
        this.dgvTest = new System.Windows.Forms.DataGridView();
        this.lstLog = new System.Windows.Forms.ListBox();
        this.lblGridTitle = new System.Windows.Forms.Label();
        this.lblLogTitle = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)(this.dgvTest)).BeginInit();
        this.SuspendLayout();

        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 76, 120);
        this.lblTitle.Location = new System.Drawing.Point(20, 20);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(530, 30);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Hospital Management System - Phase 1 Verification";

        // 
        // lblConnString
        // 
        this.lblConnString.AutoSize = true;
        this.lblConnString.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lblConnString.Location = new System.Drawing.Point(20, 65);
        this.lblConnString.Name = "lblConnString";
        this.lblConnString.Size = new System.Drawing.Size(123, 19);
        this.lblConnString.TabIndex = 1;
        this.lblConnString.Text = "Connection String:";

        // 
        // txtConnectionString
        // 
        this.txtConnectionString.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.txtConnectionString.Location = new System.Drawing.Point(20, 90);
        this.txtConnectionString.Name = "txtConnectionString";
        this.txtConnectionString.Size = new System.Drawing.Size(840, 24);
        this.txtConnectionString.TabIndex = 2;

        // 
        // btnTestConnection
        // 
        this.btnTestConnection.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
        this.btnTestConnection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnTestConnection.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnTestConnection.ForeColor = System.Drawing.Color.White;
        this.btnTestConnection.Location = new System.Drawing.Point(20, 125);
        this.btnTestConnection.Name = "btnTestConnection";
        this.btnTestConnection.Size = new System.Drawing.Size(180, 35);
        this.btnTestConnection.TabIndex = 3;
        this.btnTestConnection.Text = "1. Test Connection";
        this.btnTestConnection.UseVisualStyleBackColor = false;
        this.btnTestConnection.Click += new System.EventHandler(this.btnTestConnection_Click);

        // 
        // btnTestCRUD
        // 
        this.btnTestCRUD.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
        this.btnTestCRUD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnTestCRUD.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnTestCRUD.ForeColor = System.Drawing.Color.White;
        this.btnTestCRUD.Location = new System.Drawing.Point(215, 125);
        this.btnTestCRUD.Name = "btnTestCRUD";
        this.btnTestCRUD.Size = new System.Drawing.Size(200, 35);
        this.btnTestCRUD.TabIndex = 4;
        this.btnTestCRUD.Text = "2. Run CRUD Operations";
        this.btnTestCRUD.UseVisualStyleBackColor = false;
        this.btnTestCRUD.Click += new System.EventHandler(this.btnTestCRUD_Click);

        // 
        // lblStatus
        // 
        this.lblStatus.AutoSize = true;
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblStatus.ForeColor = System.Drawing.Color.Gray;
        this.lblStatus.Location = new System.Drawing.Point(430, 133);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(171, 19);
        this.lblStatus.TabIndex = 5;
        this.lblStatus.Text = "Status: Ready to connect";

        // 
        // lblLogTitle
        // 
        this.lblLogTitle.AutoSize = true;
        this.lblLogTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblLogTitle.Location = new System.Drawing.Point(20, 175);
        this.lblLogTitle.Name = "lblLogTitle";
        this.lblLogTitle.Size = new System.Drawing.Size(126, 19);
        this.lblLogTitle.TabIndex = 6;
        this.lblLogTitle.Text = "Activity / Log Output:";

        // 
        // lstLog
        // 
        this.lstLog.Font = new System.Drawing.Font("Consolas", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.lstLog.FormattingEnabled = true;
        this.lstLog.ItemHeight = 15;
        this.lstLog.Location = new System.Drawing.Point(20, 200);
        this.lstLog.Name = "lstLog";
        this.lstLog.Size = new System.Drawing.Size(400, 289);
        this.lstLog.TabIndex = 7;

        // 
        // lblGridTitle
        // 
        this.lblGridTitle.AutoSize = true;
        this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblGridTitle.Location = new System.Drawing.Point(440, 175);
        this.lblGridTitle.Name = "lblGridTitle";
        this.lblGridTitle.Size = new System.Drawing.Size(148, 19);
        this.lblGridTitle.TabIndex = 8;
        this.lblGridTitle.Text = "Database Data Preview:";

        // 
        // dgvTest
        // 
        this.dgvTest.AllowUserToAddRows = false;
        this.dgvTest.AllowUserToDeleteRows = false;
        this.dgvTest.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvTest.BackgroundColor = System.Drawing.Color.White;
        this.dgvTest.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvTest.Location = new System.Drawing.Point(440, 200);
        this.dgvTest.Name = "dgvTest";
        this.dgvTest.ReadOnly = true;
        this.dgvTest.RowTemplate.Height = 25;
        this.dgvTest.Size = new System.Drawing.Size(420, 290);
        this.dgvTest.TabIndex = 9;

        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
        this.ClientSize = new System.Drawing.Size(884, 511);
        this.Controls.Add(this.dgvTest);
        this.Controls.Add(this.lblGridTitle);
        this.Controls.Add(this.lstLog);
        this.Controls.Add(this.lblLogTitle);
        this.Controls.Add(this.lblStatus);
        this.Controls.Add(this.btnTestCRUD);
        this.Controls.Add(this.btnTestConnection);
        this.Controls.Add(this.txtConnectionString);
        this.Controls.Add(this.lblConnString);
        this.Controls.Add(this.lblTitle);
        this.Name = "Form1";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Hospital Management System - Phase 1 Setup & Test";
        this.Load += new System.EventHandler(this.Form1_Load);
        ((System.ComponentModel.ISupportInitialize)(this.dgvTest)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion
}
