using MuseumTourManagement.Core.DataStructures;

namespace MuseumTourManagement;

public partial class MainForm : Form
{
    //the one TourManager made in Program.cs, passed on to every form this opens
    private readonly TourManager _manager;

    public MainForm(TourManager manager)
    {
        InitializeComponent();
        _manager = manager;
    }
}
