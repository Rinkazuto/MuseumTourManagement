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
        private static readonly Color DarkBrown = Color.FromArgb(74, 46, 25);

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
                    tab.BackColor = Color.White;
                }
                else if (c is Panel pnl)
                {
                    StylePanel(pnl);
                }
                else if (c is Label lbl)
                {
                    StyleLabel(lbl);
                }
                else if (c is TextBox txt && txt.ReadOnly && txt.Parent != null && txt.Parent.Name.StartsWith("pnlCard"))
                {
                    //a read-only box on a card looks like plain text
                    txt.BorderStyle = BorderStyle.None;
                    txt.BackColor = Color.White;
                }
                ApplyTo(c.Controls);
            }
        }

        //white buttons to go back, red to cancel a booking, brown for the rest
        private static void StyleButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font = new Font(btn.Font, FontStyle.Bold);
            if (btn.Text == "Back" || btn.Text == "Clear" || btn.Text == "Cancel" || btn.Text == "Exit" || btn.Text == "Admin")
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

        //the brown band at the top and the white cards, picked by the start of their name
        private static void StylePanel(Panel pnl)
        {
            if (pnl.Name.StartsWith("pnlHeader"))
            {
                pnl.BackColor = DarkBrown;
                //mirror writing behind the header, as Leonardo wrote in his notebooks
                pnl.BackgroundImage = Properties.Resources.header_pattern;
                pnl.BackgroundImageLayout = ImageLayout.None;
                //a thin tan line along the bottom of the header
                Panel line = new Panel();
                line.Dock = DockStyle.Bottom;
                line.Height = 3;
                line.BackColor = Tan;
                pnl.Controls.Add(line);
            }
            else if (pnl.Name.StartsWith("pnlCard"))
            {
                pnl.BackColor = Color.White;
                pnl.BorderStyle = BorderStyle.FixedSingle;
            }
        }

        //serif titles for the header and the cards, a light colour for the line under the header title
        private static void StyleLabel(Label lbl)
        {
            if (lbl.Name.StartsWith("lblHeading"))
            {
                lbl.BackColor = Color.Transparent;
                lbl.Font = new Font("Georgia", 20F);
                lbl.ForeColor = Color.White;
            }
            else if (lbl.Name.StartsWith("lblSubheading"))
            {
                lbl.BackColor = Color.Transparent;
                lbl.ForeColor = Cream;
            }
            else if (lbl.Name.StartsWith("lblCardTitle"))
            {
                lbl.Font = new Font("Georgia", 14F);
                lbl.ForeColor = DarkBrown;
            }
        }
    }
}