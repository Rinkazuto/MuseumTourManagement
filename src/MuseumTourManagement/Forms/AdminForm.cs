using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Globalization;
using MuseumTourManagement.Core.DataStructures;
using MuseumTourManagement.Core.Models;
using MuseumTourManagement.Data;
using System.Security.Cryptography;
using System.Text;

namespace MuseumTourManagement.Forms
{
    public partial class AdminForm : Form
    {
        private readonly TourManager _tourManager;
        //for the guide names and the guide dropdown
        private readonly GuideData _guideData = new GuideData();
        //every guide, read once when the form opens
        private Guide[] _guides = new Guide[0];
        //the tour shown in the boxes, 0 when adding a new tour
        private int _selectedTourId = 0;
        //sha-256 hash of the staff password, the password itself is only in the README
        private const string StaffPasswordHash = "69CDB19AFAB1395548510EB98D52AF24BE07F864D6BB3E7FD2C68ADEBBF8C910";

        public AdminForm(TourManager tourManager)
        {
            InitializeComponent();
            Theme.Apply(this);
            _tourManager = tourManager;
            btnBack.Click += btnBack_Click;
            Load += AdminForm_Load;
            dgvTours.SelectionChanged += dgvTours_SelectionChanged;
            btnAdd.Click += btnAdd_Click;
            btnClear.Click += btnClear_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnCancelTour.Click += btnCancelTour_Click;
            btnRemove.Click += btnRemove_Click;
            btnLogin.Click += btnLogin_Click;
            btnLoginBack.Click += btnBack_Click;
            //the tours stay hidden until the right password is typed
            tabAdmin.Visible = false;
            //enter presses OK and esc presses the panel's Back
            AcceptButton = btnLogin;
            CancelButton = btnLoginBack;
        }

        //closes the form and goes back to the main menu
        private void btnBack_Click(object? sender, EventArgs e)
        {
            Close();
        }

        //checks the password and shows the tours if it is right
        private void btnLogin_Click(object? sender, EventArgs e)
        {
            if (txtPassword.Text == "")
            {
                MessageBox.Show("Please type the password.", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }
            //hash what was typed and compare it with the stored hash
            byte[] bytes = Encoding.UTF8.GetBytes(txtPassword.Text);
            string hash = Convert.ToHexString(SHA256.HashData(bytes));
            if (hash != StaffPasswordHash)
            {
                MessageBox.Show("Wrong password.", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }
            //right password: hide the panel and show the tours
            pnlLogin.Visible = false;
            tabAdmin.Visible = true;
            //enter no longer presses OK and esc now presses the tours' Back
            AcceptButton = null;
            CancelButton = btnBack;
            //start with empty boxes and no tour picked
            ClearBoxes();
        }

        //sets up the grid and the guide dropdown, then shows every tour
        private void AdminForm_Load(object? sender, EventArgs e)
        {
            dgvTours.Columns.Add("colId", "ID");
            dgvTours.Columns.Add("colTitle", "Title");
            dgvTours.Columns.Add("colStart", "Start");
            dgvTours.Columns.Add("colGuide", "Guide");
            dgvTours.Columns.Add("colStatus", "Status");
            dgvTours.Columns[0].FillWeight = 30;
            dgvTours.Columns[1].FillWeight = 150;
            dgvTours.Columns[2].FillWeight = 130;
            dgvTours.Columns[4].FillWeight = 85;
            //the tours must stay in time order, sorted with our merge sort
            foreach (DataGridViewColumn col in dgvTours.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            try
            {
                _guides = _guideData.GetGuides();
            }
            catch (Exception)
            {
                MessageBox.Show("The guides could not be loaded. Please try again.", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //the dropdown shows the guide's name but gives back the guide's ID
            cboGuide.DisplayMember = "GuideName";
            cboGuide.ValueMember = "GuideId";
            cboGuide.DataSource = _guides;
            LoadGrid();
            ClearBoxes();
            //the cursor starts in the password box
            ActiveControl = txtPassword;
        }

        //shows every tour, cancelled ones too, in time order
        private void LoadGrid()
        {
            dgvTours.Rows.Clear();
            Tour[] tours = _tourManager.GetAllTours();
            for (int i = 0; i < tours.Length; i++)
            {
                Tour t = tours[i];
                dgvTours.Rows.Add(t.TourId, t.Title, t.StartTime.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture), GuideName(t.GuideId), t.Status);
            }
            dgvTours.ClearSelection();
        }

        private void dgvTours_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvTours.SelectedRows.Count == 0)
            {
                return;
            }
            int id = Convert.ToInt32(dgvTours.SelectedRows[0].Cells[0].Value);
            try
            {
                FillBoxes(_tourManager.GetTour(id));
            }
            catch (Exception)
            {
                MessageBox.Show("This tour could not be shown. Please try again.", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //reads the boxes into a new Tour object, or null if no guide is chosen
        private Tour? ReadBoxes()
        {
            if (cboGuide.SelectedIndex < 0)
            {
                MessageBox.Show("Please choose a guide.", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboGuide.Focus();
                return null;
            }
            DateTime v = dtpStart.Value;
            Tour t = new Tour();
            t.TourId = _selectedTourId;
            t.Title = txtTitle.Text.Trim();
            t.Theme = txtTheme.Text.Trim();
            t.Language = txtLanguage.Text.Trim();
            //the seconds are dropped so the time is exactly what was chosen
            t.StartTime = new DateTime(v.Year, v.Month, v.Day, v.Hour, v.Minute, 0);
            t.DurationMinutes = (int)nudDuration.Value;
            t.GuideId = Convert.ToInt32(cboGuide.SelectedValue);
            t.Capacity = (int)nudCapacity.Value;
            t.Price = nudPrice.Value;
            t.StepFree = chkStepFree.Checked;
            return t;
        }

        //shows TourManager's message when a rule is broken, or a general message for anything else
        private void ShowError(Exception ex)
        {
            if (ex is ArgumentException || ex is InvalidOperationException || ex is KeyNotFoundException)
            {
                MessageBox.Show(ex.Message + ".", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("The database could not be updated. Please try again.", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //adds the tour in the boxes as a new tour
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            Tour? t = ReadBoxes();
            if (t == null)
            {
                return;
            }
            try
            {
                _tourManager.AddTour(t, DateTime.Now);
                LoadGrid();
                ClearBoxes();
                MessageBox.Show("Tour added with ID " + t.TourId + ".", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        //saves the changes made to the chosen tour
        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedTourId == 0)
            {
                return;
            }
            Tour? t = ReadBoxes();
            if (t == null)
            {
                return;
            }
            try
            {
                _tourManager.UpdateTour(t, DateTime.Now);
                LoadGrid();
                FillBoxes(_tourManager.GetTour(t.TourId));
                MessageBox.Show("Tour updated.", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        //cancels the chosen tour, it stays in the list with the status Cancelled
        private void btnCancelTour_Click(object? sender, EventArgs e)
        {
            int id = _selectedTourId;
            if (id == 0)
            {
                return;
            }
            DialogResult answer = MessageBox.Show("Cancel tour " + id + " (" + txtTitle.Text + ")?\nThis cannot be undone.", "Admin", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                return;
            }
            try
            {
                _tourManager.CancelTour(id, DateTime.Now);
                LoadGrid();
                FillBoxes(_tourManager.GetTour(id));
                MessageBox.Show("Tour cancelled.", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        //removes the chosen tour for good, only allowed when it has no bookings or stops
        private void btnRemove_Click(object? sender, EventArgs e)
        {
            int id = _selectedTourId;
            if (id == 0)
            {
                return;
            }
            DialogResult answer = MessageBox.Show("Remove tour " + id + " (" + txtTitle.Text + ") for good?\nThis cannot be undone.", "Admin", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
            {
                return;
            }
            try
            {
                _tourManager.RemoveTour(id);
                LoadGrid();
                ClearBoxes();
                MessageBox.Show("Tour removed.", "Admin", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        //empties the boxes, ready for a new tour
        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearBoxes();
        }

        //the guide's name for the grid, or "-" if the guide is not found, like ToursForm
        private string GuideName(int guideId)
        {
            for (int i = 0; i < _guides.Length; i++)
            {
                if (_guides[i].GuideId == guideId)
                {
                    return _guides[i].GuideName;
                }
            }
            return "-";
        }

        //turns the buttons on or off for adding a new tour or editing a chosen one
        private void SetButtons()
        {
            bool picked = _selectedTourId != 0;
            btnAdd.Enabled = !picked;
            btnUpdate.Enabled = picked;
            //only a scheduled tour can be cancelled
            btnCancelTour.Enabled = picked && txtStatus.Text == "Scheduled";
            btnRemove.Enabled = picked;
        }

        //puts a tour into the boxes so it can be edited
        private void FillBoxes(Tour t)
        {
            _selectedTourId = t.TourId;
            txtTourId.Text = t.TourId.ToString();
            txtTitle.Text = t.Title;
            txtTheme.Text = t.Theme;
            txtLanguage.Text = t.Language;
            dtpStart.Value = t.StartTime;
            nudDuration.Value = t.DurationMinutes;
            cboGuide.SelectedValue = t.GuideId;
            nudCapacity.Value = t.Capacity;
            lblBooked.Text = "Booked: " + t.BookedCount;
            nudPrice.Value = t.Price;
            chkStepFree.Checked = t.StepFree;
            txtStatus.Text = t.Status;
            SetButtons();
        }

        //empties the boxes, ready to add a new tour
        private void ClearBoxes()
        {
            _selectedTourId = 0;
            txtTourId.Text = "(new)";
            txtTitle.Text = "";
            txtTheme.Text = "";
            txtLanguage.Text = "";
            //a sensible start: tomorrow at 10:00
            dtpStart.Value = DateTime.Today.AddDays(1).AddHours(10);
            nudDuration.Value = 60;
            cboGuide.SelectedIndex = -1;
            nudCapacity.Value = 20;
            lblBooked.Text = "Booked: 0";
            nudPrice.Value = 10;
            chkStepFree.Checked = false;
            txtStatus.Text = "";
            dgvTours.ClearSelection();
            SetButtons();
            txtTitle.Focus();
        }
    }
}