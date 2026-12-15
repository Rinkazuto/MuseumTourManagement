namespace MuseumTourManagement.Forms
{
    partial class BookingForm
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
            label1 = new Label();
            cboTour = new ComboBox();
            lblPlacesLeft = new Label();
            lblBookingId = new Label();
            label4 = new Label();
            txtVisitorName = new TextBox();
            label5 = new Label();
            txtVisitorEmail = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            lblAdultPrice = new Label();
            nudAdults = new NumericUpDown();
            label9 = new Label();
            label10 = new Label();
            lblChildPrice = new Label();
            nudChildren = new NumericUpDown();
            label11 = new Label();
            lblStudentPrice = new Label();
            nudStudents = new NumericUpDown();
            label12 = new Label();
            lblSeniorPrice = new Label();
            nudSeniors = new NumericUpDown();
            lblTotalPlaces = new Label();
            lblCardTitleTotalPrice = new Label();
            btnConfirm = new Button();
            btnCancel = new Button();
            pnlHeader = new Panel();
            lblHeading = new Label();
            lblSubheading = new Label();
            pnlCardSummary = new Panel();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            label14 = new Label();
            lblSumTime = new Label();
            label13 = new Label();
            lblSumDate = new Label();
            label3 = new Label();
            lblSumTour = new Label();
            label2 = new Label();
            lblCardTitleSummary = new Label();
            ((System.ComponentModel.ISupportInitialize)nudAdults).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudChildren).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStudents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudSeniors).BeginInit();
            pnlHeader.SuspendLayout();
            pnlCardSummary.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(44, 130);
            label1.Name = "label1";
            label1.Size = new Size(38, 20);
            label1.TabIndex = 0;
            label1.Text = "Tour";
            // 
            // cboTour
            // 
            cboTour.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTour.FormattingEnabled = true;
            cboTour.Location = new Point(157, 127);
            cboTour.Name = "cboTour";
            cboTour.Size = new Size(360, 28);
            cboTour.TabIndex = 1;
            cboTour.SelectedIndexChanged += cboTour_SelectedIndexChanged_1;
            // 
            // lblPlacesLeft
            // 
            lblPlacesLeft.AutoSize = true;
            lblPlacesLeft.Location = new Point(130, 170);
            lblPlacesLeft.Name = "lblPlacesLeft";
            lblPlacesLeft.Size = new Size(15, 20);
            lblPlacesLeft.TabIndex = 4;
            lblPlacesLeft.Text = "-";
            // 
            // lblBookingId
            // 
            lblBookingId.AutoSize = true;
            lblBookingId.Location = new Point(130, 310);
            lblBookingId.Name = "lblBookingId";
            lblBookingId.Size = new Size(96, 20);
            lblBookingId.TabIndex = 5;
            lblBookingId.Text = "(after saving)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(44, 196);
            label4.Name = "label4";
            label4.Size = new Size(79, 20);
            label4.TabIndex = 6;
            label4.Text = "Your name";
            // 
            // txtVisitorName
            // 
            txtVisitorName.Location = new Point(162, 196);
            txtVisitorName.MaxLength = 100;
            txtVisitorName.Name = "txtVisitorName";
            txtVisitorName.Size = new Size(327, 27);
            txtVisitorName.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(44, 252);
            label5.Name = "label5";
            label5.Size = new Size(79, 20);
            label5.TabIndex = 8;
            label5.Text = "Your email";
            // 
            // txtVisitorEmail
            // 
            txtVisitorEmail.Location = new Point(162, 253);
            txtVisitorEmail.MaxLength = 100;
            txtVisitorEmail.Name = "txtVisitorEmail";
            txtVisitorEmail.Size = new Size(327, 27);
            txtVisitorEmail.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(49, 319);
            label6.Name = "label6";
            label6.Size = new Size(48, 20);
            label6.TabIndex = 10;
            label6.Text = "Ticket";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(165, 319);
            label7.Name = "label7";
            label7.Size = new Size(76, 20);
            label7.TabIndex = 11;
            label7.Text = "Price each";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(327, 319);
            label8.Name = "label8";
            label8.Size = new Size(80, 20);
            label8.TabIndex = 12;
            label8.Text = "How many";
            // 
            // lblAdultPrice
            // 
            lblAdultPrice.AutoSize = true;
            lblAdultPrice.Location = new Point(165, 363);
            lblAdultPrice.Name = "lblAdultPrice";
            lblAdultPrice.Size = new Size(44, 20);
            lblAdultPrice.TabIndex = 14;
            lblAdultPrice.Text = "£0.00";
            // 
            // nudAdults
            // 
            nudAdults.Location = new Point(327, 361);
            nudAdults.Name = "nudAdults";
            nudAdults.Size = new Size(150, 27);
            nudAdults.TabIndex = 16;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(49, 363);
            label9.Name = "label9";
            label9.Size = new Size(45, 20);
            label9.TabIndex = 17;
            label9.Text = "Adult";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(49, 409);
            label10.Name = "label10";
            label10.Size = new Size(43, 20);
            label10.TabIndex = 18;
            label10.Text = "Child";
            // 
            // lblChildPrice
            // 
            lblChildPrice.AutoSize = true;
            lblChildPrice.Location = new Point(165, 409);
            lblChildPrice.Name = "lblChildPrice";
            lblChildPrice.Size = new Size(44, 20);
            lblChildPrice.TabIndex = 19;
            lblChildPrice.Text = "£0.00";
            // 
            // nudChildren
            // 
            nudChildren.Location = new Point(327, 407);
            nudChildren.Name = "nudChildren";
            nudChildren.Size = new Size(150, 27);
            nudChildren.TabIndex = 20;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(49, 457);
            label11.Name = "label11";
            label11.Size = new Size(60, 20);
            label11.TabIndex = 21;
            label11.Text = "Student";
            // 
            // lblStudentPrice
            // 
            lblStudentPrice.AutoSize = true;
            lblStudentPrice.Location = new Point(165, 457);
            lblStudentPrice.Name = "lblStudentPrice";
            lblStudentPrice.Size = new Size(44, 20);
            lblStudentPrice.TabIndex = 22;
            lblStudentPrice.Text = "£0.00";
            // 
            // nudStudents
            // 
            nudStudents.Location = new Point(327, 450);
            nudStudents.Name = "nudStudents";
            nudStudents.Size = new Size(150, 27);
            nudStudents.TabIndex = 23;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(49, 501);
            label12.Name = "label12";
            label12.Size = new Size(51, 20);
            label12.TabIndex = 24;
            label12.Text = "Senior";
            // 
            // lblSeniorPrice
            // 
            lblSeniorPrice.AutoSize = true;
            lblSeniorPrice.Location = new Point(166, 501);
            lblSeniorPrice.Name = "lblSeniorPrice";
            lblSeniorPrice.Size = new Size(44, 20);
            lblSeniorPrice.TabIndex = 25;
            lblSeniorPrice.Text = "£0.00";
            // 
            // nudSeniors
            // 
            nudSeniors.Location = new Point(327, 499);
            nudSeniors.Name = "nudSeniors";
            nudSeniors.Size = new Size(150, 27);
            nudSeniors.TabIndex = 26;
            // 
            // lblTotalPlaces
            // 
            lblTotalPlaces.AutoSize = true;
            lblTotalPlaces.Location = new Point(130, 200);
            lblTotalPlaces.Name = "lblTotalPlaces";
            lblTotalPlaces.Size = new Size(17, 20);
            lblTotalPlaces.TabIndex = 28;
            lblTotalPlaces.Text = "0";
            // 
            // lblCardTitleTotalPrice
            // 
            lblCardTitleTotalPrice.AutoSize = true;
            lblCardTitleTotalPrice.Location = new Point(180, 252);
            lblCardTitleTotalPrice.Name = "lblCardTitleTotalPrice";
            lblCardTitleTotalPrice.Size = new Size(44, 20);
            lblCardTitleTotalPrice.TabIndex = 30;
            lblCardTitleTotalPrice.Text = "£0.00";
            // 
            // btnConfirm
            // 
            btnConfirm.Location = new Point(670, 575);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(200, 40);
            btnConfirm.TabIndex = 31;
            btnConfirm.Text = "Confirm booking";
            btnConfirm.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(530, 575);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 40);
            btnCancel.TabIndex = 32;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblHeading);
            pnlHeader.Controls.Add(lblSubheading);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(912, 80);
            pnlHeader.TabIndex = 33;
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Location = new Point(20, 10);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(107, 20);
            lblHeading.TabIndex = 1;
            lblHeading.Text = "Book your tour";
            // 
            // lblSubheading
            // 
            lblSubheading.AutoSize = true;
            lblSubheading.Location = new Point(22, 50);
            lblSubheading.Name = "lblSubheading";
            lblSubheading.Size = new Size(320, 20);
            lblSubheading.TabIndex = 0;
            lblSubheading.Text = "Choose your tickets, then confirm your booking";
            // 
            // pnlCardSummary
            // 
            pnlCardSummary.Controls.Add(label17);
            pnlCardSummary.Controls.Add(label16);
            pnlCardSummary.Controls.Add(label15);
            pnlCardSummary.Controls.Add(label14);
            pnlCardSummary.Controls.Add(lblSumTime);
            pnlCardSummary.Controls.Add(label13);
            pnlCardSummary.Controls.Add(lblCardTitleTotalPrice);
            pnlCardSummary.Controls.Add(lblSumDate);
            pnlCardSummary.Controls.Add(lblTotalPlaces);
            pnlCardSummary.Controls.Add(label3);
            pnlCardSummary.Controls.Add(lblSumTour);
            pnlCardSummary.Controls.Add(label2);
            pnlCardSummary.Controls.Add(lblCardTitleSummary);
            pnlCardSummary.Controls.Add(lblPlacesLeft);
            pnlCardSummary.Controls.Add(lblBookingId);
            pnlCardSummary.Location = new Point(530, 120);
            pnlCardSummary.Name = "pnlCardSummary";
            pnlCardSummary.Size = new Size(340, 440);
            pnlCardSummary.TabIndex = 34;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(15, 310);
            label17.Name = "label17";
            label17.Size = new Size(83, 20);
            label17.TabIndex = 32;
            label17.Text = "Booking ID";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(15, 260);
            label16.Name = "label16";
            label16.Size = new Size(79, 20);
            label16.TabIndex = 31;
            label16.Text = "Total price";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(15, 200);
            label15.Name = "label15";
            label15.Size = new Size(54, 20);
            label15.TabIndex = 8;
            label15.Text = "Tickets";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(15, 170);
            label14.Name = "label14";
            label14.Size = new Size(76, 20);
            label14.TabIndex = 7;
            label14.Text = "Places left";
            // 
            // lblSumTime
            // 
            lblSumTime.AutoSize = true;
            lblSumTime.Location = new Point(130, 140);
            lblSumTime.Name = "lblSumTime";
            lblSumTime.Size = new Size(15, 20);
            lblSumTime.TabIndex = 6;
            lblSumTime.Text = "-";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(15, 140);
            label13.Name = "label13";
            label13.Size = new Size(42, 20);
            label13.TabIndex = 5;
            label13.Text = "Time";
            // 
            // lblSumDate
            // 
            lblSumDate.AutoSize = true;
            lblSumDate.Location = new Point(130, 110);
            lblSumDate.Name = "lblSumDate";
            lblSumDate.Size = new Size(15, 20);
            lblSumDate.TabIndex = 4;
            lblSumDate.Text = "-";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 110);
            label3.Name = "label3";
            label3.Size = new Size(41, 20);
            label3.TabIndex = 3;
            label3.Text = "Date";
            // 
            // lblSumTour
            // 
            lblSumTour.Location = new Point(130, 60);
            lblSumTour.Name = "lblSumTour";
            lblSumTour.Size = new Size(195, 45);
            lblSumTour.TabIndex = 2;
            lblSumTour.Text = "-";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 60);
            label2.Name = "label2";
            label2.Size = new Size(38, 20);
            label2.TabIndex = 1;
            label2.Text = "Tour";
            // 
            // lblCardTitleSummary
            // 
            lblCardTitleSummary.AutoSize = true;
            lblCardTitleSummary.Location = new Point(15, 12);
            lblCardTitleSummary.Name = "lblCardTitleSummary";
            lblCardTitleSummary.Size = new Size(97, 20);
            lblCardTitleSummary.TabIndex = 0;
            lblCardTitleSummary.Text = "Your booking";
            // 
            // BookingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(912, 643);
            Controls.Add(pnlCardSummary);
            Controls.Add(pnlHeader);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirm);
            Controls.Add(nudSeniors);
            Controls.Add(lblSeniorPrice);
            Controls.Add(label12);
            Controls.Add(nudStudents);
            Controls.Add(lblStudentPrice);
            Controls.Add(label11);
            Controls.Add(nudChildren);
            Controls.Add(lblChildPrice);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(nudAdults);
            Controls.Add(lblAdultPrice);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtVisitorEmail);
            Controls.Add(label5);
            Controls.Add(txtVisitorName);
            Controls.Add(label4);
            Controls.Add(cboTour);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "BookingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Book a tour";
            Load += BookingForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudAdults).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudChildren).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStudents).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudSeniors).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCardSummary.ResumeLayout(false);
            pnlCardSummary.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cboTour;
        private Label lblPlacesLeft;
        private Label lblBookingId;
        private Label label4;
        private TextBox txtVisitorName;
        private Label label5;
        private TextBox txtVisitorEmail;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label lblAdultPrice;
        private NumericUpDown nudAdults;
        private Label label9;
        private Label label10;
        private Label lblChildPrice;
        private NumericUpDown nudChildren;
        private Label label11;
        private Label lblStudentPrice;
        private NumericUpDown nudStudents;
        private Label label12;
        private Label lblSeniorPrice;
        private NumericUpDown nudSeniors;
        private Label lblTotalPlaces;
        private Label lblCardTitleTotalPrice;
        private Button btnConfirm;
        private Button btnCancel;
        private Panel pnlHeader;
        private Label lblSubheading;
        private Panel pnlCardSummary;
        private Label lblSumTour;
        private Label label2;
        private Label lblCardTitleSummary;
        private Label lblSumTime;
        private Label label13;
        private Label lblSumDate;
        private Label label3;
        private Label label15;
        private Label label14;
        private Label label17;
        private Label label16;
        private Label lblHeading;
    }
}