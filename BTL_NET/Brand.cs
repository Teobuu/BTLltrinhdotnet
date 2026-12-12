using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

namespace BTL_NET
{
    internal static class Brand
    {
        public static readonly Color NavyBlue = Color.FromArgb(17, 44, 74);         // #112C4A
        public static readonly Color PrimaryBlue = Color.FromArgb(40, 120, 184);    // #2878B8
        public static readonly Color LightBlue = Color.FromArgb(220, 238, 255);     // #DCEEFF
        public static readonly Color White = Color.White;                           // #FFFFFF
        public static readonly Color Background = Color.FromArgb(240, 244, 248);    // #F0F4F8
        public static readonly Color BorderGray = Color.FromArgb(213, 222, 232);    // #D5DEE8
        public static readonly Color TextPrimary = Color.FromArgb(38, 54, 74);      // #26364A
        public static readonly Color TextSecondary = Color.FromArgb(100, 116, 139); // #64748B
        public static readonly Color Danger = Color.FromArgb(200, 40, 40);

        public static readonly Font FormTitle = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Pixel);
        public static readonly Font PanelTitle = new Font("Segoe UI Semibold", 14F, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font Body = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font BodyBold = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Pixel);
        public static readonly Font ButtonFont = new Font("Segoe UI Semibold", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font LabelFont = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font NoteFont = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font GridFont = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font GridHeader = new Font("Segoe UI Semibold", 11F, FontStyle.Regular, GraphicsUnit.Pixel);
        public static readonly Font GridSelected = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Pixel);

        public static void Apply(Control goc)
        {
            goc.BackColor = Background;
            goc.ForeColor = TextPrimary;
            goc.Font = Body;
            foreach (Control c in goc.Controls)
            {
                Style(c);
            }
        }

        private static void Style(Control c)
        {
            string vaiTro = Convert.ToString(c.Tag);

            if (c is Label)
            {
                Label nhan = (Label)c;
                switch (vaiTro)
                {
                    case "title":
                        nhan.Font = FormTitle; nhan.ForeColor = NavyBlue; break;
                    case "panel-title":
                        nhan.Font = PanelTitle; nhan.ForeColor = NavyBlue; break;
                    case "note":
                        nhan.Font = NoteFont; nhan.ForeColor = TextSecondary; break;
                    case "muted":
                        nhan.Font = LabelFont; nhan.ForeColor = TextSecondary; break;
                    case "value":
                        nhan.Font = BodyBold; nhan.ForeColor = TextPrimary; break;
                    default:
                        nhan.Font = LabelFont; nhan.ForeColor = TextPrimary; break;
                }
            }
            else if (c is Button)
            {
                Button nut = (Button)c;
                nut.FlatStyle = FlatStyle.Flat;
                nut.UseVisualStyleBackColor = false;
                nut.Font = ButtonFont;
                nut.Cursor = Cursors.Hand;
                nut.FlatAppearance.BorderColor = BorderGray;
                SetButtonState(nut, nut.Enabled);
            }
            else if (c is DataGridView)
            {
                StyleGrid((DataGridView)c);
                return;
            }
            else if (c is GroupBox)
            {
                GroupBox grp = (GroupBox)c;
                grp.Font = (vaiTro == "sub") ? LabelFont : PanelTitle;
                grp.ForeColor = NavyBlue;
                grp.BackColor = White;
            }
            else if (c is TextBoxBase || c is ComboBox || c is NumericUpDown)
            {
                c.Font = Body;
                c.ForeColor = TextPrimary;
            }
            else if (c is RadioButton || c is CheckBox)
            {
                c.Font = LabelFont;
                c.ForeColor = TextPrimary;
            }
            else if (c is TabPage)
            {
                c.BackColor = Background;
            }
            else if (c is Panel)
            {
                Panel khung = (Panel)c;
                if (vaiTro == "card")
                {
                    khung.BackColor = White;
                    GanVien(khung);
                }
                else if (vaiTro == "stat")
                {
                    khung.BackColor = LightBlue;
                    GanVien(khung);
                }
                else
                {
                    khung.BackColor = Background;
                }
            }

            foreach (Control con in c.Controls)
            {
                Style(con);
            }
        }

        public static void SetButtonState(Button nut, bool bat)
        {
            nut.Enabled = bat;
            Color nen;
            Color chu;
            int vien;

            if (!bat)
            {
                nen = BorderGray;
                chu = TextSecondary;
                vien = 0;
            }
            else
            {
                switch (Convert.ToString(nut.Tag))
                {
                    case "outline":
                        nen = White; chu = NavyBlue; vien = 1; break;
                    case "danger":
                        nen = White; chu = Danger; vien = 1; break;
                    case "accent":
                        nen = PrimaryBlue; chu = White; vien = 0; break;
                    default:
                        nen = NavyBlue; chu = White; vien = 0; break;
                }
            }

            nut.BackColor = nen;
            nut.ForeColor = chu;
            nut.FlatAppearance.BorderSize = vien;

            PropertyInfo propIconColor = nut.GetType().GetProperty("IconColor");
            if (propIconColor != null && propIconColor.CanWrite)
            {
                propIconColor.SetValue(nut, chu, null);
            }
        }

        public static void StyleGrid(DataGridView luoi)
        {
            luoi.BackgroundColor = White;
            luoi.BorderStyle = BorderStyle.FixedSingle;
            luoi.GridColor = BorderGray;
            luoi.CellBorderStyle = DataGridViewCellBorderStyle.Single;
            luoi.RowHeadersVisible = false;
            luoi.RowTemplate.Height = 30;

            luoi.EnableHeadersVisualStyles = false;
            luoi.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            luoi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            luoi.ColumnHeadersHeight = 32;
            luoi.ColumnHeadersDefaultCellStyle.BackColor = NavyBlue;
            luoi.ColumnHeadersDefaultCellStyle.ForeColor = White;
            luoi.ColumnHeadersDefaultCellStyle.SelectionBackColor = NavyBlue;
            luoi.ColumnHeadersDefaultCellStyle.SelectionForeColor = White;
            luoi.ColumnHeadersDefaultCellStyle.Font = GridHeader;

            luoi.DefaultCellStyle.BackColor = White;
            luoi.DefaultCellStyle.ForeColor = TextPrimary;
            luoi.DefaultCellStyle.Font = GridFont;
            luoi.DefaultCellStyle.SelectionBackColor = LightBlue;
            luoi.DefaultCellStyle.SelectionForeColor = NavyBlue;

            luoi.CellFormatting -= Luoi_CellFormatting;
            luoi.CellFormatting += Luoi_CellFormatting;
        }

        private static void Luoi_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView luoi = (DataGridView)sender;
            if (e.RowIndex >= 0 && e.RowIndex < luoi.Rows.Count && luoi.Rows[e.RowIndex].Selected)
            {
                e.CellStyle.Font = GridSelected;
            }
        }

        private static void GanVien(Panel khung)
        {
            khung.Paint -= VeVienKhung;
            khung.Paint += VeVienKhung;
            khung.Invalidate();
        }

        private static void VeVienKhung(object sender, PaintEventArgs e)
        {
            Control khung = (Control)sender;
            using (Pen but = new Pen(BorderGray))
            {
                e.Graphics.DrawRectangle(but, 0, 0, khung.Width - 1, khung.Height - 1);
            }
        }
    }
}