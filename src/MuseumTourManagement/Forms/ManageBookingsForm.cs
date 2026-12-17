using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Globalization;
using MuseumTourManagement.Core.DataStructures;
using MuseumTourManagement.Core.Models;

namespace MuseumTourManagement.Forms
{
    public partial class ManageBookingsForm : Form
    {
        private readonly TourManager _tourManager;
        //the booking found by the last search, null when nothing is shown
        private Booking? _booking = null;

        public ManageBookingsForm(TourManager tourManager)
        {
            InitializeComponent();
            Theme.Apply(this);
            _tourManager = tourManager;
            //pressing Enter in the booking ID box clicks Find
            AcceptButton = btnFind;
            btnBack.Click += btnBack_Click;
            btnFind.Click += btnFind_Click;
            btnCancelBooking.Click += btnCancelBooking_Click;
            //the cursor starts in the booking ID box
            ActiveControl = txtBookingId;
            //a dash in every detail until a booking is found
            ClearDetails();
        }

        //closes the form and goes back to the main menu
        private void btnBack_Click(object? sender, EventArgs e)
        {
            Close();
        }

        //looks up the booking ID typed by the visitor
        private void btnFind_Click(object? sender, EventArgs e)
        {
            ClearDetails();
            //the ID must be a whole number above 0
            if (!int.TryParse(txtBookingId.Text.Trim(), out int bookingId) || bookingId < 1)
            {
                MessageBox.Show("Please enter a booking ID that is a whole number above 0.", "Manage bookings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBookingId.Focus();
                return;
            }
            try
            {
                _booking = _tourManager.GetBooking(bookingId);
                ShowDetails(_booking);
            }
            catch (KeyNotFoundException)
            {
                MessageBox.Show("Booking not found.", "Manage bookings", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not look up the booking. Please try again.", "Manage bookings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //cancels the booking shown, after the visitor says yes
        private void btnCancelBooking_Click(object? sender, EventArgs e)
        {
            if (_booking == null)
            {
                return;
            }
            DialogResult answer = MessageBox.Show("Cancel booking " + _booking.BookingId + " for " + _booking.VisitorName + "?", "Manage bookings", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                return;
            }
            try
            {
                _tourManager.CancelBooking(_booking.BookingId, DateTime.Now);
                //read it again so the status shows cancelled and the button turns off
                _booking = _tourManager.GetBooking(_booking.BookingId);
                ShowDetails(_booking);
                MessageBox.Show("Booking cancelled.", "Manage bookings", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                //for example "Too late to cancel" within 24 hours of the tour
                MessageBox.Show(ex.Message + ".", "Manage bookings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception)
            {
                MessageBox.Show("Could not cancel the booking. Please try again.", "Manage bookings", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //shows a price with the pound sign and 2 decimals, like ToursForm
        private static string Money(decimal amount)
        {
            return "\u00A3" + amount.ToString("0.00", CultureInfo.InvariantCulture);
        }

        //puts the booking and its tour into the read-only boxes
        private void ShowDetails(Booking b)
        {
            Tour t = _tourManager.GetTour(b.TourId);
            txtVisitorName.Text = b.VisitorName;
            txtEmail.Text = b.VisitorEmail;
            txtTour.Text = t.Title;
            txtStartTime.Text = t.StartTime.ToString("ddd dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            txtAdultsChildren.Text = b.Adults + " / " + b.Children;
            txtStudentsSeniors.Text = b.Students + " / " + b.Seniors;
            txtTotalPrice.Text = Money(b.TotalPrice);
            txtStatus.Text = b.Status;
            //only a confirmed booking can be cancelled
            btnCancelBooking.Enabled = b.Status == "Confirmed";
        }

        //shows a dash in every detail before a new search
        private void ClearDetails()
        {
            _booking = null;
            txtVisitorName.Text = "-";
            txtEmail.Text = "-";
            txtTour.Text = "-";
            txtStartTime.Text = "-";
            txtAdultsChildren.Text = "-";
            txtStudentsSeniors.Text = "-";
            txtTotalPrice.Text = "-";
            txtStatus.Text = "-";
            btnCancelBooking.Enabled = false;
        }
    }
}