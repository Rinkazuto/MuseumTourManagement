using System.Drawing;
using System.Windows.Forms;

namespace MuseumTourManagement.Forms
{
    //one colour theme for every form, so the whole app looks the same
    public static class Theme
    {
        //the museum colours
        private static readonly Color Cream = Color.FromArgb(249, 245, 234);
        private static readonly Color Brown = Color.FromArgb(110, 71, 40);
        private static readonly Color Tan = Color.FromArgb(200, 165, 111);
        private static readonly Color Grey = Color.FromArgb(214, 205, 190);
        private static readonly Color Red = Color.FromArgb(170, 49, 40);

        //colours the form and every control on it
        public static void Apply(Form form)
        {
            form.BackColor = Cream;
            ApplyTo(form.Controls);
        }

        //goes through the controls, and the controls inside them
        private static void ApplyTo(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is Button btn)
                {
                    StyleButton(btn);
                }
                else if (c is DataGridView dgv)
                {
                    StyleGrid(dgv);
                }
                else if (c is TabPage tab)
                {
                    tab.UseVisualStyleBackColor = false;
                    tab.BackColor = Cream;
                }
                ApplyTo(c.Controls);
            }
        }

        //white buttons to go back, red to cancel a booking, brown for the rest
        private static void StyleButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font(btn.Font, FontStyle.Bold);
            if (btn.Text == "Back" || btn.Text == "Clear" || btn.Text == "Cancel" || btn.Text == "Exit")
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Brown;
                btn.FlatAppearance.BorderColor = Brown;
                return;
            }
            Color colour = Brown;
            if (btn.Text == "Cancel booking")
            {
                colour = Red;
            }
            btn.ForeColor = Color.White;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = btn.Enabled ? colour : Grey;
            //a button that is turned off goes grey, and gets its colour back when turned on
            btn.EnabledChanged += (sender, e) => btn.BackColor = btn.Enabled ? colour : Grey;
        }

        //brown headers, cream on every other row, tan for the selected row
        private static void StyleGrid(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BackgroundColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Brown;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Brown;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font(dgv.Font, FontStyle.Bold);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Cream;
            dgv.DefaultCellStyle.SelectionBackColor = Tan;
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
        }
    }
}