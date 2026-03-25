using System;
using System.Drawing;
using System.Windows.Forms;

namespace GreenLife.UI
{
    public static class ThemeManager
    {
        public static readonly Color PrimaryColor = ColorTranslator.FromHtml("#27ae60"); // Emerald Green
        public static readonly Color SecondaryColor = ColorTranslator.FromHtml("#2ecc71"); // Lighter Green
        public static readonly Color BackgroundColor = ColorTranslator.FromHtml("#F9FAFB"); // Very Light Gray
        public static readonly Color TextColor = ColorTranslator.FromHtml("#2c3e50"); // Dark Gray/Blue
        public static readonly Color FormBackgroundColor = ColorTranslator.FromHtml("#FFFFFF"); // White
        
        public static readonly Font MainFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font BoldFont = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font TitleFont = new Font("Segoe UI", 14F, FontStyle.Bold);

        public static void ApplyTheme(Form form)
        {
            form.BackColor = FormBackgroundColor;
            form.Font = MainFont;
            form.ForeColor = TextColor;
            form.ShowIcon = false;
            
            form.Paint += (s, e) => {
                var rect = form.ClientRectangle;
                if (rect.Width > 0 && rect.Height > 0)
                {
                    using (var b = new System.Drawing.Drawing2D.LinearGradientBrush(rect, ColorTranslator.FromHtml("#c8f7c5"), Color.White, 45F))
                        e.Graphics.FillRectangle(b, rect);
                }
            };
            
            ApplyToControls(form.Controls);
        }

        private static void ApplyToControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = PrimaryColor;
                    btn.ForeColor = Color.White;
                    btn.Font = BoldFont;
                    btn.Cursor = Cursors.Hand;
                    
                    // Hover effects
                    btn.MouseEnter += (s, e) => btn.BackColor = SecondaryColor;
                    btn.MouseLeave += (s, e) => btn.BackColor = PrimaryColor;
                }
                else if (control is Label lbl)
                {
                    lbl.ForeColor = TextColor;
                    if (lbl.Font.Size >= 14 || lbl.Text.Contains("GreenLife"))
                        lbl.Font = TitleFont;
                    else
                        lbl.Font = MainFont;
                }
                else if (control is TextBox txt)
                {
                    txt.BorderStyle = BorderStyle.FixedSingle;
                    txt.Font = MainFont;
                    txt.BackColor = Color.White;
                    txt.ForeColor = TextColor;
                }
                else if (control is DataGridView dgv)
                {
                    dgv.BackgroundColor = FormBackgroundColor;
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                    dgv.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#e8f8f5");
                    dgv.DefaultCellStyle.SelectionForeColor = TextColor;
                    dgv.DefaultCellStyle.Font = MainFont;
                    dgv.DefaultCellStyle.BackColor = FormBackgroundColor;
                    dgv.DefaultCellStyle.ForeColor = TextColor;
                    
                    dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = PrimaryColor;
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.ColumnHeadersDefaultCellStyle.Font = BoldFont;
                    dgv.EnableHeadersVisualStyles = false;
                    
                    dgv.RowHeadersVisible = false;
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F9FAFB");
                    dgv.GridColor = ColorTranslator.FromHtml("#ecf0f1");
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgv.AllowUserToResizeRows = false;
                }
                else if (control is TabControl tab)
                {
                    tab.Font = BoldFont;
                }
                else if (control is Panel || control is TabPage)
                {
                    control.BackColor = FormBackgroundColor;
                }

                if (control.HasChildren)
                {
                    ApplyToControls(control.Controls);
                }
            }
        }
    }
}
