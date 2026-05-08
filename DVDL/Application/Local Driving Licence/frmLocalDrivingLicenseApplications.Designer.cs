//namespace DVDL
//{
//    partial class frmLocalDrivingLicenseApplications
//    {
//        /// <summary>
//        /// Required designer variable.
//        /// </summary>
//        private System.ComponentModel.IContainer components = null;

//        /// <summary>
//        /// Clean up any resources being used.
//        /// </summary>
//        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        /// <summary>
//        /// Required method for Designer support - do not modify
//        /// the contents of this method with the code editor.
//        /// </summary>
//        private void InitializeComponent()
//        {
//            this.components = new System.ComponentModel.Container();
//            this.txtFilterValue = new System.Windows.Forms.TextBox();
//            this.cbFilterBy = new System.Windows.Forms.ComboBox();
//            this.label2 = new System.Windows.Forms.Label();
//            this.lblRecordsCount = new System.Windows.Forms.Label();
//            this.dgvManageLocalLicens = new System.Windows.Forms.DataGridView();
//            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
//            this.showApplicationDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.editApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.deleteApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.cancelApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.sechduleStreetTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.sechduleWrittenTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.issueDrivingLicenseFirstTimeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.showLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.showPersonLicenseHistoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.label1 = new System.Windows.Forms.Label();
//            this.pictureBox1 = new System.Windows.Forms.PictureBox();
//            this.btnAdd = new System.Windows.Forms.Button();
//            this.btnClose = new System.Windows.Forms.Button();
//            this.picManagePeople = new System.Windows.Forms.PictureBox();
//            this.sechduleWrittenTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            this.sechduleStreetTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
//            ((System.ComponentModel.ISupportInitialize)(this.dgvManageLocalLicens)).BeginInit();
//            this.contextMenuStrip1.SuspendLayout();
//            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)(this.picManagePeople)).BeginInit();
//            this.SuspendLayout();
//            // 
//            // txtFilterValue
//            // 
//            this.txtFilterValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
//            this.txtFilterValue.Location = new System.Drawing.Point(332, 239);
//            this.txtFilterValue.Name = "txtFilterValue";
//            this.txtFilterValue.Size = new System.Drawing.Size(139, 26);
//            this.txtFilterValue.TabIndex = 17;
//            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
//            // 
//            // cbFilterBy
//            // 
//            this.cbFilterBy.FormattingEnabled = true;
//            this.cbFilterBy.Items.AddRange(new object[] {
//            "None",
//            "L.D.LAppID",
//            "Class Name",
//            "National No.",
//            "Full Name",
//            "Passed Test",
//            "Status"});
//            this.cbFilterBy.Location = new System.Drawing.Point(116, 239);
//            this.cbFilterBy.Name = "cbFilterBy";
//            this.cbFilterBy.Size = new System.Drawing.Size(184, 24);
//            this.cbFilterBy.TabIndex = 16;
//            // 
//            // label2
//            // 
//            this.label2.AutoSize = true;
//            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
//            this.label2.Location = new System.Drawing.Point(31, 239);
//            this.label2.Name = "label2";
//            this.label2.Size = new System.Drawing.Size(79, 20);
//            this.label2.TabIndex = 15;
//            this.label2.Text = "Find By:";
//            // 
//            // lblRecordsCount
//            // 
//            this.lblRecordsCount.AutoSize = true;
//            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
//            this.lblRecordsCount.Location = new System.Drawing.Point(31, 677);
//            this.lblRecordsCount.Name = "lblRecordsCount";
//            this.lblRecordsCount.Size = new System.Drawing.Size(29, 20);
//            this.lblRecordsCount.TabIndex = 12;
//            this.lblRecordsCount.Text = "??";
//            // 
//            // dgvManageLocalLicens
//            // 
//            this.dgvManageLocalLicens.AllowUserToAddRows = false;
//            this.dgvManageLocalLicens.AllowUserToDeleteRows = false;
//            this.dgvManageLocalLicens.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
//            this.dgvManageLocalLicens.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
//            this.dgvManageLocalLicens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
//            this.dgvManageLocalLicens.ContextMenuStrip = this.contextMenuStrip1;
//            this.dgvManageLocalLicens.GridColor = System.Drawing.SystemColors.ButtonHighlight;
//            this.dgvManageLocalLicens.Location = new System.Drawing.Point(35, 284);
//            this.dgvManageLocalLicens.MultiSelect = false;
//            this.dgvManageLocalLicens.Name = "dgvManageLocalLicens";
//            this.dgvManageLocalLicens.ReadOnly = true;
//            this.dgvManageLocalLicens.RowHeadersVisible = false;
//            this.dgvManageLocalLicens.RowHeadersWidth = 51;
//            this.dgvManageLocalLicens.RowTemplate.Height = 24;
//            this.dgvManageLocalLicens.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
//            this.dgvManageLocalLicens.Size = new System.Drawing.Size(1227, 368);
//            this.dgvManageLocalLicens.TabIndex = 11;
//            // 
//            // contextMenuStrip1
//            // 
//            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
//            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
//            this.showApplicationDetailsToolStripMenuItem,
//            this.editApplicationToolStripMenuItem,
//            this.deleteApplicationToolStripMenuItem,
//            this.cancelApplicationToolStripMenuItem,
//            this.sechduleStreetTestToolStripMenuItem,
//            this.issueDrivingLicenseFirstTimeToolStripMenuItem,
//            this.showLicenseToolStripMenuItem,
//            this.showPersonLicenseHistoryToolStripMenuItem});
//            this.contextMenuStrip1.Name = "contextMenuStrip1";
//            this.contextMenuStrip1.Size = new System.Drawing.Size(297, 240);
//            // 
//            // showApplicationDetailsToolStripMenuItem
//            // 
//            this.showApplicationDetailsToolStripMenuItem.Image = global::DVDL.Properties.Resources.PersonDetails_321;
//            this.showApplicationDetailsToolStripMenuItem.Name = "showApplicationDetailsToolStripMenuItem";
//            this.showApplicationDetailsToolStripMenuItem.Size = new System.Drawing.Size(296, 26);
//            this.showApplicationDetailsToolStripMenuItem.Text = "Show Application Details";
//            this.showApplicationDetailsToolStripMenuItem.Click += new System.EventHandler(this.showApplicationDetailsToolStripMenuItem_Click);
//            // 
//            // editApplicationToolStripMenuItem
//            // 
//            this.editApplicationToolStripMenuItem.Image = global::DVDL.Properties.Resources.edit_32;
//            this.editApplicationToolStripMenuItem.Name = "editApplicationToolStripMenuItem";
//            this.editApplicationToolStripMenuItem.Size = new System.Drawing.Size(296, 26);
//            this.editApplicationToolStripMenuItem.Text = "Edit Application ";
//            // 
//            // deleteApplicationToolStripMenuItem
//            // 
//            this.deleteApplicationToolStripMenuItem.Image = global::DVDL.Properties.Resources.Delete_32_2;
//            this.deleteApplicationToolStripMenuItem.Name = "deleteApplicationToolStripMenuItem";
//            this.deleteApplicationToolStripMenuItem.Size = new System.Drawing.Size(296, 26);
//            this.deleteApplicationToolStripMenuItem.Text = "Delete Application ";
//            // 
//            // cancelApplicationToolStripMenuItem
//            // 
//            this.cancelApplicationToolStripMenuItem.Image = global::DVDL.Properties.Resources.Delete_32;
//            this.cancelApplicationToolStripMenuItem.Name = "cancelApplicationToolStripMenuItem";
//            this.cancelApplicationToolStripMenuItem.Size = new System.Drawing.Size(296, 26);
//            this.cancelApplicationToolStripMenuItem.Text = "Cancel Application ";
//            // 
//            // sechduleStreetTestToolStripMenuItem
//            // 
//            this.sechduleStreetTestToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
//            this.sechduleWrittenTestToolStripMenuItem,
//            this.sechduleWrittenTestToolStripMenuItem,
//            this.sechduleStreetTestToolStripMenuItem});
//            this.sechduleStreetTestToolStripMenuItem.Image = global::DVDL.Properties.Resources.Schedule_Test_32;
//            this.sechduleStreetTestToolStripMenuItem.Name = "sechduleStreetTestToolStripMenuItem";
//            this.sechduleStreetTestToolStripMenuItem.Size = new System.Drawing.Size(296, 26);
//            this.sechduleStreetTestToolStripMenuItem.Text = "Sechdule Test";
//            // 
//            // sechduleWrittenTestToolStripMenuItem
//            // 
//            this.sechduleWrittenTestToolStripMenuItem.Image = global::DVDL.Properties.Resources.Vision_Test_32;
//            this.sechduleWrittenTestToolStripMenuItem.Name = "sechduleWrittenTestToolStripMenuItem";
//            this.sechduleWrittenTestToolStripMenuItem.Size = new System.Drawing.Size(235, 26);
//            this.sechduleWrittenTestToolStripMenuItem.Text = "Sechdule Vision Test";
//            // 
//            // issueDrivingLicenseFirstTimeToolStripMenuItem
//            // 
//            this.issueDrivingLicenseFirstTimeToolStripMenuItem.Image = global::DVDL.Properties.Resources.IssueDrivingLicense_32;
//            this.issueDrivingLicenseFirstTimeToolStripMenuItem.Name = "issueDrivingLicenseFirstTimeToolStripMenuItem";
//            this.issueDrivingLicenseFirstTimeToolStripMenuItem.Size = new System.Drawing.Size(296, 26);
//            this.issueDrivingLicenseFirstTimeToolStripMenuItem.Text = "Issue Driving License (First Time)";
//            // 
//            // showLicenseToolStripMenuItem
//            // 
//            this.showLicenseToolStripMenuItem.Image = global::DVDL.Properties.Resources.License_View_32;
//            this.showLicenseToolStripMenuItem.Name = "showLicenseToolStripMenuItem";
//            this.showLicenseToolStripMenuItem.Size = new System.Drawing.Size(296, 26);
//            this.showLicenseToolStripMenuItem.Text = "Show License";
//            // 
//            // showPersonLicenseHistoryToolStripMenuItem
//            // 
//            this.showPersonLicenseHistoryToolStripMenuItem.Image = global::DVDL.Properties.Resources.PersonLicenseHistory_32;
//            this.showPersonLicenseHistoryToolStripMenuItem.Name = "showPersonLicenseHistoryToolStripMenuItem";
//            this.showPersonLicenseHistoryToolStripMenuItem.Size = new System.Drawing.Size(296, 26);
//            this.showPersonLicenseHistoryToolStripMenuItem.Text = "Show Person License History";
//            // 
//            // label1
//            // 
//            this.label1.AutoSize = true;
//            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
//            this.label1.ForeColor = System.Drawing.Color.Crimson;
//            this.label1.Location = new System.Drawing.Point(463, 186);
//            this.label1.Name = "label1";
//            this.label1.Size = new System.Drawing.Size(409, 39);
//            this.label1.TabIndex = 10;
//            this.label1.Text = "Local Driving Applications";
//            // 
//            // pictureBox1
//            // 
//            this.pictureBox1.Image = global::DVDL.Properties.Resources.Local_32;
//            this.pictureBox1.Location = new System.Drawing.Point(733, 56);
//            this.pictureBox1.Name = "pictureBox1";
//            this.pictureBox1.Size = new System.Drawing.Size(50, 46);
//            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
//            this.pictureBox1.TabIndex = 18;
//            this.pictureBox1.TabStop = false;
//            // 
//            // btnAdd
//            // 
//            this.btnAdd.FlatAppearance.BorderColor = System.Drawing.Color.Black;
//            this.btnAdd.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Silver;
//            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
//            this.btnAdd.Image = global::DVDL.Properties.Resources.New_Application_64;
//            this.btnAdd.Location = new System.Drawing.Point(1181, 207);
//            this.btnAdd.Name = "btnAdd";
//            this.btnAdd.Size = new System.Drawing.Size(81, 71);
//            this.btnAdd.TabIndex = 14;
//            this.btnAdd.UseVisualStyleBackColor = true;
//            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
//            // 
//            // btnClose
//            // 
//            this.btnClose.Image = global::DVDL.Properties.Resources.Close_32;
//            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
//            this.btnClose.Location = new System.Drawing.Point(1133, 662);
//            this.btnClose.Name = "btnClose";
//            this.btnClose.Size = new System.Drawing.Size(129, 52);
//            this.btnClose.TabIndex = 13;
//            this.btnClose.Text = "Close";
//            this.btnClose.UseVisualStyleBackColor = true;
//            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
//            // 
//            // picManagePeople
//            // 
//            this.picManagePeople.Image = global::DVDL.Properties.Resources.Applications;
//            this.picManagePeople.Location = new System.Drawing.Point(561, 12);
//            this.picManagePeople.Name = "picManagePeople";
//            this.picManagePeople.Size = new System.Drawing.Size(195, 171);
//            this.picManagePeople.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
//            this.picManagePeople.TabIndex = 9;
//            this.picManagePeople.TabStop = false;
//            // 
//            // sechduleWrittenTestToolStripMenuItem
//            // 
//            this.sechduleWrittenTestToolStripMenuItem.Image = global::DVDL.Properties.Resources.Written_Test_32_Sechdule;
//            this.sechduleWrittenTestToolStripMenuItem.Name = "sechduleWrittenTestToolStripMenuItem";
//            this.sechduleWrittenTestToolStripMenuItem.Size = new System.Drawing.Size(235, 26);
//            this.sechduleWrittenTestToolStripMenuItem.Text = "Sechdule Written Test";
//            // 
//            // sechduleStreetTestToolStripMenuItem
//            // 
//            this.sechduleStreetTestToolStripMenuItem.Name = "sechduleStreetTestToolStripMenuItem";
//            this.sechduleStreetTestToolStripMenuItem.Size = new System.Drawing.Size(235, 26);
//            this.sechduleStreetTestToolStripMenuItem.Text = "Sechdule Street Test";
//            // 
//            // frmLocalDrivingLicenseApplications
//            // 
//            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.ClientSize = new System.Drawing.Size(1283, 727);
//            this.Controls.Add(this.pictureBox1);
//            this.Controls.Add(this.txtFilterValue);
//            this.Controls.Add(this.cbFilterBy);
//            this.Controls.Add(this.label2);
//            this.Controls.Add(this.btnAdd);
//            this.Controls.Add(this.btnClose);
//            this.Controls.Add(this.lblRecordsCount);
//            this.Controls.Add(this.dgvManageLocalLicens);
//            this.Controls.Add(this.label1);
//            this.Controls.Add(this.picManagePeople);
//            this.Name = "frmLocalDrivingLicenseApplications";
//            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
//            this.Text = "Local Driving Applications";
//            this.Load += new System.EventHandler(this.frmLocalDrivingLicenseApplications_Load);
//            ((System.ComponentModel.ISupportInitialize)(this.dgvManageLocalLicens)).EndInit();
//            this.contextMenuStrip1.ResumeLayout(false);
//            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
//            ((System.ComponentModel.ISupportInitialize)(this.picManagePeople)).EndInit();
//            this.ResumeLayout(false);
//            this.PerformLayout();

//        }

//        #endregion

//        private System.Windows.Forms.TextBox txtFilterValue;
//        private System.Windows.Forms.ComboBox cbFilterBy;
//        private System.Windows.Forms.Label label2;
//        private System.Windows.Forms.Button btnAdd;
//        private System.Windows.Forms.Button btnClose;
//        private System.Windows.Forms.Label lblRecordsCount;
//        private System.Windows.Forms.DataGridView dgvManageLocalLicens;
//        private System.Windows.Forms.Label label1;
//        private System.Windows.Forms.PictureBox picManagePeople;
//        private System.Windows.Forms.PictureBox pictureBox1;
//        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
//        private System.Windows.Forms.ToolStripMenuItem showApplicationDetailsToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem editApplicationToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem deleteApplicationToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem cancelApplicationToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem sechduleStreetTestToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem sechduleWrittenTestToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem issueDrivingLicenseFirstTimeToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem showLicenseToolStripMenuItem;
//        private System.Windows.Forms.ToolStripMenuItem showPersonLicenseHistoryToolStripMenuItem;
//    }
//}

namespace DVDL
{
    partial class frmLocalDrivingLicenseApplications
    {
        private System.ComponentModel.IContainer components = null;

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
            this.components = new System.ComponentModel.Container();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.dgvManageLocalLicens = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.showApplicationDetailsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cancelApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sechduleStreetTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sechduleWrittenTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scheduleVisionTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.scheduleStreetTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.issueDrivingLicenseFirstTimeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showLicenseToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.showPersonLicenseHistoryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.picManagePeople = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvManageLocalLicens)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picManagePeople)).BeginInit();
            this.SuspendLayout();
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtFilterValue.Location = new System.Drawing.Point(332, 239);
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.Size = new System.Drawing.Size(139, 26);
            this.txtFilterValue.TabIndex = 17;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            // 
            // cbFilterBy
            // 
            this.cbFilterBy.FormattingEnabled = true;
            this.cbFilterBy.Items.AddRange(new object[] {
            "None",
            "L.D.LAppID",
            "Class Name",
            "National No.",
            "Full Name",
            "Passed Test",
            "Status"});
            this.cbFilterBy.Location = new System.Drawing.Point(116, 239);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.Size = new System.Drawing.Size(184, 24);
            this.cbFilterBy.TabIndex = 16;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(31, 239);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(79, 20);
            this.label2.TabIndex = 15;
            this.label2.Text = "Find By:";
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblRecordsCount.Location = new System.Drawing.Point(31, 677);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(29, 20);
            this.lblRecordsCount.TabIndex = 12;
            this.lblRecordsCount.Text = "??";
            // 
            // dgvManageLocalLicens
            // 
            this.dgvManageLocalLicens.AllowUserToAddRows = false;
            this.dgvManageLocalLicens.AllowUserToDeleteRows = false;
            this.dgvManageLocalLicens.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvManageLocalLicens.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.dgvManageLocalLicens.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvManageLocalLicens.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvManageLocalLicens.GridColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvManageLocalLicens.Location = new System.Drawing.Point(35, 284);
            this.dgvManageLocalLicens.MultiSelect = false;
            this.dgvManageLocalLicens.Name = "dgvManageLocalLicens";
            this.dgvManageLocalLicens.ReadOnly = true;
            this.dgvManageLocalLicens.RowHeadersVisible = false;
            this.dgvManageLocalLicens.RowHeadersWidth = 51;
            this.dgvManageLocalLicens.RowTemplate.Height = 24;
            this.dgvManageLocalLicens.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvManageLocalLicens.Size = new System.Drawing.Size(1227, 368);
            this.dgvManageLocalLicens.TabIndex = 11;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showApplicationDetailsToolStripMenuItem,
            this.editApplicationToolStripMenuItem,
            this.deleteApplicationToolStripMenuItem,
            this.cancelApplicationToolStripMenuItem,
            this.sechduleStreetTestToolStripMenuItem,
            this.issueDrivingLicenseFirstTimeToolStripMenuItem,
            this.showLicenseToolStripMenuItem,
            this.showPersonLicenseHistoryToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(297, 240);
            this.contextMenuStrip1.Opening += new System.ComponentModel.CancelEventHandler(this.contextMenuStrip1_Opening);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.label1.ForeColor = System.Drawing.Color.Crimson;
            this.label1.Location = new System.Drawing.Point(463, 186);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(409, 39);
            this.label1.TabIndex = 10;
            this.label1.Text = "Local Driving Applications";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 50);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // btnAdd
            // 
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Image = global::DVDL.Properties.Resources.New_Application_64;
            this.btnAdd.Location = new System.Drawing.Point(1181, 207);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(81, 71);
            this.btnAdd.TabIndex = 14;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnClose
            // 
            this.btnClose.Image = global::DVDL.Properties.Resources.Close_32;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(1133, 662);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(129, 52);
            this.btnClose.TabIndex = 13;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // showApplicationDetailsToolStripMenuItem
            // 
            this.showApplicationDetailsToolStripMenuItem.Image = global::DVDL.Properties.Resources.PersonDetails_321;
            this.showApplicationDetailsToolStripMenuItem.Name = "showApplicationDetailsToolStripMenuItem";
            this.showApplicationDetailsToolStripMenuItem.Size = new System.Drawing.Size(296, 26);
            this.showApplicationDetailsToolStripMenuItem.Text = "Show Application Details";
            this.showApplicationDetailsToolStripMenuItem.Click += new System.EventHandler(this.showApplicationDetailsToolStripMenuItem_Click);
            // 
            // editApplicationToolStripMenuItem
            // 
            this.editApplicationToolStripMenuItem.Image = global::DVDL.Properties.Resources.edit_32;
            this.editApplicationToolStripMenuItem.Name = "editApplicationToolStripMenuItem";
            this.editApplicationToolStripMenuItem.Size = new System.Drawing.Size(296, 26);
            this.editApplicationToolStripMenuItem.Text = "Edit Application ";
            this.editApplicationToolStripMenuItem.Click += new System.EventHandler(this.editApplicationToolStripMenuItem_Click);
            // 
            // deleteApplicationToolStripMenuItem
            // 
            this.deleteApplicationToolStripMenuItem.Image = global::DVDL.Properties.Resources.Delete_32_2;
            this.deleteApplicationToolStripMenuItem.Name = "deleteApplicationToolStripMenuItem";
            this.deleteApplicationToolStripMenuItem.Size = new System.Drawing.Size(296, 26);
            this.deleteApplicationToolStripMenuItem.Text = "Delete Application ";
            this.deleteApplicationToolStripMenuItem.Click += new System.EventHandler(this.deleteApplicationToolStripMenuItem_Click);
            // 
            // cancelApplicationToolStripMenuItem
            // 
            this.cancelApplicationToolStripMenuItem.Image = global::DVDL.Properties.Resources.Delete_32;
            this.cancelApplicationToolStripMenuItem.Name = "cancelApplicationToolStripMenuItem";
            this.cancelApplicationToolStripMenuItem.Size = new System.Drawing.Size(296, 26);
            this.cancelApplicationToolStripMenuItem.Text = "Cancel Application";
            this.cancelApplicationToolStripMenuItem.Click += new System.EventHandler(this.cancelApplicationToolStripMenuItem_Click);
            // 
            // sechduleStreetTestToolStripMenuItem
            // 
            this.sechduleStreetTestToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sechduleWrittenTestToolStripMenuItem,
            this.scheduleVisionTestToolStripMenuItem,
            this.scheduleStreetTestToolStripMenuItem});
            this.sechduleStreetTestToolStripMenuItem.Image = global::DVDL.Properties.Resources.Schedule_Test_32;
            this.sechduleStreetTestToolStripMenuItem.Name = "sechduleStreetTestToolStripMenuItem";
            this.sechduleStreetTestToolStripMenuItem.Size = new System.Drawing.Size(296, 26);
            this.sechduleStreetTestToolStripMenuItem.Text = "Schedule Test";
            // 
            // sechduleWrittenTestToolStripMenuItem
            // 
            this.sechduleWrittenTestToolStripMenuItem.Image = global::DVDL.Properties.Resources.Written_Test_32_Sechdule;
            this.sechduleWrittenTestToolStripMenuItem.Name = "sechduleWrittenTestToolStripMenuItem";
            this.sechduleWrittenTestToolStripMenuItem.Size = new System.Drawing.Size(235, 26);
            this.sechduleWrittenTestToolStripMenuItem.Text = "Schedule Written Test";
            this.sechduleWrittenTestToolStripMenuItem.Click += new System.EventHandler(this.sechduleWrittenTestToolStripMenuItem_Click);
            // 
            // scheduleVisionTestToolStripMenuItem
            // 
            this.scheduleVisionTestToolStripMenuItem.Image = global::DVDL.Properties.Resources.Vision_Test_32;
            this.scheduleVisionTestToolStripMenuItem.Name = "scheduleVisionTestToolStripMenuItem";
            this.scheduleVisionTestToolStripMenuItem.Size = new System.Drawing.Size(235, 26);
            this.scheduleVisionTestToolStripMenuItem.Text = "Schedule Vision Test";
            this.scheduleVisionTestToolStripMenuItem.Click += new System.EventHandler(this.scheduleVisionTestToolStripMenuItem_Click);
            // 
            // scheduleStreetTestToolStripMenuItem
            // 
            this.scheduleStreetTestToolStripMenuItem.Image = global::DVDL.Properties.Resources.driving_test_512;
            this.scheduleStreetTestToolStripMenuItem.Name = "scheduleStreetTestToolStripMenuItem";
            this.scheduleStreetTestToolStripMenuItem.Size = new System.Drawing.Size(235, 26);
            this.scheduleStreetTestToolStripMenuItem.Text = "Schedule Street Test";
            this.scheduleStreetTestToolStripMenuItem.Click += new System.EventHandler(this.scheduleStreetTestToolStripMenuItem_Click);
            // 
            // issueDrivingLicenseFirstTimeToolStripMenuItem
            // 
            this.issueDrivingLicenseFirstTimeToolStripMenuItem.Image = global::DVDL.Properties.Resources.IssueDrivingLicense_32;
            this.issueDrivingLicenseFirstTimeToolStripMenuItem.Name = "issueDrivingLicenseFirstTimeToolStripMenuItem";
            this.issueDrivingLicenseFirstTimeToolStripMenuItem.Size = new System.Drawing.Size(296, 26);
            this.issueDrivingLicenseFirstTimeToolStripMenuItem.Text = "Issue Driving License (First Time)";
            this.issueDrivingLicenseFirstTimeToolStripMenuItem.Click += new System.EventHandler(this.issueDrivingLicenseFirstTimeToolStripMenuItem_Click);
            // 
            // showLicenseToolStripMenuItem
            // 
            this.showLicenseToolStripMenuItem.Image = global::DVDL.Properties.Resources.License_View_32;
            this.showLicenseToolStripMenuItem.Name = "showLicenseToolStripMenuItem";
            this.showLicenseToolStripMenuItem.Size = new System.Drawing.Size(296, 26);
            this.showLicenseToolStripMenuItem.Text = "Show License";
            this.showLicenseToolStripMenuItem.Click += new System.EventHandler(this.showLicenseToolStripMenuItem_Click);
            // 
            // showPersonLicenseHistoryToolStripMenuItem
            // 
            this.showPersonLicenseHistoryToolStripMenuItem.Image = global::DVDL.Properties.Resources.PersonLicenseHistory_32;
            this.showPersonLicenseHistoryToolStripMenuItem.Name = "showPersonLicenseHistoryToolStripMenuItem";
            this.showPersonLicenseHistoryToolStripMenuItem.Size = new System.Drawing.Size(296, 26);
            this.showPersonLicenseHistoryToolStripMenuItem.Text = "Show Person License History";
            // 
            // picManagePeople
            // 
            this.picManagePeople.Location = new System.Drawing.Point(0, 0);
            this.picManagePeople.Name = "picManagePeople";
            this.picManagePeople.Size = new System.Drawing.Size(100, 50);
            this.picManagePeople.TabIndex = 18;
            this.picManagePeople.TabStop = false;
            // 
            // frmLocalDrivingLicenseApplications
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1283, 727);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.txtFilterValue);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.dgvManageLocalLicens);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.picManagePeople);
            this.Name = "frmLocalDrivingLicenseApplications";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Local Driving Applications";
            this.Load += new System.EventHandler(this.frmLocalDrivingLicenseApplications_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvManageLocalLicens)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picManagePeople)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.DataGridView dgvManageLocalLicens;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox picManagePeople;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem showApplicationDetailsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editApplicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteApplicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cancelApplicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sechduleStreetTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sechduleWrittenTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem issueDrivingLicenseFirstTimeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showLicenseToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem showPersonLicenseHistoryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scheduleVisionTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem scheduleStreetTestToolStripMenuItem;
    }
}