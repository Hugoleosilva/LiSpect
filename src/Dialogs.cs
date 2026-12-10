using System;
using System.Drawing;
using System.Windows.Forms;

namespace LiSpect
{
    public static class UI
    {
        public static readonly Color Bg = Color.FromArgb(24, 26, 32);
        public static readonly Color Panel = Color.FromArgb(36, 41, 52);
        public static readonly Color Text = Color.FromArgb(241, 245, 249);
        public static readonly Color Dim = Color.FromArgb(148, 163, 184);
        public static readonly Color Border = Color.FromArgb(71, 85, 105);
        public static readonly Color Green = Color.FromArgb(34, 197, 94);
        public static float K = 1f;

        public static void InitScale()
        {
            using (Form f = new Form())
            using (Graphics g = f.CreateGraphics())
            {
                if (g.DpiY > 0) K = g.DpiY / 96f;
            }
        }

        public static int S(int v) { return (int)Math.Round(v * K); }

        public static Font F(float size, FontStyle st)
        {
            return new Font("Segoe UI", size, st);
        }

        public static Button Btn(string text, bool primary)
        {
            Button b = new Button();
            b.Text = text;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderColor = primary ? Green : Border;
            b.BackColor = primary ? Color.FromArgb(22, 101, 52) : Color.FromArgb(39, 45, 58);
            b.ForeColor = primary ? Color.White : Text;
            b.Cursor = Cursors.Hand;
            b.UseVisualStyleBackColor = false;
            return b;
        }

        public static Label Lbl(string t)
        {
            Label l = new Label();
            l.Text = t;
            l.AutoSize = true;
            l.ForeColor = Color.FromArgb(203, 213, 225);
            return l;
        }

        public static void DarkForm(Form f, string title, int w, int h)
        {
            f.Text = title;
            f.FormBorderStyle = FormBorderStyle.FixedDialog;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.ShowInTaskbar = false;
            f.StartPosition = FormStartPosition.CenterScreen;
            f.BackColor = Bg;
            f.ForeColor = Text;
            f.Font = F(9.5f, FontStyle.Regular);
            f.ClientSize = new Size(S(w), S(h));
        }

        public static TextBox Box()
        {
            TextBox t = new TextBox();
            t.BackColor = Panel;
            t.ForeColor = Color.FromArgb(248, 250, 252);
            t.BorderStyle = BorderStyle.FixedSingle;
            return t;
        }
    }

    public class DarkRenderer : ToolStripProfessionalRenderer
    {
        public DarkRenderer() : base(new DarkColors()) { }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? UI.Text : UI.Dim;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = UI.Text;
            base.OnRenderArrow(e);
        }
    }

    public class DarkColors : ProfessionalColorTable
    {
        static readonly Color Back = Color.FromArgb(30, 34, 44);
        public override Color ToolStripDropDownBackground { get { return Back; } }
        public override Color ImageMarginGradientBegin { get { return Back; } }
        public override Color ImageMarginGradientMiddle { get { return Back; } }
        public override Color ImageMarginGradientEnd { get { return Back; } }
        public override Color MenuBorder { get { return UI.Border; } }
        public override Color MenuItemBorder { get { return UI.Border; } }
        public override Color MenuItemSelected { get { return Color.FromArgb(51, 65, 85); } }
        public override Color MenuItemSelectedGradientBegin { get { return Color.FromArgb(51, 65, 85); } }
        public override Color MenuItemSelectedGradientEnd { get { return Color.FromArgb(51, 65, 85); } }
        public override Color MenuItemPressedGradientBegin { get { return Color.FromArgb(51, 65, 85); } }
        public override Color MenuItemPressedGradientEnd { get { return Color.FromArgb(51, 65, 85); } }
        public override Color SeparatorDark { get { return UI.Border; } }
        public override Color SeparatorLight { get { return UI.Border; } }
    }

    public class TaskEditForm : Form
    {
        readonly TaskItem task;
        readonly TextBox txtTitle, txtTopic, txtNote;
        readonly ComboBox cmbStatus;

        public TaskEditForm(TaskItem t, string caption)
        {
            task = t;
            UI.DarkForm(this, caption, 440, 420);
            int pad = UI.S(16), w = UI.S(440) - pad * 2, y = pad;

            Controls.Add(Place(UI.Lbl("Atividade:"), pad, y)); y += UI.S(22);
            txtTitle = UI.Box(); txtTitle.Text = t.Title; Place(txtTitle, pad, y); txtTitle.Width = w; Controls.Add(txtTitle); y += UI.S(34);

            Controls.Add(Place(UI.Lbl("Tópico (resumo que aparece entre parênteses na lista):"), pad, y)); y += UI.S(22);
            txtTopic = UI.Box(); txtTopic.Text = t.Topic; Place(txtTopic, pad, y); txtTopic.Width = w; Controls.Add(txtTopic); y += UI.S(34);

            Controls.Add(Place(UI.Lbl("Status:"), pad, y)); y += UI.S(22);
            cmbStatus = new DarkCombo();
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.BackColor = UI.Panel; cmbStatus.ForeColor = UI.Text;
            for (int i = 0; i < Status.Names.Length; i++) cmbStatus.Items.Add(Status.Names[i]);
            cmbStatus.SelectedIndex = t.Status;
            Place(cmbStatus, pad, y); cmbStatus.Width = w; Controls.Add(cmbStatus); y += UI.S(34);

            Controls.Add(Place(UI.Lbl("Anotações (o que foi feito, como, próximos passos, impedimentos):"), pad, y)); y += UI.S(22);
            txtNote = UI.Box(); txtNote.Multiline = true; txtNote.ScrollBars = ScrollBars.Vertical; txtNote.AcceptsReturn = true;
            txtNote.Text = (t.Note ?? "").Replace("\n", "\r\n");
            Place(txtNote, pad, y); txtNote.Size = new Size(w, UI.S(130)); Controls.Add(txtNote); y += UI.S(142);

            int bw = UI.S(100), bh = UI.S(30);
            Button cancel = UI.Btn("Cancelar", false);
            cancel.Size = new Size(bw, bh); cancel.Location = new Point(UI.S(440) - pad - bw, y);
            cancel.DialogResult = DialogResult.Cancel; Controls.Add(cancel);
            Button ok = UI.Btn("Salvar", true);
            ok.Size = new Size(bw, bh); ok.Location = new Point(cancel.Left - UI.S(8) - bw, y);
            ok.Click += OnSave; Controls.Add(ok);
            AcceptButton = null; CancelButton = cancel;
            ClientSize = new Size(UI.S(440), y + bh + pad);
        }

        static Control Place(Control c, int x, int y) { c.Location = new Point(x, y); return c; }

        void OnSave(object sender, EventArgs e)
        {
            string title, topic;
            Fmt.SplitTitle(txtTitle.Text, out title, out topic);
            if (title.Length == 0)
            {
                DarkMsg.Show("Informe o nome da atividade.", "LiSpect", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string t2 = txtTopic.Text.Trim();
            task.Title = title;
            task.Topic = t2.Length > 0 ? t2 : topic;
            task.Status = cmbStatus.SelectedIndex;
            task.Note = txtNote.Text.Replace("\r", "").Trim();
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    public class SettingsForm : Form
    {
        readonly Settings cfg;
        readonly ComboBox cmbDay;
        readonly DateTimePicker dtpRem, dtpSync;
        readonly CheckBox chkSync;
        readonly TextBox[] txtBlk = new TextBox[3];

        public SettingsForm(Settings s)
        {
            cfg = s;
            int W = UI.S(420), pad = UI.S(16), y = pad, fw = W - pad * 2;
            UI.DarkForm(this, "Lembretes e configura\u00e7\u00f5es", 420, 380);

            Controls.Add(Pos(UI.Lbl("Dia e hor\u00e1rio do lembrete para organizar a semana:"), pad, y)); y += UI.S(24);
            cmbDay = new DarkCombo();
            for (int i = 0; i < 7; i++) cmbDay.Items.Add(Fmt.DayNames[i]);
            cmbDay.SelectedIndex = s.ReminderDay;
            Pos(cmbDay, pad, y); cmbDay.Width = UI.S(170); Controls.Add(cmbDay);

            dtpRem = TimePicker(s.ReminderHour, s.ReminderMin);
            Pos(dtpRem, pad + UI.S(184), y); Controls.Add(dtpRem);
            y += UI.S(42);

            chkSync = new CheckBox();
            chkSync.Text = "Lembrar da Sync (segunda e quarta):";
            chkSync.AutoSize = true; chkSync.Checked = s.SyncReminder; chkSync.ForeColor = UI.Text;
            Pos(chkSync, pad, y + UI.S(3)); Controls.Add(chkSync);

            dtpSync = TimePicker(s.SyncHour, s.SyncMin);
            Pos(dtpSync, pad + UI.S(254), y);
            dtpSync.Enabled = s.SyncReminder;
            chkSync.CheckedChanged += delegate { dtpSync.Enabled = chkSync.Checked; };
            Controls.Add(dtpSync);
            y += UI.S(44);

            Panel sep = new Panel();
            sep.BackColor = UI.Border;
            sep.Location = new Point(pad, y);
            sep.Size = new Size(fw, 1);
            Controls.Add(sep);
            y += UI.S(14);

            Controls.Add(Pos(UI.Lbl("Nomes dos 3 blocos (personaliz\u00e1vel):"), pad, y)); y += UI.S(24);
            string[] hints = { "Bloco 1:", "Bloco 2:", "Bloco 3:" };
            for (int i = 0; i < 3; i++)
            {
                Label lb = UI.Lbl(hints[i]);
                Pos(lb, pad, y + UI.S(4));
                Controls.Add(lb);
                txtBlk[i] = UI.Box();
                txtBlk[i].Text = s.BlockNames[i];
                Pos(txtBlk[i], pad + UI.S(64), y);
                txtBlk[i].Width = fw - UI.S(64);
                Controls.Add(txtBlk[i]);
                y += UI.S(34);
            }
            y += UI.S(10);

            int bw = UI.S(100), bh = UI.S(30);
            Button cancel = UI.Btn("Cancelar", false);
            cancel.Size = new Size(bw, bh); cancel.Location = new Point(W - pad - bw, y);
            cancel.DialogResult = DialogResult.Cancel; Controls.Add(cancel);
            Button ok = UI.Btn("Salvar", true);
            ok.Size = new Size(bw, bh); ok.Location = new Point(cancel.Left - UI.S(8) - bw, y);
            ok.Click += OnSave; Controls.Add(ok);
            AcceptButton = ok;
            CancelButton = cancel;
            ClientSize = new Size(W, y + bh + pad);
        }

        static DateTimePicker TimePicker(int h, int m)
        {
            DateTimePicker d = new DateTimePicker();
            d.Format = DateTimePickerFormat.Custom;
            d.CustomFormat = "HH:mm";
            d.ShowUpDown = true;
            d.Width = UI.S(82);
            d.Value = new DateTime(2000, 1, 1, Math.Max(0, Math.Min(23, h)), Math.Max(0, Math.Min(59, m)), 0);
            return d;
        }

        static Control Pos(Control c, int x, int y) { c.Location = new Point(x, y); return c; }

        void OnSave(object sender, EventArgs e)
        {
            cfg.ReminderDay = cmbDay.SelectedIndex;
            cfg.ReminderHour = dtpRem.Value.Hour;
            cfg.ReminderMin = dtpRem.Value.Minute;
            cfg.SyncReminder = chkSync.Checked;
            cfg.SyncHour = dtpSync.Value.Hour;
            cfg.SyncMin = dtpSync.Value.Minute;
            for (int i = 0; i < 3; i++) cfg.BlockNames[i] = txtBlk[i].Text.Trim();
            cfg.ApplyBlocks();
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    public class WeekStartForm : Form
    {
        readonly DateTimePicker dtp;
        public DateTime Monday;

        public WeekStartForm(DateTime suggested)
        {
            UI.DarkForm(this, "Importar para qual semana?", 400, 190);
            int pad = UI.S(16), y = pad;
            Label l = UI.Lbl("Segunda-feira de in\u00edcio da semana (as datas do arquivo s\u00e3o ignoradas; os dias s\u00e3o lidos pela ordem Segunda a Domingo):");
            l.AutoSize = false; l.Size = new Size(UI.S(400) - pad * 2, UI.S(48)); l.Location = new Point(pad, y);
            Controls.Add(l); y += UI.S(54);
            dtp = new DateTimePicker();
            dtp.Format = DateTimePickerFormat.Short;
            dtp.Value = suggested;
            dtp.Location = new Point(pad, y); dtp.Width = UI.S(140);
            Controls.Add(dtp);
            Label hint = UI.Lbl("(se escolher outro dia, uso a segunda da mesma semana)");
            hint.ForeColor = UI.Dim; hint.Font = UI.F(8f, FontStyle.Italic);
            hint.Location = new Point(pad + UI.S(150), y + UI.S(4));
            hint.AutoSize = false; hint.Size = new Size(UI.S(220), UI.S(32));
            Controls.Add(hint);
            y += UI.S(46);
            int bw = UI.S(100), bh = UI.S(30);
            Button cancel = UI.Btn("Cancelar", false);
            cancel.Size = new Size(bw, bh); cancel.Location = new Point(UI.S(400) - pad - bw, y);
            cancel.DialogResult = DialogResult.Cancel; Controls.Add(cancel);
            Button ok = UI.Btn("Importar", true);
            ok.Size = new Size(bw, bh); ok.Location = new Point(cancel.Left - UI.S(8) - bw, y);
            ok.Click += delegate { Monday = Fmt.Monday(dtp.Value); DialogResult = DialogResult.OK; Close(); };
            Controls.Add(ok);
            CancelButton = cancel;
            ClientSize = new Size(UI.S(400), y + bh + pad);
        }
    }

    public class ImportRangeForm : Form
    {
        readonly DateTimePicker dtFrom, dtTo;
        public DateTime From, To;

        public ImportRangeForm(DateTime suggestedFrom)
        {
            UI.DarkForm(this, "Importar: per\u00edodo", 420, 260);
            int pad = UI.S(16), y = pad, W = UI.S(420);
            Label l = UI.Lbl("O arquivo \u00e9 usado como modelo semanal (Segunda a Domingo). Ele ser\u00e1 repetido em cada semana do per\u00edodo; as datas do arquivo s\u00e3o ignoradas. Para algo pontual, use o mesmo dia em \"De\" e \"At\u00e9\".");
            l.AutoSize = false; l.Size = new Size(W - pad * 2, UI.S(66)); l.Location = new Point(pad, y);
            Controls.Add(l); y += UI.S(72);

            Label a = UI.Lbl("De:"); a.Location = new Point(pad, y + UI.S(4)); Controls.Add(a);
            dtFrom = new DateTimePicker(); dtFrom.Format = DateTimePickerFormat.Short; dtFrom.Value = suggestedFrom;
            dtFrom.Location = new Point(pad + UI.S(34), y); dtFrom.Width = UI.S(120); Controls.Add(dtFrom);
            Label b = UI.Lbl("At\u00e9:"); b.Location = new Point(pad + UI.S(176), y + UI.S(4)); Controls.Add(b);
            dtTo = new DateTimePicker(); dtTo.Format = DateTimePickerFormat.Short; dtTo.Value = suggestedFrom.AddDays(6);
            dtTo.Location = new Point(pad + UI.S(222), y); dtTo.Width = UI.S(120); Controls.Add(dtTo);
            dtFrom.ValueChanged += delegate { if (dtTo.Value < dtFrom.Value) dtTo.Value = dtFrom.Value; };
            y += UI.S(40);

            int pw = UI.S(120), ph = UI.S(28);
            Button p1 = UI.Btn("S\u00f3 este dia", false); p1.Size = new Size(pw, ph); p1.Location = new Point(pad, y);
            p1.Click += delegate { dtTo.Value = dtFrom.Value; }; Controls.Add(p1);
            Button p2 = UI.Btn("1 semana", false); p2.Size = new Size(pw, ph); p2.Location = new Point(pad + pw + UI.S(8), y);
            p2.Click += delegate { dtFrom.Value = Fmt.Monday(dtFrom.Value); dtTo.Value = dtFrom.Value.AddDays(6); }; Controls.Add(p2);
            Button p3 = UI.Btn("4 semanas", false); p3.Size = new Size(pw, ph); p3.Location = new Point(pad + (pw + UI.S(8)) * 2, y);
            p3.Click += delegate { dtFrom.Value = Fmt.Monday(dtFrom.Value); dtTo.Value = dtFrom.Value.AddDays(27); }; Controls.Add(p3);
            y += UI.S(46);

            int bw = UI.S(100), bh = UI.S(30);
            Button cancel = UI.Btn("Cancelar", false);
            cancel.Size = new Size(bw, bh); cancel.Location = new Point(W - pad - bw, y);
            cancel.DialogResult = DialogResult.Cancel; Controls.Add(cancel);
            Button ok = UI.Btn("Importar", true);
            ok.Size = new Size(bw, bh); ok.Location = new Point(cancel.Left - UI.S(8) - bw, y);
            ok.Click += delegate
            {
                From = dtFrom.Value.Date; To = dtTo.Value.Date;
                if ((To - From).TotalDays > 400)
                {
                    DarkMsg.Show("Per\u00edodo muito longo (m\u00e1ximo de cerca de 1 ano).", "LiSpect");
                    return;
                }
                DialogResult = DialogResult.OK; Close();
            };
            Controls.Add(ok);
            CancelButton = cancel;
            ClientSize = new Size(W, y + bh + pad);
        }
    }

    public class TaskRangeForm : Form
    {
        readonly DateTimePicker dtFrom, dtTo;
        readonly ComboBox cmbBlk;
        readonly CheckBox chkSkipWknd;
        public DateTime From, To;
        public int SelectedBlock;
        public bool SkipWeekends;

        public TaskRangeForm(string caption, string taskDisplay, DateTime suggestedFrom, int blockIdx)
        {
            UI.DarkForm(this, caption, 440, 305);
            int pad = UI.S(16), y = pad, W = UI.S(440);
            Label l = UI.Lbl("Atividade: " + taskDisplay);
            l.AutoSize = false; l.Size = new Size(W - pad * 2, UI.S(36)); l.Location = new Point(pad, y);
            l.ForeColor = UI.Text;
            Controls.Add(l); y += UI.S(40);

            Label lb = UI.Lbl("Bloco:"); lb.Location = new Point(pad, y + UI.S(5)); Controls.Add(lb);
            cmbBlk = new DarkCombo();
            for (int i = 0; i < 3; i++) cmbBlk.Items.Add(Blocks.Names[i]);
            cmbBlk.SelectedIndex = Math.Max(0, Math.Min(2, blockIdx));
            cmbBlk.Location = new Point(pad + UI.S(54), y);
            cmbBlk.Width = W - pad * 2 - UI.S(54);
            Controls.Add(cmbBlk);
            y += UI.S(38);

            Label a = UI.Lbl("De:"); a.Location = new Point(pad, y + UI.S(4)); Controls.Add(a);
            dtFrom = new DateTimePicker(); dtFrom.Format = DateTimePickerFormat.Short; dtFrom.Value = suggestedFrom;
            dtFrom.Location = new Point(pad + UI.S(34), y); dtFrom.Width = UI.S(120); Controls.Add(dtFrom);
            Label b = UI.Lbl("At\u00e9:"); b.Location = new Point(pad + UI.S(176), y + UI.S(4)); Controls.Add(b);
            dtTo = new DateTimePicker(); dtTo.Format = DateTimePickerFormat.Short; dtTo.Value = suggestedFrom;
            dtTo.Location = new Point(pad + UI.S(222), y); dtTo.Width = UI.S(120); Controls.Add(dtTo);
            dtFrom.ValueChanged += delegate { if (dtTo.Value < dtFrom.Value) dtTo.Value = dtFrom.Value; };
            y += UI.S(38);

            int gap = UI.S(6), pw = (W - pad * 2 - gap * 3) / 4, ph = UI.S(28);
            Button p1 = UI.Btn("S\u00f3 este dia", false); p1.Size = new Size(pw, ph); p1.Location = new Point(pad, y);
            p1.Click += delegate { dtFrom.Value = suggestedFrom; dtTo.Value = suggestedFrom; }; Controls.Add(p1);

            Button p2 = UI.Btn("Resto semana", false); p2.Size = new Size(pw, ph); p2.Location = new Point(pad + (pw + gap), y);
            p2.Click += delegate
            {
                DateTime mon = Fmt.Monday(dtFrom.Value);
                DateTime end = cmbBlk.SelectedIndex < 2 ? mon.AddDays(4) : mon.AddDays(6);
                if (end < dtFrom.Value.Date) end = mon.AddDays(6);
                dtTo.Value = end;
            }; Controls.Add(p2);

            Button p3 = UI.Btn("1 semana", false); p3.Size = new Size(pw, ph); p3.Location = new Point(pad + (pw + gap) * 2, y);
            p3.Click += delegate { dtTo.Value = dtFrom.Value.Date.AddDays(6); }; Controls.Add(p3);

            Button p4 = UI.Btn("4 semanas", false); p4.Size = new Size(pw, ph); p4.Location = new Point(pad + (pw + gap) * 3, y);
            p4.Click += delegate { dtTo.Value = dtFrom.Value.Date.AddDays(27); }; Controls.Add(p4);
            y += UI.S(38);

            chkSkipWknd = new CheckBox();
            chkSkipWknd.Text = "Pular fins de semana (S\u00e1b / Dom) e feriados";
            chkSkipWknd.AutoSize = true;
            chkSkipWknd.ForeColor = UI.Text;
            chkSkipWknd.Checked = blockIdx < 2;
            chkSkipWknd.Location = new Point(pad, y);
            cmbBlk.SelectedIndexChanged += delegate { chkSkipWknd.Checked = cmbBlk.SelectedIndex < 2; };
            Controls.Add(chkSkipWknd);
            y += UI.S(36);

            int bw = UI.S(100), bh = UI.S(30);
            Button cancel = UI.Btn("Cancelar", false);
            cancel.Size = new Size(bw, bh); cancel.Location = new Point(W - pad - bw, y);
            cancel.DialogResult = DialogResult.Cancel; Controls.Add(cancel);
            Button ok = UI.Btn("Adicionar", true);
            ok.Size = new Size(bw, bh); ok.Location = new Point(cancel.Left - UI.S(8) - bw, y);
            ok.Click += delegate
            {
                From = dtFrom.Value.Date; To = dtTo.Value.Date;
                SelectedBlock = cmbBlk.SelectedIndex < 0 ? 0 : cmbBlk.SelectedIndex;
                SkipWeekends = chkSkipWknd.Checked;
                if ((To - From).TotalDays > 400)
                {
                    DarkMsg.Show("Per\u00edodo muito longo (m\u00e1ximo de cerca de 1 ano).", "LiSpect");
                    return;
                }
                DialogResult = DialogResult.OK; Close();
            };
            Controls.Add(ok);
            AcceptButton = ok;
            CancelButton = cancel;
            ClientSize = new Size(W, y + bh + pad);
        }
    }

    public class DeleteScopeForm : Form
    {
        // 0 = cancelar, 1 = só deste dia, 2 = deste dia em diante, 3 = todos os dias
        public int Choice;

        public DeleteScopeForm(string title, int totalDays)
        {
            int W = UI.S(400), pad = UI.S(16), y = pad, fw = W - pad * 2;
            UI.DarkForm(this, "Excluir atividade", 400, 235);

            Label l = UI.Lbl("\"" + title + "\" aparece em " + totalDays + " dias.\nComo deseja excluir?");
            l.AutoSize = false; l.Size = new Size(fw, UI.S(44)); l.Location = new Point(pad, y);
            l.ForeColor = UI.Text;
            Controls.Add(l); y += UI.S(52);

            int bh = UI.S(32), gap = UI.S(8);
            Button b1 = UI.Btn("S\u00f3 deste dia", false);
            b1.Size = new Size(fw, bh); b1.Location = new Point(pad, y);
            b1.Click += delegate { Choice = 1; DialogResult = DialogResult.OK; Close(); };
            Controls.Add(b1); y += bh + gap;

            Button b2 = UI.Btn("Deste dia em diante (mant\u00e9m o passado)", false);
            b2.Size = new Size(fw, bh); b2.Location = new Point(pad, y);
            b2.Click += delegate { Choice = 2; DialogResult = DialogResult.OK; Close(); };
            Controls.Add(b2); y += bh + gap;

            Button b3 = UI.Btn("De todos os dias (permanentemente)", true);
            b3.FlatAppearance.BorderColor = Color.FromArgb(239, 68, 68);
            b3.BackColor = Color.FromArgb(127, 29, 29);
            b3.Size = new Size(fw, bh); b3.Location = new Point(pad, y);
            b3.Click += delegate { Choice = 3; DialogResult = DialogResult.OK; Close(); };
            Controls.Add(b3); y += bh + UI.S(12);

            Button cancel = UI.Btn("Cancelar", false);
            cancel.Size = new Size(UI.S(100), UI.S(28)); cancel.Location = new Point(W - pad - cancel.Width, y);
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);
            CancelButton = cancel;
            ClientSize = new Size(W, y + cancel.Height + pad);
        }
    }

    public class ScratchpadForm : Form
    {
        readonly TextBox tb;
        public string Content { get { return tb.Text.Replace("\r", ""); } }
        public string PromoteLine;

        public ScratchpadForm(string initial)
        {
            int W = UI.S(480), H = UI.S(440), pad = UI.S(16), fw = W - pad * 2;
            UI.DarkForm(this, "Rascunhos (ideias r\u00e1pidas)", 480, 440);

            Label hint = UI.Lbl("Anote ideias soltas sem precisar organizar agora. Cada linha pode virar uma atividade depois.");
            hint.AutoSize = false; hint.Size = new Size(fw, UI.S(34)); hint.Location = new Point(pad, pad);
            hint.ForeColor = UI.Dim; hint.Font = UI.F(8.5f, FontStyle.Regular);
            Controls.Add(hint);

            tb = UI.Box();
            tb.Multiline = true; tb.ScrollBars = ScrollBars.Vertical; tb.AcceptsReturn = true;
            tb.Text = (initial ?? "").Replace("\r", "").Replace("\n", "\r\n");
            tb.Location = new Point(pad, pad + UI.S(38));
            tb.Size = new Size(fw, UI.S(326));
            tb.SelectionStart = tb.Text.Length; tb.SelectionLength = 0;
            Controls.Add(tb);

            int y = tb.Bottom + UI.S(14), bh = UI.S(30);
            Button promote = UI.Btn("Virar atividade...", false);
            promote.Size = new Size(UI.S(136), bh); promote.Location = new Point(pad, y);
            promote.Click += delegate
            {
                string line = CurrentLine();
                if (line.Length == 0)
                {
                    DarkMsg.Show(this, "Coloque o cursor em uma linha com texto para transformar em atividade.", "Rascunhos");
                    return;
                }
                PromoteLine = line;
                RemoveCurrentLine();
                DialogResult = DialogResult.Yes;
                Close();
            };
            Controls.Add(promote);

            Button close = UI.Btn("Fechar", false);
            close.Size = new Size(UI.S(92), bh); close.Location = new Point(W - pad - close.Width, y);
            close.DialogResult = DialogResult.Cancel;
            Controls.Add(close);

            Button save = UI.Btn("Salvar", true);
            save.Size = new Size(UI.S(92), bh); save.Location = new Point(close.Left - UI.S(8) - save.Width, y);
            save.Click += delegate { DialogResult = DialogResult.OK; Close(); };
            Controls.Add(save);

            CancelButton = close;
            ClientSize = new Size(W, y + bh + pad);
        }

        string CurrentLine()
        {
            if (tb.SelectionLength > 0) return tb.SelectedText.Replace("\r", "").Replace("\n", " ").Trim();
            int idx = tb.GetLineFromCharIndex(tb.SelectionStart);
            string[] lines = tb.Lines;
            return (idx >= 0 && idx < lines.Length) ? lines[idx].Trim() : "";
        }

        void RemoveCurrentLine()
        {
            if (tb.SelectionLength > 0)
            {
                int s = tb.SelectionStart;
                tb.Text = tb.Text.Remove(s, tb.SelectionLength).Trim('\r', '\n');
                return;
            }
            int idx = tb.GetLineFromCharIndex(tb.SelectionStart);
            System.Collections.Generic.List<string> lines = new System.Collections.Generic.List<string>(tb.Lines);
            if (idx >= 0 && idx < lines.Count)
            {
                lines.RemoveAt(idx);
                tb.Lines = lines.ToArray();
            }
        }
    }

    public class TextForm : Form
    {
        public TextForm(string title, string text)
        {
            UI.DarkForm(this, title, 520, 460);
            TextBox tb = UI.Box();
            tb.Multiline = true; tb.ReadOnly = true; tb.ScrollBars = ScrollBars.Vertical;
            tb.Text = text.Replace("\n", "\r\n");
            tb.Location = new Point(UI.S(16), UI.S(16));
            tb.Size = new Size(UI.S(488), UI.S(380));
            tb.SelectionStart = 0; tb.SelectionLength = 0;
            Controls.Add(tb);

            Button copy = UI.Btn("Copiar texto", true);
            copy.Size = new Size(UI.S(120), UI.S(30));
            copy.Location = new Point(UI.S(16), UI.S(410));
            copy.Click += delegate { Clipboard.SetText(tb.Text); };
            Controls.Add(copy);

            Button close = UI.Btn("Fechar", false);
            close.Size = new Size(UI.S(100), UI.S(30));
            close.Location = new Point(UI.S(404), UI.S(410));
            close.DialogResult = DialogResult.Cancel;
            Controls.Add(close);
            CancelButton = close;
        }
    }
}
