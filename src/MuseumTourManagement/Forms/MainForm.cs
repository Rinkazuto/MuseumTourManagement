using MuseumTourManagement.Core.DataStructures;
using MuseumTourManagement.Forms;

namespace MuseumTourManagement;

public partial class MainForm : Form
{
    //the one TourManager made in Program.cs, passed on to every form this opens
    private readonly TourManager _manager;

    public MainForm(TourManager manager)
    {
        InitializeComponent();
        Theme.Apply(this);
        _manager = manager;
        btnBrowseTours.Click += btnBrowseTours_Click;
        btnBookTour.Click += btnBookTour_Click;
        btnManageBookings.Click += btnManageBookings_Click;
        btnAdmin.Click += btnAdmin_Click;
        btnExit.Click += btnExit_Click;
    }

    //opens ToursForm and waits until it is closed
    private void btnBrowseTours_Click(object? sender, EventArgs e)
    {
        using (ToursForm form = new ToursForm(_manager))
        {
            form.ShowDialog(this);
        }
    }

    //opens BookingForm on the first tour that can be booked
    private void btnBookTour_Click(object? sender, EventArgs e)
    {
        using (BookingForm form = new BookingForm(_manager))
        {
            form.ShowDialog(this);
        }
    }

    //opens ManageBookingsForm to find or cancel a booking
    private void btnManageBookings_Click(object? sender, EventArgs e)
    {
        using (ManageBookingsForm form = new ManageBookingsForm(_manager))
        {
            form.ShowDialog(this);
        }
    }

    //opens AdminForm for staff to add, edit, cancel and remove tours
    private void btnAdmin_Click(object? sender, EventArgs e)
    {
        using (AdminForm form = new AdminForm(_manager))
        {
            form.ShowDialog(this);
        }
    }

    //closes the main menu, which ends the program
    private void btnExit_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
