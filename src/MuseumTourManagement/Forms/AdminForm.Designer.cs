namespace MuseumTourManagement.Forms
{
    partial class AdminForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminForm));
            tabAdmin = new TabControl();
            tabTours = new TabPage();
            lblCardTitleDetails = new Label();
            btnBack = new Button();
            btnCancelTour = new Button();
            btnClear = new Button();
            btnUpdate = new Button();
            btnRemove = new Button();
            btnAdd = new Button();
            chkStepFree = new CheckBox();
            nudPrice = new NumericUpDown();
            nudCapacity = new NumericUpDown();
            cboGuide = new ComboBox();
            nudDuration = new NumericUpDown();
            dtpStart = new DateTimePicker();
            txtStatus = new TextBox();
            txtLanguage = new TextBox();
            txtTheme = new TextBox();
            txtTitle = new TextBox();
            txtTourId = new TextBox();
            lblStatus = new Label();
            lblPrice = new Label();
            lblBooked = new Label();
            lblCapacity = new Label();
            lblGuide = new Label();
            lblDuration = new Label();
            lblStart = new Label();
            lblLanguage = new Label();
            lblTheme = new Label();
            lblTitle = new Label();
            lblTourId = new Label();
            dgvTours = new DataGridView();
            lblCardTitleAllTours = new Label();
            pnlLogin = new Panel();
            pnlCardLogin = new Panel();
            btnLoginBack = new Button();
            btnLogin = new Button();
            txtPassword = new TextBox();
            lblPassword = new Label();
            lblLoginInfo = new Label();
            lblCardTitleLogin = new Label();
            picStaff = new PictureBox();
            pnlHeader = new Panel();
            lblSubheading = new Label();
            lblHeading = new Label();
            pnlDivider = new Panel();
            tabAdmin.SuspendLayout();
            tabTours.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCapacity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudDuration).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTours).BeginInit();
            pnlLogin.SuspendLayout();
            pnlCardLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picStaff).BeginInit();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            // 
            // tabAdmin
            // 
            tabAdmin.Controls.Add(tabTours);
            tabAdmin.Location = new Point(12, 92);
            tabAdmin.Name = "tabAdmin";
            tabAdmin.SelectedIndex = 0;
            tabAdmin.Size = new Size(960, 575);
            tabAdmin.TabIndex = 0;
            // 
            // tabTours
            // 
            tabTours.Controls.Add(pnlDivider);
            tabTours.Controls.Add(lblCardTitleDetails);
            tabTours.Controls.Add(btnBack);
            tabTours.Controls.Add(btnCancelTour);
            tabTours.Controls.Add(btnClear);
            tabTours.Controls.Add(btnUpdate);
            tabTours.Controls.Add(btnRemove);
            tabTours.Controls.Add(btnAdd);
            tabTours.Controls.Add(chkStepFree);
            tabTours.Controls.Add(nudPrice);
            tabTours.Controls.Add(nudCapacity);
            tabTours.Controls.Add(cboGuide);
            tabTours.Controls.Add(nudDuration);
            tabTours.Controls.Add(dtpStart);
            tabTours.Controls.Add(txtStatus);
            tabTours.Controls.Add(txtLanguage);
            tabTours.Controls.Add(txtTheme);
            tabTours.Controls.Add(txtTitle);
            tabTours.Controls.Add(txtTourId);
            tabTours.Controls.Add(lblStatus);
            tabTours.Controls.Add(lblPrice);
            tabTours.Controls.Add(lblBooked);
            tabTours.Controls.Add(lblCapacity);
            tabTours.Controls.Add(lblGuide);
            tabTours.Controls.Add(lblDuration);
            tabTours.Controls.Add(lblStart);
            tabTours.Controls.Add(lblLanguage);
            tabTours.Controls.Add(lblTheme);
            tabTours.Controls.Add(lblTitle);
            tabTours.Controls.Add(lblTourId);
            tabTours.Controls.Add(dgvTours);
            tabTours.Controls.Add(lblCardTitleAllTours);
            tabTours.Location = new Point(4, 29);
            tabTours.Name = "tabTours";
            tabTours.Padding = new Padding(3);
            tabTours.Size = new Size(952, 542);
            tabTours.TabIndex = 0;
            tabTours.Text = "Tours";
            tabTours.UseVisualStyleBackColor = true;
            // 
            // lblCardTitleDetails
            // 
            lblCardTitleDetails.AutoSize = true;
            lblCardTitleDetails.Location = new Point(560, 8);
            lblCardTitleDetails.Name = "lblCardTitleDetails";
            lblCardTitleDetails.Size = new Size(86, 20);
            lblCardTitleDetails.TabIndex = 29;
            lblCardTitleDetails.Text = "Tour details";
            // 
            // btnBack
            // 
            btnBack.Location = new Point(355, 455);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 30);
            btnBack.TabIndex = 3;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // btnCancelTour
            // 
            btnCancelTour.Location = new Point(185, 400);
            btnCancelTour.Name = "btnCancelTour";
            btnCancelTour.Size = new Size(100, 30);
            btnCancelTour.TabIndex = 28;
            btnCancelTour.Text = "Cancel tour";
            btnCancelTour.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(355, 400);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 30);
            btnClear.TabIndex = 2;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(15, 455);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 30);
            btnUpdate.TabIndex = 27;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(185, 455);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(100, 30);
            btnRemove.TabIndex = 1;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(15, 400);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 30);
            btnAdd.TabIndex = 26;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // chkStepFree
            // 
            chkStepFree.AutoSize = true;
            chkStepFree.Location = new Point(700, 405);
            chkStepFree.Name = "chkStepFree";
            chkStepFree.Size = new Size(139, 24);
            chkStepFree.TabIndex = 25;
            chkStepFree.Text = "Step-free access";
            chkStepFree.UseVisualStyleBackColor = true;
            // 
            // nudPrice
            // 
            nudPrice.DecimalPlaces = 2;
            nudPrice.Increment = new decimal(new int[] { 50, 0, 0, 131072 });
            nudPrice.Location = new Point(700, 325);
            nudPrice.Maximum = new decimal(new int[] { 999999, 0, 0, 131072 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(150, 27);
            nudPrice.TabIndex = 24;
            nudPrice.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // nudCapacity
            // 
            nudCapacity.Location = new Point(700, 285);
            nudCapacity.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudCapacity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudCapacity.Name = "nudCapacity";
            nudCapacity.Size = new Size(150, 27);
            nudCapacity.TabIndex = 22;
            nudCapacity.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // cboGuide
            // 
            cboGuide.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGuide.FormattingEnabled = true;
            cboGuide.Location = new Point(700, 365);
            cboGuide.Name = "cboGuide";
            cboGuide.Size = new Size(250, 28);
            cboGuide.TabIndex = 21;
            // 
            // nudDuration
            // 
            nudDuration.Location = new Point(700, 245);
            nudDuration.Maximum = new decimal(new int[] { 1440, 0, 0, 0 });
            nudDuration.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudDuration.Name = "nudDuration";
            nudDuration.Size = new Size(150, 27);
            nudDuration.TabIndex = 20;
            nudDuration.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // dtpStart
            // 
            dtpStart.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpStart.Format = DateTimePickerFormat.Custom;
            dtpStart.Location = new Point(700, 205);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(250, 27);
            dtpStart.TabIndex = 19;
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(700, 445);
            txtStatus.Name = "txtStatus";
            txtStatus.ReadOnly = true;
            txtStatus.Size = new Size(120, 27);
            txtStatus.TabIndex = 18;
            txtStatus.TabStop = false;
            // 
            // txtLanguage
            // 
            txtLanguage.Location = new Point(700, 165);
            txtLanguage.MaxLength = 30;
            txtLanguage.Name = "txtLanguage";
            txtLanguage.Size = new Size(250, 27);
            txtLanguage.TabIndex = 17;
            // 
            // txtTheme
            // 
            txtTheme.Location = new Point(700, 125);
            txtTheme.MaxLength = 50;
            txtTheme.Name = "txtTheme";
            txtTheme.Size = new Size(250, 27);
            txtTheme.TabIndex = 16;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(700, 85);
            txtTitle.MaxLength = 100;
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(250, 27);
            txtTitle.TabIndex = 15;
            // 
            // txtTourId
            // 
            txtTourId.Location = new Point(700, 45);
            txtTourId.Name = "txtTourId";
            txtTourId.ReadOnly = true;
            txtTourId.Size = new Size(120, 27);
            txtTourId.TabIndex = 14;
            txtTourId.TabStop = false;
            // 
            // lblStatus
            // 
            lblStatus.Location = new Point(560, 445);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(130, 23);
            lblStatus.TabIndex = 13;
            lblStatus.Text = "Status:";
            lblStatus.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblPrice
            // 
            lblPrice.Location = new Point(560, 325);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(130, 23);
            lblPrice.TabIndex = 11;
            lblPrice.Text = "Price (£):";
            lblPrice.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblBooked
            // 
            lblBooked.AutoSize = true;
            lblBooked.Location = new Point(856, 288);
            lblBooked.Name = "lblBooked";
            lblBooked.Size = new Size(75, 20);
            lblBooked.TabIndex = 10;
            lblBooked.Text = "Booked: 0";
            // 
            // lblCapacity
            // 
            lblCapacity.Location = new Point(560, 285);
            lblCapacity.Name = "lblCapacity";
            lblCapacity.Size = new Size(130, 23);
            lblCapacity.TabIndex = 9;
            lblCapacity.Text = "Capacity:";
            lblCapacity.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblGuide
            // 
            lblGuide.Location = new Point(560, 365);
            lblGuide.Name = "lblGuide";
            lblGuide.Size = new Size(130, 23);
            lblGuide.TabIndex = 8;
            lblGuide.Text = "Guide:";
            lblGuide.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblDuration
            // 
            lblDuration.Location = new Point(560, 245);
            lblDuration.Name = "lblDuration";
            lblDuration.Size = new Size(130, 23);
            lblDuration.TabIndex = 7;
            lblDuration.Text = "Duration (min):";
            lblDuration.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblStart
            // 
            lblStart.Location = new Point(560, 205);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(130, 23);
            lblStart.TabIndex = 6;
            lblStart.Text = "Start:";
            lblStart.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblLanguage
            // 
            lblLanguage.Location = new Point(560, 165);
            lblLanguage.Name = "lblLanguage";
            lblLanguage.Size = new Size(130, 23);
            lblLanguage.TabIndex = 5;
            lblLanguage.Text = "Language:";
            lblLanguage.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTheme
            // 
            lblTheme.Location = new Point(560, 125);
            lblTheme.Name = "lblTheme";
            lblTheme.Size = new Size(130, 23);
            lblTheme.TabIndex = 4;
            lblTheme.Text = "Theme:";
            lblTheme.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(560, 85);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(130, 23);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "Title:";
            lblTitle.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTourId
            // 
            lblTourId.Location = new Point(560, 45);
            lblTourId.Name = "lblTourId";
            lblTourId.Size = new Size(130, 23);
            lblTourId.TabIndex = 2;
            lblTourId.Text = "Tour ID:";
            lblTourId.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dgvTours
            // 
            dgvTours.AllowUserToAddRows = false;
            dgvTours.AllowUserToDeleteRows = false;
            dgvTours.AllowUserToResizeColumns = false;
            dgvTours.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTours.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTours.Location = new Point(15, 40);
            dgvTours.MultiSelect = false;
            dgvTours.Name = "dgvTours";
            dgvTours.ReadOnly = true;
            dgvTours.RowHeadersVisible = false;
            dgvTours.RowHeadersWidth = 51;
            dgvTours.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTours.Size = new Size(535, 330);
            dgvTours.TabIndex = 1;
            // 
            // lblCardTitleAllTours
            // 
            lblCardTitleAllTours.AutoSize = true;
            lblCardTitleAllTours.Location = new Point(15, 8);
            lblCardTitleAllTours.Name = "lblCardTitleAllTours";
            lblCardTitleAllTours.Size = new Size(64, 20);
            lblCardTitleAllTours.TabIndex = 0;
            lblCardTitleAllTours.Text = "All tours";
            // 
            // pnlLogin
            // 
            pnlLogin.Controls.Add(pnlCardLogin);
            pnlLogin.Location = new Point(12, 92);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(960, 575);
            pnlLogin.TabIndex = 30;
            // 
            // pnlCardLogin
            // 
            pnlCardLogin.Controls.Add(btnLoginBack);
            pnlCardLogin.Controls.Add(btnLogin);
            pnlCardLogin.Controls.Add(txtPassword);
            pnlCardLogin.Controls.Add(lblPassword);
            pnlCardLogin.Controls.Add(lblLoginInfo);
            pnlCardLogin.Controls.Add(lblCardTitleLogin);
            pnlCardLogin.Controls.Add(picStaff);
            pnlCardLogin.Location = new Point(180, 137);
            pnlCardLogin.Name = "pnlCardLogin";
            pnlCardLogin.Size = new Size(600, 300);
            pnlCardLogin.TabIndex = 3;
            // 
            // btnLoginBack
            // 
            btnLoginBack.Location = new Point(417, 200);
            btnLoginBack.Name = "btnLoginBack";
            btnLoginBack.Size = new Size(150, 36);
            btnLoginBack.TabIndex = 2;
            btnLoginBack.Text = "Back";
            btnLoginBack.UseVisualStyleBackColor = true;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(247, 200);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(150, 36);
            btnLogin.TabIndex = 1;
            btnLogin.Text = "OK";
            btnLogin.UseVisualStyleBackColor = true;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(247, 145);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(320, 27);
            txtPassword.TabIndex = 0;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(247, 120);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(110, 20);
            lblPassword.TabIndex = 0;
            lblPassword.Text = "Staff password:";
            // 
            // lblLoginInfo
            // 
            lblLoginInfo.AutoSize = true;
            lblLoginInfo.Location = new Point(247, 68);
            lblLoginInfo.Name = "lblLoginInfo";
            lblLoginInfo.Size = new Size(233, 20);
            lblLoginInfo.TabIndex = 2;
            lblLoginInfo.Text = "This area is for museum staff only.";
            // 
            // lblCardTitleLogin
            // 
            lblCardTitleLogin.AutoSize = true;
            lblCardTitleLogin.Location = new Point(245, 30);
            lblCardTitleLogin.Name = "lblCardTitleLogin";
            lblCardTitleLogin.Size = new Size(89, 20);
            lblCardTitleLogin.TabIndex = 1;
            lblCardTitleLogin.Text = "Staff sign-in";
            // 
            // picStaff
            // 
            picStaff.Dock = DockStyle.Left;
            picStaff.Image = (Image)resources.GetObject("picStaff.Image");
            picStaff.Location = new Point(0, 0);
            picStaff.Name = "picStaff";
            picStaff.Size = new Size(220, 300);
            picStaff.SizeMode = PictureBoxSizeMode.Zoom;
            picStaff.TabIndex = 0;
            picStaff.TabStop = false;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblSubheading);
            pnlHeader.Controls.Add(lblHeading);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(982, 80);
            pnlHeader.TabIndex = 31;
            // 
            // lblSubheading
            // 
            lblSubheading.AutoSize = true;
            lblSubheading.Location = new Point(22, 50);
            lblSubheading.Name = "lblSubheading";
            lblSubheading.Size = new Size(260, 20);
            lblSubheading.TabIndex = 1;
            lblSubheading.Text = "Add, update, cancel and remove tours";
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Location = new Point(20, 10);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(73, 20);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Staff area";
            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(214, 205, 190);
            pnlDivider.Location = new Point(556, 10);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(1, 515);
            pnlDivider.TabIndex = 4;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnBack;
            ClientSize = new Size(982, 673);
            Controls.Add(pnlHeader);
            Controls.Add(pnlLogin);
            Controls.Add(tabAdmin);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AdminForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Admin";
            tabAdmin.ResumeLayout(false);
            tabTours.ResumeLayout(false);
            tabTours.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCapacity).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudDuration).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTours).EndInit();
            pnlLogin.ResumeLayout(false);
            pnlCardLogin.ResumeLayout(false);
            pnlCardLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picStaff).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabAdmin;
        private TabPage tabTours;
        private Label lblCardTitleAllTours;
        private DataGridView dgvTours;
        private Label lblTitle;
        private Label lblTourId;
        private Label lblStatus;
        private Label lblPrice;
        private Label lblBooked;
        private Label lblCapacity;
        private Label lblGuide;
        private Label lblDuration;
        private Label lblStart;
        private Label lblLanguage;
        private Label lblTheme;
        private TextBox txtStatus;
        private TextBox txtLanguage;
        private TextBox txtTheme;
        private TextBox txtTitle;
        private TextBox txtTourId;
        private DateTimePicker dtpStart;
        private NumericUpDown nudDuration;
        private ComboBox cboGuide;
        private NumericUpDown nudPrice;
        private NumericUpDown nudCapacity;
        private CheckBox chkStepFree;
        private Button btnUpdate;
        private Button btnAdd;
        private Button btnCancelTour;
        private Button btnRemove;
        private Button btnClear;
        private Button btnBack;
        private Label lblCardTitleDetails;
        private Panel pnlLogin;
        private Button btnLogin;
        private TextBox txtPassword;
        private Label lblPassword;
        private Button btnLoginBack;
        private Panel pnlHeader;
        private Label lblSubheading;
        private Label lblHeading;
        private Panel pnlCardLogin;
        private Label lblLoginInfo;
        private Label lblCardTitleLogin;
        private PictureBox picStaff;
        private Panel pnlDivider;
    }
}