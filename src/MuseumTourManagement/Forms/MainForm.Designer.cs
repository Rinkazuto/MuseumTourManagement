namespace MuseumTourManagement;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        lblStaff = new Label();
        btnBrowseTours = new Button();
        btnBookTour = new Button();
        btnManageBookings = new Button();
        btnAdmin = new Button();
        btnExit = new Button();
        pnlHeaderSide = new Panel();
        lblSubheading = new Label();
        lblHeading = new Label();
        picLeonardo = new PictureBox();
        lblCardTitle = new Label();
        lblBrowseInfo = new Label();
        lblBookInfo = new Label();
        lblManageInfo = new Label();
        pnlHeaderSide.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picLeonardo).BeginInit();
        SuspendLayout();
        // 
        // lblStaff
        // 
        lblStaff.AutoSize = true;
        lblStaff.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
        lblStaff.ForeColor = Color.Gray;
        lblStaff.Location = new Point(440, 345);
        lblStaff.Name = "lblStaff";
        lblStaff.Size = new Size(43, 23);
        lblStaff.TabIndex = 3;
        lblStaff.Text = "Staff";
        // 
        // btnBrowseTours
        // 
        btnBrowseTours.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnBrowseTours.Location = new Point(440, 75);
        btnBrowseTours.Name = "btnBrowseTours";
        btnBrowseTours.Size = new Size(400, 45);
        btnBrowseTours.TabIndex = 4;
        btnBrowseTours.Text = "Browse tours";
        btnBrowseTours.UseVisualStyleBackColor = true;
        // 
        // btnBookTour
        // 
        btnBookTour.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnBookTour.Location = new Point(440, 160);
        btnBookTour.Name = "btnBookTour";
        btnBookTour.Size = new Size(400, 45);
        btnBookTour.TabIndex = 5;
        btnBookTour.Text = "Book a tour";
        btnBookTour.UseVisualStyleBackColor = true;
        // 
        // btnManageBookings
        // 
        btnManageBookings.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnManageBookings.Location = new Point(440, 245);
        btnManageBookings.Name = "btnManageBookings";
        btnManageBookings.Size = new Size(400, 45);
        btnManageBookings.TabIndex = 6;
        btnManageBookings.Text = "Manage bookings";
        btnManageBookings.UseVisualStyleBackColor = true;
        // 
        // btnAdmin
        // 
        btnAdmin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnAdmin.Location = new Point(440, 372);
        btnAdmin.Name = "btnAdmin";
        btnAdmin.Size = new Size(190, 40);
        btnAdmin.TabIndex = 7;
        btnAdmin.Text = "Admin";
        btnAdmin.UseVisualStyleBackColor = true;
        // 
        // btnExit
        // 
        btnExit.BackColor = Color.DarkGray;
        btnExit.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnExit.Location = new Point(650, 372);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(190, 40);
        btnExit.TabIndex = 8;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = false;
        // 
        // pnlHeaderSide
        // 
        pnlHeaderSide.Controls.Add(lblSubheading);
        pnlHeaderSide.Controls.Add(lblHeading);
        pnlHeaderSide.Controls.Add(picLeonardo);
        pnlHeaderSide.Dock = DockStyle.Left;
        pnlHeaderSide.Location = new Point(0, 0);
        pnlHeaderSide.Name = "pnlHeaderSide";
        pnlHeaderSide.Size = new Size(400, 453);
        pnlHeaderSide.TabIndex = 9;
        // 
        // lblSubheading
        // 
        lblSubheading.Location = new Point(27, 380);
        lblSubheading.Name = "lblSubheading";
        lblSubheading.Size = new Size(350, 45);
        lblSubheading.TabIndex = 2;
        lblSubheading.Text = "Guided tours of his art, inventions and notebooks";
        // 
        // lblHeading
        // 
        lblHeading.Location = new Point(25, 285);
        lblHeading.Name = "lblHeading";
        lblHeading.Size = new Size(360, 90);
        lblHeading.TabIndex = 1;
        lblHeading.Text = "Step inside the mind of Leonardo da Vinci";
        // 
        // picLeonardo
        // 
        picLeonardo.Dock = DockStyle.Top;
        picLeonardo.Image = (Image)resources.GetObject("picLeonardo.Image");
        picLeonardo.Location = new Point(0, 0);
        picLeonardo.Name = "picLeonardo";
        picLeonardo.Size = new Size(400, 270);
        picLeonardo.SizeMode = PictureBoxSizeMode.Zoom;
        picLeonardo.TabIndex = 0;
        picLeonardo.TabStop = false;
        // 
        // lblCardTitle
        // 
        lblCardTitle.AutoSize = true;
        lblCardTitle.Location = new Point(440, 25);
        lblCardTitle.Name = "lblCardTitle";
        lblCardTitle.Size = new Size(100, 20);
        lblCardTitle.TabIndex = 10;
        lblCardTitle.Text = "Plan your visit";
        // 
        // lblBrowseInfo
        // 
        lblBrowseInfo.AutoSize = true;
        lblBrowseInfo.Location = new Point(440, 122);
        lblBrowseInfo.Name = "lblBrowseInfo";
        lblBrowseInfo.Size = new Size(334, 20);
        lblBrowseInfo.TabIndex = 11;
        lblBrowseInfo.Text = "View upcoming tours and ask our virtual assistant";
        // 
        // lblBookInfo
        // 
        lblBookInfo.AutoSize = true;
        lblBookInfo.Location = new Point(440, 207);
        lblBookInfo.Name = "lblBookInfo";
        lblBookInfo.Size = new Size(251, 20);
        lblBookInfo.TabIndex = 12;
        lblBookInfo.Text = "Select a tour and reserve your tickets";
        // 
        // lblManageInfo
        // 
        lblManageInfo.AutoSize = true;
        lblManageInfo.Location = new Point(440, 292);
        lblManageInfo.Name = "lblManageInfo";
        lblManageInfo.Size = new Size(239, 20);
        lblManageInfo.TabIndex = 13;
        lblManageInfo.Text = "View or cancel an existing booking";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        CancelButton = btnExit;
        ClientSize = new Size(882, 453);
        Controls.Add(lblManageInfo);
        Controls.Add(lblBookInfo);
        Controls.Add(lblBrowseInfo);
        Controls.Add(lblCardTitle);
        Controls.Add(pnlHeaderSide);
        Controls.Add(btnExit);
        Controls.Add(btnAdmin);
        Controls.Add(btnManageBookings);
        Controls.Add(btnBookTour);
        Controls.Add(btnBrowseTours);
        Controls.Add(lblStaff);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Museum Tour Management";
        pnlHeaderSide.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picLeonardo).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
    private Label lblStaff;
    private Button btnBrowseTours;
    private Button btnBookTour;
    private Button btnManageBookings;
    private Button btnAdmin;
    private Button btnExit;
    private Panel pnlHeaderSide;
    private PictureBox picLeonardo;
    private Label lblHeading;
    private Label lblSubheading;
    private Label lblCardTitle;
    private Label lblBrowseInfo;
    private Label lblBookInfo;
    private Label lblManageInfo;
}
