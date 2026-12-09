using System;
using System.Drawing;
using System.Windows.Forms;

namespace LiSpect
{
    // ComboBox escuro (lista e caixa fechada)
    public class DarkCombo : ComboBox
    {
        public DarkCombo()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            DropDownStyle = ComboBoxStyle.DropDownList;
            FlatStyle = FlatStyle.Flat;
            BackColor = UI.Panel;
            ForeColor = UI.Text;
            ItemHeight = UI.S(22);
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            bool edit = (e.State & DrawItemState.ComboBoxEdit) != 0;
            bool sel = !edit && (e.State & DrawItemState.Selected) != 0;
            Color bg = sel ? Color.FromArgb(51, 65, 85) : UI.Panel;
            using (SolidBrush b = new SolidBrush(bg)) e.Graphics.FillRectangle(b, e.Bounds);
            if (e.Index < 0 || e.Index >= Items.Count) return;
            TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), Font,
                new Rectangle(e.Bounds.X + UI.S(4), e.Bounds.Y, e.Bounds.Width - UI.S(4), e.Bounds.Height),
                UI.Text, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPrefix);
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == 0xF && DropDownStyle == ComboBoxStyle.DropDownList) // WM_PAINT: pinta toda a caixa fechada no tema escuro
            {
                using (Graphics g = Graphics.FromHwnd(Handle))
                {
                    int w = SystemInformation.VerticalScrollBarWidth;
                    using (SolidBrush bg = new SolidBrush(UI.Panel))
                        g.FillRectangle(bg, 0, 0, Width, Height);

                    string label = SelectedIndex >= 0 && SelectedIndex < Items.Count
                        ? GetItemText(Items[SelectedIndex])
                        : Text;
                    Rectangle tr = new Rectangle(UI.S(6), 1, Width - w - UI.S(8), Height - 2);
                    TextRenderer.DrawText(g, label, Font, tr, UI.Text,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                    Rectangle btn = new Rectangle(Width - w - 1, 1, w, Height - 2);
                    int cx = btn.X + btn.Width / 2, cy = btn.Y + btn.Height / 2;
                    int s = UI.S(4);
                    using (SolidBrush a = new SolidBrush(UI.Dim))
                        g.FillPolygon(a, new Point[] { new Point(cx - s, cy - s / 2), new Point(cx + s, cy - s / 2), new Point(cx, cy + s / 2 + 1) });

                    Color borderColor = Focused ? Color.FromArgb(100, 116, 139) : UI.Border;
                    using (Pen p = new Pen(borderColor))
                        g.DrawRectangle(p, 0, 0, Width - 1, Height - 1);
                }
            }
        }
    }

    // Caixa de mensagem no tema escuro
    public static class DarkMsg
    {
        public static DialogResult Show(string text) { return Show(null, text, "LiSpect", MessageBoxButtons.OK, MessageBoxIcon.None); }
        public static DialogResult Show(string text, string caption) { return Show(null, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None); }
        public static DialogResult Show(string text, string caption, MessageBoxButtons b, MessageBoxIcon i) { return Show(null, text, caption, b, i); }
        public static DialogResult Show(IWin32Window owner, string text, string caption) { return Show(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None); }

        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            using (Form f = new Form())
            {
                UI.DarkForm(f, caption, 400, 160);
                f.TopMost = true;
                int pad = UI.S(18), w = UI.S(400);
                Label l = new Label();
                l.Text = text;
                l.ForeColor = UI.Text;
                l.AutoSize = false;
                l.Location = new Point(pad, pad);
                Size ps = l.GetPreferredSize(new Size(w - pad * 2, 0));
                l.Size = new Size(w - pad * 2, Math.Max(ps.Height, UI.S(24)));
                f.Controls.Add(l);
                int y = pad + l.Height + UI.S(20);

                string[] names; DialogResult[] results;
                switch (buttons)
                {
                    case MessageBoxButtons.YesNo:
                        names = new string[] { "Sim", "N\u00e3o" }; results = new DialogResult[] { DialogResult.Yes, DialogResult.No }; break;
                    case MessageBoxButtons.YesNoCancel:
                        names = new string[] { "Sim", "N\u00e3o", "Cancelar" }; results = new DialogResult[] { DialogResult.Yes, DialogResult.No, DialogResult.Cancel }; break;
                    case MessageBoxButtons.OKCancel:
                        names = new string[] { "OK", "Cancelar" }; results = new DialogResult[] { DialogResult.OK, DialogResult.Cancel }; break;
                    default:
                        names = new string[] { "OK" }; results = new DialogResult[] { DialogResult.OK }; break;
                }
                int bw = UI.S(96), bh = UI.S(30), gap = UI.S(8);
                int x = w - pad - bw;
                for (int i = names.Length - 1; i >= 0; i--)
                {
                    Button b = UI.Btn(names[i], i == 0);
                    b.Size = new Size(bw, bh);
                    b.Location = new Point(x, y);
                    b.DialogResult = results[i];
                    f.Controls.Add(b);
                    if (i == 0) f.AcceptButton = b;
                    if (results[i] == DialogResult.Cancel || (names.Length == 1) ||
                        (buttons == MessageBoxButtons.YesNo && results[i] == DialogResult.No)) f.CancelButton = b;
                    x -= bw + gap;
                }
                f.ClientSize = new Size(w, y + bh + pad);
                f.StartPosition = FormStartPosition.CenterScreen;
                return f.ShowDialog(owner);
            }
        }
    }
}
