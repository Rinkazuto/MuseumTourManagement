namespace MuseumTourManagement.Forms
{
    partial class ManageBookingsForm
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
            lblBookingId = new Label();
            txtBookingId = new TextBox();
            btnFind = new Button();
            btnCancelBooking = new Button();
            btnBack = new Button();
            pnlHeader = new Panel();
            lblSubheading = new Label();
            lblHeading = new Label();
            pnlCardFind = new Panel();
            pnlCardDetails = new Panel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtVisitorName = new TextBox();
            txtTour = new TextBox();
            txtEmail = new TextBox();
            txtStartTime = new TextBox();
            txtAdultsChildren = new TextBox();
            txtStudentsSeniors = new TextBox();
            txtTotalPrice = new TextBox();
            txtStatus = new TextBox();
            lblCardTitle = new Label();
            pnlHeader.SuspendLayout();
            pnlCardFind.SuspendLayout();
            pnlCardDetails.SuspendLayout();
            SuspendLayout();
            // 
            // lblBookingId
            // 
            lblBookingId.AutoSize = true;
            lblBookingId.Font = new Font("Segoe UI", 9F);
            lblBookingId.Location = new Point(15, 20);
            lblBookingId.Name = "lblBookingId";
            lblBookingId.Size = new Size(83, 20);
            lblBookingId.TabIndex = 0;
            lblBookingId.Text = "Booking ID";
            // 
            // txtBookingId
            // 
            txtBookingId.Location = new Point(125, 17);
            txtBookingId.MaxLength = 9;
            txtBookingId.Name = "txtBookingId";
            txtBookingId.PlaceholderText = "12";
            txtBookingId.Size = new Size(300, 27);
            txtBookingId.TabIndex = 1;
            // 
            // btnFind
            // 
            btnFind.Location = new Point(450, 16);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(94, 29);
            btnFind.TabIndex = 2;
            btnFind.Text = "Find";
            btnFind.UseVisualStyleBackColor = true;
            // 
            // btnCancelBooking
            // 
            btnCancelBooking.Enabled = false;
            btnCancelBooking.Location = new Point(452, 490);
            btnCancelBooking.Name = "btnCancelBooking";
            btnCancelBooking.Size = new Size(150, 32);
            btnCancelBooking.TabIndex = 4;
            btnCancelBooking.Text = "Cancel booking";
            btnCancelBooking.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(505, 25);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 5;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblSubheading);
            pnlHeader.Controls.Add(btnBack);
            pnlHeader.Controls.Add(lblHeading);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(622, 80);
            pnlHeader.TabIndex = 6;
            // 
            // lblSubheading
            // 
            lblSubheading.AutoSize = true;
            lblSubheading.Location = new Point(22, 50);
            lblSubheading.Name = "lblSubheading";
            lblSubheading.Size = new Size(362, 20);
            lblSubheading.TabIndex = 1;
            lblSubheading.Text = "Enter your booking ID to view or cancel your booking";
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Location = new Point(20, 10);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(97, 20);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Your booking";
            // 
            // pnlCardFind
            // 
            pnlCardFind.Controls.Add(btnFind);
            pnlCardFind.Controls.Add(txtBookingId);
            pnlCardFind.Controls.Add(lblBookingId);
            pnlCardFind.Location = new Point(20, 100);
            pnlCardFind.Name = "pnlCardFind";
            pnlCardFind.Size = new Size(582, 60);
            pnlCardFind.TabIndex = 7;
            // 
            // pnlCardDetails
            // 
            pnlCardDetails.Controls.Add(label1);
            pnlCardDetails.Controls.Add(label2);
            pnlCardDetails.Controls.Add(label3);
            pnlCardDetails.Controls.Add(label4);
            pnlCardDetails.Controls.Add(label5);
            pnlCardDetails.Controls.Add(label6);
            pnlCardDetails.Controls.Add(label7);
            pnlCardDetails.Controls.Add(label8);
            pnlCardDetails.Controls.Add(txtVisitorName);
            pnlCardDetails.Controls.Add(txtTour);
            pnlCardDetails.Controls.Add(txtEmail);
            pnlCardDetails.Controls.Add(txtStartTime);
            pnlCardDetails.Controls.Add(txtAdultsChildren);
            pnlCardDetails.Controls.Add(txtStudentsSeniors);
            pnlCardDetails.Controls.Add(txtTotalPrice);
            pnlCardDetails.Controls.Add(txtStatus);
            pnlCardDetails.Controls.Add(lblCardTitle);
            pnlCardDetails.Location = new Point(20, 175);
            pnlCardDetails.Name = "pnlCardDetails";
            pnlCardDetails.Size = new Size(582, 300);
            pnlCardDetails.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 50);
            label1.Name = "label1";
            label1.Size = new Size(49, 20);
            label1.TabIndex = 0;
            label1.Text = "Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 80);
            label2.Name = "label2";
            label2.Size = new Size(46, 20);
            label2.TabIndex = 1;
            label2.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 110);
            label3.Name = "label3";
            label3.Size = new Size(38, 20);
            label3.TabIndex = 2;
            label3.Text = "Tour";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 140);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 3;
            label4.Text = "Starts";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 170);
            label5.Name = "label5";
            label5.Size = new Size(118, 20);
            label5.TabIndex = 4;
            label5.Text = "Adults / children";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 200);
            label6.Name = "label6";
            label6.Size = new Size(126, 20);
            label6.TabIndex = 5;
            label6.Text = "Students / seniors";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(20, 230);
            label7.Name = "label7";
            label7.Size = new Size(79, 20);
            label7.TabIndex = 6;
            label7.Text = "Total price";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(20, 260);
            label8.Name = "label8";
            label8.Size = new Size(49, 20);
            label8.TabIndex = 7;
            label8.Text = "Status";
            // 
            // txtVisitorName
            // 
            txtVisitorName.Location = new Point(180, 50);
            txtVisitorName.Name = "txtVisitorName";
            txtVisitorName.ReadOnly = true;
            txtVisitorName.Size = new Size(380, 27);
            txtVisitorName.TabIndex = 8;
            txtVisitorName.TabStop = false;
            // 
            // txtTour
            // 
            txtTour.Location = new Point(180, 110);
            txtTour.Name = "txtTour";
            txtTour.ReadOnly = true;
            txtTour.Size = new Size(380, 27);
            txtTour.TabIndex = 9;
            txtTour.TabStop = false;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(180, 80);
            txtEmail.Name = "txtEmail";
            txtEmail.ReadOnly = true;
            txtEmail.Size = new Size(380, 27);
            txtEmail.TabIndex = 10;
            txtEmail.TabStop = false;
            // 
            // txtStartTime
            // 
            txtStartTime.Location = new Point(180, 140);
            txtStartTime.Name = "txtStartTime";
            txtStartTime.ReadOnly = true;
            txtStartTime.Size = new Size(380, 27);
            txtStartTime.TabIndex = 11;
            txtStartTime.TabStop = false;
            // 
            // txtAdultsChildren
            // 
            txtAdultsChildren.Location = new Point(180, 170);
            txtAdultsChildren.Name = "txtAdultsChildren";
            txtAdultsChildren.ReadOnly = true;
            txtAdultsChildren.Size = new Size(380, 27);
            txtAdultsChildren.TabIndex = 12;
            txtAdultsChildren.TabStop = false;
            // 
            // txtStudentsSeniors
            // 
            txtStudentsSeniors.Location = new Point(180, 200);
            txtStudentsSeniors.Name = "txtStudentsSeniors";
            txtStudentsSeniors.ReadOnly = true;
            txtStudentsSeniors.Size = new Size(380, 27);
            txtStudentsSeniors.TabIndex = 13;
            txtStudentsSeniors.TabStop = false;
            // 
            // txtTotalPrice
            // 
            txtTotalPrice.Location = new Point(180, 230);
            txtTotalPrice.Name = "txtTotalPrice";
            txtTotalPrice.ReadOnly = true;
            txtTotalPrice.Size = new Size(380, 27);
            txtTotalPrice.TabIndex = 14;
            txtTotalPrice.TabStop = false;
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(180, 260);
            txtStatus.Name = "txtStatus";
            txtStatus.ReadOnly = true;
            txtStatus.Size = new Size(380, 27);
            txtStatus.TabIndex = 15;
            txtStatus.TabStop = false;
            // 
            // lblCardTitle
            // 
            lblCardTitle.AutoSize = true;
            lblCardTitle.Location = new Point(15, 10);
            lblCardTitle.Name = "lblCardTitle";
            lblCardTitle.Size = new Size(112, 20);
            lblCardTitle.TabIndex = 0;
            lblCardTitle.Text = "Booking details";
            // 
            // ManageBookingsForm
            // 
            AcceptButton = btnFind;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnBack;
            ClientSize = new Size(622, 543);
            Controls.Add(pnlCardDetails);
            Controls.Add(pnlCardFind);
            Controls.Add(pnlHeader);
            Controls.Add(btnCancelBooking);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ManageBookingsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manage bookings";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCardFind.ResumeLayout(false);
            pnlCardFind.PerformLayout();
            pnlCardDetails.ResumeLayout(false);
            pnlCardDetails.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblBookingId;
        private TextBox txtBookingId;
        private Button btnFind;
        private Button btnCancelBooking;
        private Button btnBack;
        private Panel pnlHeader;
        private Label lblHeading;
        private Label lblSubheading;
        private Panel pnlCardFind;
        private Panel pnlCardDetails;
        private TextBox txtStatus;
        private TextBox txtTotalPrice;
        private TextBox txtStudentsSeniors;
        private TextBox txtAdultsChildren;
        private TextBox txtStartTime;
        private TextBox txtEmail;
        private TextBox txtTour;
        private TextBox txtVisitorName;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label lblCardTitle;
    }
}