using MuseumTourManagement.Core.DataStructures;
using MuseumTourManagement.Data;

namespace MuseumTourManagement;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        //make the data classes and TourManager once and load every tour into the hash table
        TourManager manager;
        try
        {
            manager = new TourManager(new TourData(), new BookingData());
            manager.LoadTours();
        }
        catch (Exception ex)
        {
            //database not reachable so show why and close instead of crashing
            MessageBox.Show("Could not load the tours from the database.\n" + ex.Message,
                            "Museum Tour Management", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        Application.Run(new MainForm(manager));
    }    
}