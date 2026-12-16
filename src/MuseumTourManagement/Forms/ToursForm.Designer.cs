namespace MuseumTourManagement.Forms
{
    partial class ToursForm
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
            dtpDay = new DateTimePicker();
            label2 = new Label();
            cboTheme = new ComboBox();
            label3 = new Label();
            cboLanguage = new ComboBox();
            label4 = new Label();
            txtMaxPrice = new TextBox();
            chkStepFree = new CheckBox();
            btnSearch = new Button();
            btnClear = new Button();
            dgvTours = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            Column5 = new DataGridViewTextBoxColumn();
            Column6 = new DataGridViewTextBoxColumn();
            Column7 = new DataGridViewTextBoxColumn();
            Column8 = new DataGridViewTextBoxColumn();
            Column9 = new DataGridViewTextBoxColumn();
            lblCardTitleRoute = new Label();
            dgvStops = new DataGridView();
            Column10 = new DataGridViewTextBoxColumn();
            Column11 = new DataGridViewTextBoxColumn();
            Column12 = new DataGridViewTextBoxColumn();
            btnBookThisTour = new Button();
            btnBack = new Button();
            lblCardTitleAssistant = new Label();
            txtQuestion = new TextBox();
            btnAsk = new Button();
            txtAnswer = new TextBox();
            pnlHeader = new Panel();
            lblSubheading = new Label();
            lblHeading = new Label();
            pnlCardTour = new Panel();
            lblCardTitlePrice = new Label();
            label12 = new Label();
            lblTourGuide = new Label();
            label11 = new Label();
            lblTourStepFree = new Label();
            label10 = new Label();
            lblTourTheme = new Label();
            label9 = new Label();
            lblTourLanguage = new Label();
            label8 = new Label();
            lblTourLength = new Label();
            label7 = new Label();
            lblTourTime = new Label();
            label6 = new Label();
            lblTourDate = new Label();
            label5 = new Label();
            lblCardTitleTour = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStops).BeginInit();
            pnlHeader.SuspendLayout();
            pnlCardTour.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 125);
            label1.Name = "label1";
            label1.Size = new Size(35, 20);
            label1.TabIndex = 0;
            label1.Text = "Day";
            // 
            // dtpDay
            // 
            dtpDay.Checked = false;
            dtpDay.Format = DateTimePickerFormat.Short;
            dtpDay.Location = new Point(77, 121);
            dtpDay.Name = "dtpDay";
            dtpDay.ShowCheckBox = true;
            dtpDay.Size = new Size(250, 27);
            dtpDay.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(360, 125);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 2;
            label2.Text = "Theme";
            // 
            // cboTheme
            // 
            cboTheme.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTheme.FormattingEnabled = true;
            cboTheme.Location = new Point(420, 118);
            cboTheme.Name = "cboTheme";
            cboTheme.Size = new Size(151, 28);
            cboTheme.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(609, 125);
            label3.Name = "label3";
            label3.Size = new Size(74, 20);
            label3.TabIndex = 4;
            label3.Text = "Language";
            // 
            // cboLanguage
            // 
            cboLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLanguage.FormattingEnabled = true;
            cboLanguage.Location = new Point(689, 117);
            cboLanguage.Name = "cboLanguage";
            cboLanguage.Size = new Size(151, 28);
            cboLanguage.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 192);
            label4.Name = "label4";
            label4.Size = new Size(96, 20);
            label4.TabIndex = 6;
            label4.Text = "Max price (£)";
            // 
            // txtMaxPrice
            // 
            txtMaxPrice.Location = new Point(120, 189);
            txtMaxPrice.MaxLength = 7;
            txtMaxPrice.Name = "txtMaxPrice";
            txtMaxPrice.Size = new Size(125, 27);
            txtMaxPrice.TabIndex = 7;
            // 
            // chkStepFree
            // 
            chkStepFree.AutoSize = true;
            chkStepFree.Location = new Point(297, 194);
            chkStepFree.Name = "chkStepFree";
            chkStepFree.Size = new Size(125, 24);
            chkStepFree.TabIndex = 8;
            chkStepFree.Text = "Step-free only";
            chkStepFree.UseVisualStyleBackColor = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(462, 191);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(589, 191);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 10;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // dgvTours
            // 
            dgvTours.AllowUserToAddRows = false;
            dgvTours.AllowUserToDeleteRows = false;
            dgvTours.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTours.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTours.Columns.AddRange(new DataGridViewColumn[] { Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column8, Column9 });
            dgvTours.Location = new Point(21, 241);
            dgvTours.MultiSelect = false;
            dgvTours.Name = "dgvTours";
            dgvTours.ReadOnly = true;
            dgvTours.RowHeadersVisible = false;
            dgvTours.RowHeadersWidth = 51;
            dgvTours.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTours.Size = new Size(680, 200);
            dgvTours.TabIndex = 11;
            // 
            // Column1
            // 
            Column1.FillWeight = 170F;
            Column1.HeaderText = "Start";
            Column1.MinimumWidth = 6;
            Column1.Name = "Column1";
            Column1.ReadOnly = true;
            // 
            // Column2
            // 
            Column2.FillWeight = 200F;
            Column2.HeaderText = "Title";
            Column2.MinimumWidth = 6;
            Column2.Name = "Column2";
            Column2.ReadOnly = true;
            // 
            // Column3
            // 
            Column3.FillWeight = 110F;
            Column3.HeaderText = "Theme";
            Column3.MinimumWidth = 6;
            Column3.Name = "Column3";
            Column3.ReadOnly = true;
            Column3.Visible = false;
            // 
            // Column4
            // 
            Column4.FillWeight = 60F;
            Column4.HeaderText = "Mins";
            Column4.MinimumWidth = 6;
            Column4.Name = "Column4";
            Column4.ReadOnly = true;
            Column4.Visible = false;
            // 
            // Column5
            // 
            Column5.FillWeight = 90F;
            Column5.HeaderText = "Language";
            Column5.MinimumWidth = 6;
            Column5.Name = "Column5";
            Column5.ReadOnly = true;
            // 
            // Column6
            // 
            Column6.FillWeight = 75F;
            Column6.HeaderText = "Step-free";
            Column6.MinimumWidth = 6;
            Column6.Name = "Column6";
            Column6.ReadOnly = true;
            Column6.Visible = false;
            // 
            // Column7
            // 
            Column7.FillWeight = 85F;
            Column7.HeaderText = "Places left";
            Column7.MinimumWidth = 6;
            Column7.Name = "Column7";
            Column7.ReadOnly = true;
            // 
            // Column8
            // 
            Column8.FillWeight = 70F;
            Column8.HeaderText = "Price";
            Column8.MinimumWidth = 6;
            Column8.Name = "Column8";
            Column8.ReadOnly = true;
            // 
            // Column9
            // 
            Column9.FillWeight = 130F;
            Column9.HeaderText = "Guide";
            Column9.MinimumWidth = 6;
            Column9.Name = "Column9";
            Column9.ReadOnly = true;
            Column9.Visible = false;
            // 
            // lblCardTitleRoute
            // 
            lblCardTitleRoute.AutoSize = true;
            lblCardTitleRoute.Location = new Point(21, 446);
            lblCardTitleRoute.Name = "lblCardTitleRoute";
            lblCardTitleRoute.Size = new Size(204, 20);
            lblCardTitleRoute.TabIndex = 12;
            lblCardTitleRoute.Text = "What you will see on this tour";
            // 
            // dgvStops
            // 
            dgvStops.AllowUserToAddRows = false;
            dgvStops.AllowUserToDeleteRows = false;
            dgvStops.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStops.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStops.Columns.AddRange(new DataGridViewColumn[] { Column10, Column11, Column12 });
            dgvStops.Location = new Point(21, 481);
            dgvStops.MultiSelect = false;
            dgvStops.Name = "dgvStops";
            dgvStops.ReadOnly = true;
            dgvStops.RowHeadersVisible = false;
            dgvStops.RowHeadersWidth = 51;
            dgvStops.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStops.Size = new Size(680, 160);
            dgvStops.TabIndex = 13;
            // 
            // Column10
            // 
            Column10.FillWeight = 30F;
            Column10.HeaderText = "Stop";
            Column10.MinimumWidth = 6;
            Column10.Name = "Column10";
            Column10.ReadOnly = true;
            // 
            // Column11
            // 
            Column11.FillWeight = 200F;
            Column11.HeaderText = "Exhibit";
            Column11.MinimumWidth = 6;
            Column11.Name = "Column11";
            Column11.ReadOnly = true;
            // 
            // Column12
            // 
            Column12.HeaderText = "Room";
            Column12.MinimumWidth = 6;
            Column12.Name = "Column12";
            Column12.ReadOnly = true;
            // 
            // btnBookThisTour
            // 
            btnBookThisTour.Enabled = false;
            btnBookThisTour.Location = new Point(15, 340);
            btnBookThisTour.Name = "btnBookThisTour";
            btnBookThisTour.Size = new Size(330, 40);
            btnBookThisTour.TabIndex = 14;
            btnBookThisTour.Text = "Book this tour";
            btnBookThisTour.UseVisualStyleBackColor = true;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(985, 25);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 15;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            // 
            // lblCardTitleAssistant
            // 
            lblCardTitleAssistant.AutoSize = true;
            lblCardTitleAssistant.Location = new Point(21, 650);
            lblCardTitleAssistant.Name = "lblCardTitleAssistant";
            lblCardTitleAssistant.Size = new Size(239, 20);
            lblCardTitleAssistant.TabIndex = 16;
            lblCardTitleAssistant.Text = "Questions? Ask our virtual assistant";
            // 
            // txtQuestion
            // 
            txtQuestion.Location = new Point(21, 685);
            txtQuestion.Name = "txtQuestion";
            txtQuestion.Size = new Size(840, 27);
            txtQuestion.TabIndex = 17;
            // 
            // btnAsk
            // 
            btnAsk.Location = new Point(900, 683);
            btnAsk.Name = "btnAsk";
            btnAsk.Size = new Size(181, 34);
            btnAsk.TabIndex = 18;
            btnAsk.Text = "Ask";
            btnAsk.UseVisualStyleBackColor = true;
            // 
            // txtAnswer
            // 
            txtAnswer.Location = new Point(21, 723);
            txtAnswer.Multiline = true;
            txtAnswer.Name = "txtAnswer";
            txtAnswer.ReadOnly = true;
            txtAnswer.ScrollBars = ScrollBars.Vertical;
            txtAnswer.Size = new Size(1060, 60);
            txtAnswer.TabIndex = 19;
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(btnBack);
            pnlHeader.Controls.Add(lblSubheading);
            pnlHeader.Controls.Add(lblHeading);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1102, 80);
            pnlHeader.TabIndex = 20;
            // 
            // lblSubheading
            // 
            lblSubheading.AutoSize = true;
            lblSubheading.Location = new Point(22, 50);
            lblSubheading.Name = "lblSubheading";
            lblSubheading.Size = new Size(384, 20);
            lblSubheading.TabIndex = 1;
            lblSubheading.Text = "Browse our guided tours and see what each one includes";
            // 
            // lblHeading
            // 
            lblHeading.AutoSize = true;
            lblHeading.Location = new Point(20, 10);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(101, 20);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Find your tour";
            // 
            // pnlCardTour
            // 
            pnlCardTour.Controls.Add(btnBookThisTour);
            pnlCardTour.Controls.Add(lblCardTitlePrice);
            pnlCardTour.Controls.Add(label12);
            pnlCardTour.Controls.Add(lblTourGuide);
            pnlCardTour.Controls.Add(label11);
            pnlCardTour.Controls.Add(lblTourStepFree);
            pnlCardTour.Controls.Add(label10);
            pnlCardTour.Controls.Add(lblTourTheme);
            pnlCardTour.Controls.Add(label9);
            pnlCardTour.Controls.Add(lblTourLanguage);
            pnlCardTour.Controls.Add(label8);
            pnlCardTour.Controls.Add(lblTourLength);
            pnlCardTour.Controls.Add(label7);
            pnlCardTour.Controls.Add(lblTourTime);
            pnlCardTour.Controls.Add(label6);
            pnlCardTour.Controls.Add(lblTourDate);
            pnlCardTour.Controls.Add(label5);
            pnlCardTour.Controls.Add(lblCardTitleTour);
            pnlCardTour.Location = new Point(720, 241);
            pnlCardTour.Name = "pnlCardTour";
            pnlCardTour.Size = new Size(361, 400);
            pnlCardTour.TabIndex = 21;
            // 
            // lblCardTitlePrice
            // 
            lblCardTitlePrice.AutoSize = true;
            lblCardTitlePrice.Location = new Point(200, 288);
            lblCardTitlePrice.Name = "lblCardTitlePrice";
            lblCardTitlePrice.Size = new Size(15, 20);
            lblCardTitlePrice.TabIndex = 16;
            lblCardTitlePrice.Text = "-";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(15, 295);
            label12.Name = "label12";
            label12.Size = new Size(105, 20);
            label12.TabIndex = 15;
            label12.Text = "Price per adult";
            // 
            // lblTourGuide
            // 
            lblTourGuide.AutoSize = true;
            lblTourGuide.Location = new Point(120, 243);
            lblTourGuide.Name = "lblTourGuide";
            lblTourGuide.Size = new Size(15, 20);
            lblTourGuide.TabIndex = 14;
            lblTourGuide.Text = "-";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(15, 243);
            label11.Name = "label11";
            label11.Size = new Size(48, 20);
            label11.TabIndex = 13;
            label11.Text = "Guide";
            // 
            // lblTourStepFree
            // 
            lblTourStepFree.AutoSize = true;
            lblTourStepFree.Location = new Point(120, 215);
            lblTourStepFree.Name = "lblTourStepFree";
            lblTourStepFree.Size = new Size(15, 20);
            lblTourStepFree.TabIndex = 12;
            lblTourStepFree.Text = "-";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(15, 215);
            label10.Name = "label10";
            label10.Size = new Size(71, 20);
            label10.TabIndex = 11;
            label10.Text = "Step-free";
            // 
            // lblTourTheme
            // 
            lblTourTheme.AutoSize = true;
            lblTourTheme.Location = new Point(120, 187);
            lblTourTheme.Name = "lblTourTheme";
            lblTourTheme.Size = new Size(15, 20);
            lblTourTheme.TabIndex = 10;
            lblTourTheme.Text = "-";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(15, 187);
            label9.Name = "label9";
            label9.Size = new Size(54, 20);
            label9.TabIndex = 9;
            label9.Text = "Theme";
            // 
            // lblTourLanguage
            // 
            lblTourLanguage.AutoSize = true;
            lblTourLanguage.Location = new Point(120, 159);
            lblTourLanguage.Name = "lblTourLanguage";
            lblTourLanguage.Size = new Size(15, 20);
            lblTourLanguage.TabIndex = 8;
            lblTourLanguage.Text = "-";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(15, 159);
            label8.Name = "label8";
            label8.Size = new Size(74, 20);
            label8.TabIndex = 7;
            label8.Text = "Language";
            // 
            // lblTourLength
            // 
            lblTourLength.AutoSize = true;
            lblTourLength.Location = new Point(120, 131);
            lblTourLength.Name = "lblTourLength";
            lblTourLength.Size = new Size(15, 20);
            lblTourLength.TabIndex = 6;
            lblTourLength.Text = "-";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(15, 131);
            label7.Name = "label7";
            label7.Size = new Size(54, 20);
            label7.TabIndex = 5;
            label7.Text = "Length";
            // 
            // lblTourTime
            // 
            lblTourTime.AutoSize = true;
            lblTourTime.Location = new Point(120, 103);
            lblTourTime.Name = "lblTourTime";
            lblTourTime.Size = new Size(15, 20);
            lblTourTime.TabIndex = 4;
            lblTourTime.Text = "-";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 103);
            label6.Name = "label6";
            label6.Size = new Size(42, 20);
            label6.TabIndex = 3;
            label6.Text = "Time";
            // 
            // lblTourDate
            // 
            lblTourDate.AutoSize = true;
            lblTourDate.Location = new Point(120, 75);
            lblTourDate.Name = "lblTourDate";
            lblTourDate.Size = new Size(15, 20);
            lblTourDate.TabIndex = 2;
            lblTourDate.Text = "-";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 75);
            label5.Name = "label5";
            label5.Size = new Size(41, 20);
            label5.TabIndex = 1;
            label5.Text = "Date";
            // 
            // lblCardTitleTour
            // 
            lblCardTitleTour.Location = new Point(15, 12);
            lblCardTitleTour.Name = "lblCardTitleTour";
            lblCardTitleTour.Size = new Size(330, 62);
            lblCardTitleTour.TabIndex = 0;
            lblCardTitleTour.Text = "Choose a tour";
            // 
            // ToursForm
            // 
            AcceptButton = btnSearch;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1102, 813);
            Controls.Add(pnlCardTour);
            Controls.Add(pnlHeader);
            Controls.Add(txtAnswer);
            Controls.Add(btnAsk);
            Controls.Add(txtQuestion);
            Controls.Add(lblCardTitleAssistant);
            Controls.Add(dgvStops);
            Controls.Add(lblCardTitleRoute);
            Controls.Add(dgvTours);
            Controls.Add(btnClear);
            Controls.Add(btnSearch);
            Controls.Add(chkStepFree);
            Controls.Add(txtMaxPrice);
            Controls.Add(label4);
            Controls.Add(cboLanguage);
            Controls.Add(label3);
            Controls.Add(cboTheme);
            Controls.Add(label2);
            Controls.Add(dtpDay);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "ToursForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tours";
            Load += ToursForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTours).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvStops).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlCardTour.ResumeLayout(false);
            pnlCardTour.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker dtpDay;
        private Label label2;
        private ComboBox cboTheme;
        private Label label3;
        private ComboBox cboLanguage;
        private Label label4;
        private TextBox txtMaxPrice;
        private CheckBox chkStepFree;
        private Button btnSearch;
        private Button btnClear;
        private DataGridView dgvTours;
        private Label lblCardTitleRoute;
        private DataGridView dgvStops;
        private Button btnBookThisTour;
        private Button btnBack;
        private Label lblCardTitleAssistant;
        private TextBox txtQuestion;
        private Button btnAsk;
        private TextBox txtAnswer;
        private Panel pnlHeader;
        private Label lblSubheading;
        private Label lblHeading;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column4;
        private DataGridViewTextBoxColumn Column5;
        private DataGridViewTextBoxColumn Column6;
        private DataGridViewTextBoxColumn Column7;
        private DataGridViewTextBoxColumn Column8;
        private DataGridViewTextBoxColumn Column9;
        private Panel pnlCardTour;
        private Label lblCardTitleTour;
        private Label label7;
        private Label lblTourTime;
        private Label label6;
        private Label lblTourDate;
        private Label label5;
        private Label label11;
        private Label lblTourStepFree;
        private Label label10;
        private Label lblTourTheme;
        private Label label9;
        private Label lblTourLanguage;
        private Label label8;
        private Label lblTourLength;
        private Label lblTourGuide;
        private Label lblCardTitlePrice;
        private Label label12;
        private DataGridViewTextBoxColumn Column10;
        private DataGridViewTextBoxColumn Column11;
        private DataGridViewTextBoxColumn Column12;
    }
}