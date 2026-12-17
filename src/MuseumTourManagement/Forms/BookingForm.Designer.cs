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
            lblPlacesLeft = new Label();
            lblBookingId = new Label();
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
            pnlCardBooking = new Panel();
            nudSeniors = new NumericUpDown();
            lblSeniorPrice = new Label();
            label12 = new Label();
            nudStudents = new NumericUpDown();
            lblStudentPrice = new Label();
            label11 = new Label();
            nudChildren = new NumericUpDown();
            lblChildPrice = new Label();
            label10 = new Label();
            label9 = new Label();
            nudAdults = new NumericUpDown();
            lblAdultPrice = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            txtVisitorEmail = new TextBox();
            label5 = new Label();
            txtVisitorName = new TextBox();
            label4 = new Label();
            cboTour = new ComboBox();
            label1 = new Label();
            lblCardTitleBooking = new Label();
            pnlHeader.SuspendLayout();
            pnlCardSummary.SuspendLayout();
            pnlCardBooking.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSeniors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStudents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudChildren).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAdults).BeginInit();
            SuspendLayout();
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
            // pnlCardBooking
            // 
            pnlCardBooking.Controls.Add(nudSeniors);
            pnlCardBooking.Controls.Add(lblSeniorPrice);
            pnlCardBooking.Controls.Add(label12);
            pnlCardBooking.Controls.Add(nudStudents);
            pnlCardBooking.Controls.Add(lblStudentPrice);
            pnlCardBooking.Controls.Add(label11);
            pnlCardBooking.Controls.Add(nudChildren);
            pnlCardBooking.Controls.Add(lblChildPrice);
            pnlCardBooking.Controls.Add(label10);
            pnlCardBooking.Controls.Add(label9);
            pnlCardBooking.Controls.Add(nudAdults);
            pnlCardBooking.Controls.Add(lblAdultPrice);
            pnlCardBooking.Controls.Add(label8);
            pnlCardBooking.Controls.Add(label7);
            pnlCardBooking.Controls.Add(label6);
            pnlCardBooking.Controls.Add(txtVisitorEmail);
            pnlCardBooking.Controls.Add(label5);
            pnlCardBooking.Controls.Add(txtVisitorName);
            pnlCardBooking.Controls.Add(label4);
            pnlCardBooking.Controls.Add(cboTour);
            pnlCardBooking.Controls.Add(label1);
            pnlCardBooking.Controls.Add(lblCardTitleBooking);
            pnlCardBooking.Location = new Point(20, 120);
            pnlCardBooking.Name = "pnlCardBooking";
            pnlCardBooking.Size = new Size(490, 440);
            pnlCardBooking.TabIndex = 0;
            // 
            // nudSeniors
            // 
            nudSeniors.Location = new Point(300, 352);
            nudSeniors.Name = "nudSeniors";
            nudSeniors.Size = new Size(170, 27);
            nudSeniors.TabIndex = 27;
            // 
            // lblSeniorPrice
            // 
            lblSeniorPrice.AutoSize = true;
            lblSeniorPrice.Location = new Point(150, 355);
            lblSeniorPrice.Name = "lblSeniorPrice";
            lblSeniorPrice.Size = new Size(44, 20);
            lblSeniorPrice.TabIndex = 26;
            lblSeniorPrice.Text = "£0.00";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(15, 355);
            label12.Name = "label12";
            label12.Size = new Size(51, 20);
            label12.TabIndex = 25;
            label12.Text = "Senior";
            // 
            // nudStudents
            // 
            nudStudents.Location = new Point(300, 312);
            nudStudents.Name = "nudStudents";
            nudStudents.Size = new Size(170, 27);
            nudStudents.TabIndex = 24;
            // 
            // lblStudentPrice
            // 
            lblStudentPrice.AutoSize = true;
            lblStudentPrice.Location = new Point(150, 315);
            lblStudentPrice.Name = "lblStudentPrice";
            lblStudentPrice.Size = new Size(44, 20);
            lblStudentPrice.TabIndex = 23;
            lblStudentPrice.Text = "£0.00";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(15, 315);
            label11.Name = "label11";
            label11.Size = new Size(60, 20);
            label11.TabIndex = 22;
            label11.Text = "Student";
            // 
            // nudChildren
            // 
            nudChildren.Location = new Point(300, 272);
            nudChildren.Name = "nudChildren";
            nudChildren.Size = new Size(170, 27);
            nudChildren.TabIndex = 21;
            // 
            // lblChildPrice
            // 
            lblChildPrice.AutoSize = true;
            lblChildPrice.Location = new Point(150, 275);
            lblChildPrice.Name = "lblChildPrice";
            lblChildPrice.Size = new Size(44, 20);
            lblChildPrice.TabIndex = 20;
            lblChildPrice.Text = "£0.00";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(15, 275);
            label10.Name = "label10";
            label10.Size = new Size(43, 20);
            label10.TabIndex = 19;
            label10.Text = "Child";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(15, 235);
            label9.Name = "label9";
            label9.Size = new Size(45, 20);
            label9.TabIndex = 18;
            label9.Text = "Adult";
            // 
            // nudAdults
            // 
            nudAdults.Location = new Point(300, 232);
            nudAdults.Name = "nudAdults";
            nudAdults.Size = new Size(170, 27);
            nudAdults.TabIndex = 17;
            // 
            // lblAdultPrice
            // 
            lblAdultPrice.AutoSize = true;
            lblAdultPrice.Location = new Point(150, 235);
            lblAdultPrice.Name = "lblAdultPrice";
            lblAdultPrice.Size = new Size(44, 20);
            lblAdultPrice.TabIndex = 15;
            lblAdultPrice.Text = "£0.00";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(300, 200);
            label8.Name = "label8";
            label8.Size = new Size(80, 20);
            label8.TabIndex = 13;
            label8.Text = "How many";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(150, 200);
            label7.Name = "label7";
            label7.Size = new Size(76, 20);
            label7.TabIndex = 12;
            label7.Text = "Price each";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 200);
            label6.Name = "label6";
            label6.Size = new Size(48, 20);
            label6.TabIndex = 11;
            label6.Text = "Ticket";
            // 
            // txtVisitorEmail
            // 
            txtVisitorEmail.Location = new Point(115, 145);
            txtVisitorEmail.MaxLength = 100;
            txtVisitorEmail.Name = "txtVisitorEmail";
            txtVisitorEmail.Size = new Size(355, 27);
            txtVisitorEmail.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 148);
            label5.Name = "label5";
            label5.Size = new Size(79, 20);
            label5.TabIndex = 9;
            label5.Text = "Your email";
            // 
            // txtVisitorName
            // 
            txtVisitorName.Location = new Point(115, 102);
            txtVisitorName.MaxLength = 100;
            txtVisitorName.Name = "txtVisitorName";
            txtVisitorName.Size = new Size(355, 27);
            txtVisitorName.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 105);
            label4.Name = "label4";
            label4.Size = new Size(79, 20);
            label4.TabIndex = 7;
            label4.Text = "Your name";
            // 
            // cboTour
            // 
            cboTour.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTour.FormattingEnabled = true;
            cboTour.Location = new Point(115, 57);
            cboTour.Name = "cboTour";
            cboTour.Size = new Size(355, 28);
            cboTour.TabIndex = 3;
            cboTour.SelectedIndexChanged += cboTour_SelectedIndexChanged_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 60);
            label1.Name = "label1";
            label1.Size = new Size(38, 20);
            label1.TabIndex = 2;
            label1.Text = "Tour";
            // 
            // lblCardTitleBooking
            // 
            lblCardTitleBooking.AutoSize = true;
            lblCardTitleBooking.Location = new Point(15, 12);
            lblCardTitleBooking.Name = "lblCardTitleBooking";
            lblCardTitleBooking.Size = new Size(86, 20);
            lblCardTitleBooking.TabIndex = 0;
            lblCardTitleBooking.Text = "Your details";
            // 
            // BookingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(912, 643);
            Controls.Add(pnlCardBooking);
            Controls.Add(pnlCardSummary);
            Controls.Add(pnlHeader);
            Controls.Add(btnCancel);
            Controls.Add(btnConfirm);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "BookingForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Book a tour";
            Load += BookingForm_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCardSummary.ResumeLayout(false);
            pnlCardSummary.PerformLayout();
            pnlCardBooking.ResumeLayout(false);
            pnlCardBooking.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSeniors).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStudents).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudChildren).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAdults).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label lblPlacesLeft;
        private Label lblBookingId;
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
        private Panel pnlCardBooking;
        private Label lblCardTitleBooking;
        private Label label12;
        private NumericUpDown nudStudents;
        private Label lblStudentPrice;
        private Label label11;
        private NumericUpDown nudChildren;
        private Label lblChildPrice;
        private Label label10;
        private Label label9;
        private NumericUpDown nudAdults;
        private Label lblAdultPrice;
        private Label label8;
        private Label label7;
        private Label label6;
        private TextBox txtVisitorEmail;
        private Label label5;
        private TextBox txtVisitorName;
        private Label label4;
        private ComboBox cboTour;
        private Label label1;
        private NumericUpDown nudSeniors;
        private Label lblSeniorPrice;
    }
}