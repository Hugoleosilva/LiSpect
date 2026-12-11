using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace LiSpect
{
    public static class Program
    {
        [DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();
        [DllImport("user32.dll")]
        static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr w, IntPtr l);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern uint RegisterWindowMessage(string s);

        [STAThread]
        public static void Main(string[] args)
        {
            bool created;
            using (System.Threading.Mutex mx = new System.Threading.Mutex(true, "LiSpect_SingleInstance", out created))
            {
                if (!created)
                {
                    // já existe uma instância: pede para ela mostrar a janela
                    PostMessage((IntPtr)0xFFFF, RegisterWindowMessage("LiSpect_ShowExisting"), IntPtr.Zero, IntPtr.Zero);
                    return;
                }
                try { SetProcessDPIAware(); } catch { }
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                UI.InitScale();
                bool hidden = false;
                foreach (string a in args) if (a.ToLower() == "/min") hidden = true;
                Application.Run(new MainForm(hidden));
            }
        }
    }

    public class MainForm : Form
    {
        class Item
        {
            public int Block = -1;
            public TaskItem Task;
            public string Text;
            public int Count;
        }

        readonly Store store;
        readonly Settings cfg;
        DateTime cur = DateTime.Today;
        readonly ListBox list;
        readonly Label lblDay;
        readonly Button bToday, bDraft;
        readonly ComboBox cmbBlock;
        readonly TextBox txtAdd;
        readonly NotifyIcon tray;
        readonly ContextMenuStrip menu;
        readonly ToolStripMenuItem miTop, miTaskbar, miAuto;
        readonly Timer timer;
        readonly bool[] collapsed = new bool[3];
        readonly List<Item> items = new List<Item>();
        readonly Font fTask, fHead, fGlyph, fDone;
        bool reallyExit;
        bool startHidden;
        string pendingAction = "";

        static readonly Color[] BlockColors = {
            Color.FromArgb(251, 146, 60), Color.FromArgb(56, 189, 248), Color.FromArgb(192, 132, 252) };
        static readonly string[] Glyphs = { "\u25CB", "\u25D0", "\u2714", "\u26A0", "\u2716" };
        static readonly Color[] GlyphColors = {
            Color.FromArgb(148, 163, 184), Color.FromArgb(250, 204, 21), Color.FromArgb(34, 197, 94),
            Color.FromArgb(251, 146, 60), Color.FromArgb(248, 113, 113) };

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);

        public MainForm(bool hidden)
        {
            startHidden = hidden;
            cfg = Settings.Load();
            store = new Store(Path.Combine(Store.DataDir, "lispect_dados.txt"));
            try { store.Load(); } catch (Exception ex) { DarkMsg.Show("Não foi possível ler os dados: " + ex.Message, "LiSpect"); }

            Text = "LiSpect";
            BackColor = UI.Bg;
            ForeColor = UI.Text;
            Font = UI.F(9.5f, FontStyle.Regular);
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = false;
            MinimumSize = new Size(UI.S(340), UI.S(420));
            ClientSize = new Size(UI.S(420), UI.S(600));
            StartPosition = FormStartPosition.Manual;
            TopMost = cfg.TopMost;
            ShowInTaskbar = cfg.ShowInTaskbar;
            Icon = MakeIcon();

            fTask = UI.F(10f, FontStyle.Regular);
            fHead = UI.F(9.5f, FontStyle.Bold);
            fGlyph = new Font("Segoe UI Symbol", 12f, FontStyle.Regular);
            fDone = UI.F(10f, FontStyle.Strikeout);

            // lista (Fill) primeiro
            list = new ListBox();
            list.Dock = DockStyle.Fill;
            list.BackColor = UI.Bg;
            list.ForeColor = UI.Text;
            list.BorderStyle = BorderStyle.None;
            list.DrawMode = DrawMode.OwnerDrawFixed;
            list.ItemHeight = UI.S(30);
            list.IntegralHeight = false;
            list.DrawItem += OnDrawItem;
            list.MouseDown += OnListMouseDown;
            list.MouseDoubleClick += OnListDoubleClick;
            list.KeyDown += OnListKeyDown;
            Controls.Add(list);

            // topo
            Panel top = new Panel();
            top.Dock = DockStyle.Top;
            top.Height = UI.S(46);
            top.BackColor = Color.FromArgb(30, 34, 44);
            lblDay = new Label();
            lblDay.Dock = DockStyle.Fill;
            lblDay.TextAlign = ContentAlignment.MiddleCenter;
            lblDay.Font = UI.F(11.5f, FontStyle.Bold);
            lblDay.ForeColor = UI.Text;
            top.Controls.Add(lblDay);
            Button bPrev = NavBtn("\u25C0", DockStyle.Left, UI.S(44));
            Button bMenu = NavBtn("\u2630", DockStyle.Right, UI.S(44));
            Button bNext = NavBtn("\u25B6", DockStyle.Right, UI.S(44));
            bToday = NavBtn("Hoje", DockStyle.Right, UI.S(50));
            bDraft = NavBtn("\u270E", DockStyle.Right, UI.S(36));
            ToolTip tt = new ToolTip();
            tt.SetToolTip(bDraft, "Rascunhos / ideias r\u00e1pidas");
            bPrev.Click += delegate { GoTo(cur.AddDays(-1)); };
            bNext.Click += delegate { GoTo(cur.AddDays(1)); };
            bToday.Click += delegate { GoTo(DateTime.Today); };
            bDraft.Click += delegate { OpenDrafts(); };
            top.Controls.Add(bPrev);
            top.Controls.Add(bDraft);
            top.Controls.Add(bToday);
            top.Controls.Add(bNext);
            top.Controls.Add(bMenu);
            Controls.Add(top);

            // rodapé (adicionar) — todos os 3 controles na mesma altura e alinhados
            Panel bottom = new Panel();
            bottom.Dock = DockStyle.Bottom;
            bottom.Height = UI.S(46);
            bottom.BackColor = Color.FromArgb(30, 34, 44);

            cmbBlock = new DarkCombo();
            cmbBlock.Width = UI.S(126);
            RefreshBlockCombo();
            bottom.Controls.Add(cmbBlock);

            Panel txtWrap = new Panel();
            txtWrap.BackColor = UI.Panel;
            txtWrap.Paint += delegate (object s, PaintEventArgs pe)
            {
                using (Pen p = new Pen(UI.Border))
                    pe.Graphics.DrawRectangle(p, 0, 0, txtWrap.Width - 1, txtWrap.Height - 1);
            };
            txtAdd = new TextBox();
            txtAdd.BackColor = UI.Panel;
            txtAdd.ForeColor = Color.FromArgb(248, 250, 252);
            txtAdd.BorderStyle = BorderStyle.None;
            txtAdd.HandleCreated += delegate
            {
                try { SendMessage(txtAdd.Handle, 0x1501, (IntPtr)1, "Incluir atividade..."); } catch { }
            };
            txtAdd.KeyDown += delegate (object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; AddTask(); }
            };
            txtWrap.Click += delegate { txtAdd.Focus(); };
            txtWrap.Controls.Add(txtAdd);
            bottom.Controls.Add(txtWrap);

            Button bAdd = UI.Btn("+", true);
            bAdd.Width = UI.S(36);
            bAdd.Click += delegate { AddTask(); };
            bottom.Controls.Add(bAdd);

            Action layoutBottom = delegate
            {
                int pad = UI.S(8), gap = UI.S(6);
                int h = cmbBlock.Height;
                int y = (bottom.Height - h) / 2;
                cmbBlock.Location = new Point(pad, y);
                bAdd.Size = new Size(UI.S(36), h);
                bAdd.Location = new Point(bottom.Width - pad - bAdd.Width, y);
                int tx = cmbBlock.Right + gap;
                int tw = Math.Max(UI.S(40), bAdd.Left - gap - tx);
                txtWrap.Location = new Point(tx, y);
                txtWrap.Size = new Size(tw, h);
                int th = txtAdd.PreferredHeight;
                txtAdd.Location = new Point(UI.S(7), Math.Max(1, (h - th) / 2));
                txtAdd.Width = Math.Max(10, tw - UI.S(14));
                txtWrap.Invalidate();
            };
            bottom.Resize += delegate { layoutBottom(); };
            layoutBottom();
            Controls.Add(bottom);

            // menu compartilhado (barra e bandeja)
            menu = new ContextMenuStrip();
            menu.Renderer = new DarkRenderer();
            menu.ForeColor = UI.Text;
            menu.BackColor = Color.FromArgb(30, 34, 44);
            menu.Font = UI.F(9.5f, FontStyle.Regular);
            AddItem("Mostrar / Ocultar (Ctrl+Alt+L)", delegate { ToggleVisible(); });
            AddItem("Ir para hoje", delegate { ShowForm(); GoTo(DateTime.Today); });
            AddItem("Rascunhos / ideias rápidas...", delegate { ShowForm(); OpenDrafts(); });
            menu.Items.Add(new ToolStripSeparator());
            ToolStripMenuItem mark = new ToolStripMenuItem("Marcar este dia");
            mark.DropDownItems.Add(SubItem("Dia normal", delegate { SetMode(0); }));
            mark.DropDownItems.Add(SubItem("Feriado / sem expediente (sem tarefas)", delegate { SetMode(1); }));
            mark.DropDownItems.Add(SubItem("Somente desenvolvimento pessoal", delegate { SetMode(2); }));
            mark.DropDownItems.Add(SubItem("Automático (feriados nacionais)", delegate { SetMode(-1); }));
            menu.Items.Add(mark);
            AddItem("Desfazer última ação (Ctrl+Z)", delegate { DoUndo(); });
            AddItem("Replicar semana para a próxima", delegate { ReplicateWeek(); });
            AddItem("Gerar resumo da Sync...", delegate { ShowSync(); });
            menu.Items.Add(new ToolStripSeparator());
            AddItem("Importar arquivo .txt (escolhe a semana)...", delegate { DoImport(); });
            AddItem("Exportar semana (.txt)...", delegate { DoExport(); });
            AddItem("Abrir pasta dos dados", delegate { System.Diagnostics.Process.Start(Store.DataDir); });
            menu.Items.Add(new ToolStripSeparator());
            AddItem("Lembretes e configurações...", delegate { DoSettings(); });
            miTop = new ToolStripMenuItem("Sempre visível no topo");
            miTop.Checked = cfg.TopMost;
            miTop.Click += delegate { cfg.TopMost = !cfg.TopMost; miTop.Checked = cfg.TopMost; TopMost = cfg.TopMost; cfg.Save(); };
            menu.Items.Add(miTop);
            miTaskbar = new ToolStripMenuItem("Manter na barra de tarefas");
            miTaskbar.Checked = cfg.ShowInTaskbar;
            miTaskbar.Click += delegate { cfg.ShowInTaskbar = !cfg.ShowInTaskbar; miTaskbar.Checked = cfg.ShowInTaskbar; ShowInTaskbar = cfg.ShowInTaskbar; cfg.Save(); };
            menu.Items.Add(miTaskbar);
            miAuto = new ToolStripMenuItem("Iniciar com o Windows");
            miAuto.Checked = IsAutostart();
            miAuto.Click += delegate { SetAutostart(!IsAutostart()); miAuto.Checked = IsAutostart(); };
            menu.Items.Add(miAuto);
            menu.Items.Add(new ToolStripSeparator());
            AddItem("Fechar aplicativo", delegate { reallyExit = true; Close(); });
            bMenu.Click += delegate { menu.Show(bMenu, new Point(bMenu.Width, bMenu.Height), ToolStripDropDownDirection.BelowLeft); };

            tray = new NotifyIcon();
            tray.Icon = Icon;
            tray.Text = "LiSpect";
            tray.ContextMenuStrip = menu;
            tray.Visible = true;
            tray.MouseClick += delegate (object s, MouseEventArgs e) { if (e.Button == MouseButtons.Left) ToggleVisible(); };
            tray.BalloonTipClicked += OnBalloonClicked;

            timer = new Timer();
            timer.Interval = 30000;
            timer.Tick += OnTimer;
            timer.Start();

            Rebuild();
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            Location = new Point(wa.Right - Width - UI.S(16), wa.Bottom - Height - UI.S(16));
        }

        Button NavBtn(string text, DockStyle dock, int w)
        {
            Button b = UI.Btn(text, false);
            b.Dock = dock;
            b.Width = w;
            b.Font = new Font("Segoe UI Symbol", 9.5f, FontStyle.Regular);
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Color.FromArgb(30, 34, 44);
            return b;
        }

        void AddItem(string text, EventHandler h)
        {
            ToolStripMenuItem mi = new ToolStripMenuItem(text);
            mi.Click += h;
            menu.Items.Add(mi);
        }

        ToolStripMenuItem SubItem(string text, EventHandler h)
        {
            ToolStripMenuItem mi = new ToolStripMenuItem(text);
            mi.Click += h;
            return mi;
        }

        static Icon MakeIcon()
        {
            using (Bitmap bmp = new Bitmap(32, 32))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush b = new SolidBrush(Color.FromArgb(22, 163, 74))) g.FillEllipse(b, 1, 1, 30, 30);
                using (Pen p = new Pen(Color.White, 3.5f))
                {
                    p.StartCap = LineCap.Round; p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round;
                    g.DrawLines(p, new Point[] { new Point(8, 17), new Point(14, 23), new Point(24, 10) });
                }
                return Icon.FromHandle(bmp.GetHicon());
            }
        }

        // ---------- atalho global e segunda instância ----------
        [DllImport("user32.dll")]
        static extern bool RegisterHotKey(IntPtr hWnd, int id, uint mod, uint vk);
        [DllImport("user32.dll")]
        static extern bool UnregisterHotKey(IntPtr hWnd, int id);
        static readonly uint ShowMsg = Program.RegisterWindowMessage("LiSpect_ShowExisting");

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            RegisterHotKey(Handle, 1, 0x0001 | 0x0002, 0x4C); // Ctrl+Alt+L
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            UnregisterHotKey(Handle, 1);
            base.OnHandleDestroyed(e);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x0312) ToggleVisible();          // WM_HOTKEY
            else if (m.Msg == ShowMsg) ShowForm();
            base.WndProc(ref m);
        }

        // ---------- visibilidade ----------
        protected override void SetVisibleCore(bool value)
        {
            if (startHidden) { startHidden = false; value = false; if (!IsHandleCreated) CreateHandle(); }
            base.SetVisibleCore(value);
        }

        void ShowForm()
        {
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
        }

        void ToggleVisible()
        {
            if (Visible) Hide(); else ShowForm();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!reallyExit && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
                return;
            }
            tray.Visible = false;
            tray.Dispose();
            base.OnFormClosing(e);
        }

        // ---------- dados ----------
        void Persist()
        {
            try { store.Save(); }
            catch (Exception ex) { DarkMsg.Show("Erro ao salvar: " + ex.Message, "LiSpect"); }
        }

        // ---------- desfazer ----------
        readonly List<string> undo = new List<string>();

        void PushUndo()
        {
            undo.Add(Fmt.Serialize(store.Days.Values));
            if (undo.Count > 30) undo.RemoveAt(0);
        }

        void DoUndo()
        {
            if (undo.Count == 0) { DarkMsg.Show(this, "Nada para desfazer.", "LiSpect"); return; }
            string snap = undo[undo.Count - 1];
            undo.RemoveAt(undo.Count - 1);
            store.Days.Clear();
            foreach (DayEntry d in Fmt.Parse(snap)) store.Days[d.Date] = d;
            Persist();
            Rebuild();
        }

        void GoTo(DateTime d)
        {
            cur = d.Date;
            Rebuild();
        }

        void Rebuild()
        {
            int top = list.TopIndex;
            items.Clear();
            DayEntry day = store.Get(cur, false);
            int mode = day != null ? day.EffectiveMode : 0;
            if (day == null)
            {
                string hn;
                if (Holidays.IsHoliday(cur, out hn)) mode = 1;
            }

            lblDay.Text = Fmt.DayLabel(cur);
            bToday.ForeColor = cur == DateTime.Today ? UI.Green : UI.Text;
            UpdateDraftIndicator();

            string holName;
            bool isHol = Holidays.IsHoliday(cur, out holName);

            if (mode == 1)
            {
                Item info = new Item();
                info.Text = "\U0001F3D6  " + (isHol && (day == null || day.Mode < 0) ? holName + " — " : "") + "sem expediente, sem tarefas hoje.";
                items.Add(info);
            }
            else
            {
                if (mode == 2)
                {
                    Item info = new Item();
                    info.Text = "Hoje: somente desenvolvimento pessoal.";
                    items.Add(info);
                }
                for (int b = 0; b < 3; b++)
                {
                    if (mode == 2 && b < 2) continue;
                    List<TaskItem> tasks = day != null ? day.Blk[b] : new List<TaskItem>();
                    Item h = new Item();
                    h.Block = b; h.Count = tasks.Count;
                    items.Add(h);
                    if (collapsed[b]) continue;
                    foreach (TaskItem t in tasks)
                    {
                        Item it = new Item();
                        it.Block = b; it.Task = t;
                        items.Add(it);
                    }
                }
            }

            list.BeginUpdate();
            list.Items.Clear();
            foreach (Item it in items) list.Items.Add(it);
            if (top >= 0 && top < list.Items.Count) list.TopIndex = top;
            list.EndUpdate();
        }

        // ---------- desenho ----------
        void OnDrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= items.Count) return;
            Item it = items[e.Index];
            Graphics g = e.Graphics;
            Rectangle r = e.Bounds;
            bool sel = (e.State & DrawItemState.Selected) != 0;
            bool header = it.Task == null && it.Block >= 0;
            Color bg = header ? Color.FromArgb(32, 37, 48) : (sel ? Color.FromArgb(44, 52, 68) : UI.Bg);
            using (SolidBrush b = new SolidBrush(bg)) g.FillRectangle(b, r);
            TextFormatFlags fl = TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;

            if (header)
            {
                string arrow = collapsed[it.Block] ? "\u25B8" : "\u25BE";
                string txt = arrow + "  " + Blocks.Names[it.Block] + "   " + it.Count;
                TextRenderer.DrawText(g, txt, fHead, new Rectangle(r.X + UI.S(10), r.Y, r.Width - UI.S(10), r.Height), BlockColors[it.Block], fl);
            }
            else if (it.Task == null)
            {
                TextRenderer.DrawText(g, it.Text, fTask, new Rectangle(r.X + UI.S(10), r.Y, r.Width - UI.S(10), r.Height), UI.Dim, fl);
            }
            else
            {
                TaskItem t = it.Task;
                Rectangle gr = new Rectangle(r.X + UI.S(8), r.Y, UI.S(30), r.Height);
                TextRenderer.DrawText(g, Glyphs[t.Status], fGlyph, gr, GlyphColors[t.Status],
                    TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
                bool dim = t.Status == Status.Done || t.Status == Status.Dropped;
                int noteW = t.Note.Length > 0 ? UI.S(26) : 0;
                Rectangle tr = new Rectangle(r.X + UI.S(42), r.Y, r.Width - UI.S(42) - noteW - UI.S(6), r.Height);
                Color tc = dim ? Color.FromArgb(120, 130, 145) : UI.Text;
                TextRenderer.DrawText(g, t.Display, dim && t.Status == Status.Dropped ? fDone : fTask, tr, tc, fl);
                if (noteW > 0)
                    TextRenderer.DrawText(g, "\u270E", fGlyph, new Rectangle(r.Right - noteW - UI.S(4), r.Y, noteW, r.Height), UI.Dim,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix);
            }
            using (Pen p = new Pen(Color.FromArgb(34, 38, 48))) g.DrawLine(p, r.Left, r.Bottom - 1, r.Right, r.Bottom - 1);
        }

        // ---------- interação ----------
        Item ItemAt(Point p)
        {
            int idx = list.IndexFromPoint(p);
            if (idx < 0 || idx >= items.Count) return null;
            list.SelectedIndex = idx;
            return items[idx];
        }

        void OnListMouseDown(object sender, MouseEventArgs e)
        {
            Item it = ItemAt(e.Location);
            if (it == null) return;
            if (e.Button == MouseButtons.Left)
            {
                if (it.Task == null && it.Block >= 0)
                {
                    collapsed[it.Block] = !collapsed[it.Block];
                    Rebuild();
                }
                else if (it.Task != null && e.X < UI.S(40))
                {
                    CycleStatus(it);
                }
            }
            else if (e.Button == MouseButtons.Right && it.Task != null)
            {
                ContextMenuStrip cm = new ContextMenuStrip();
                cm.Renderer = menu.Renderer;
                cm.ForeColor = UI.Text; cm.BackColor = menu.BackColor;
                ToolStripMenuItem edit = new ToolStripMenuItem("Editar / anotações...");
                edit.Click += delegate { EditTask(it); };
                cm.Items.Add(edit);
                ToolStripMenuItem rep = new ToolStripMenuItem("Repetir em um período...");
                rep.Click += delegate { RepeatTask(it); };
                cm.Items.Add(rep);
                for (int s = 0; s < 5; s++)
                {
                    int st = s;
                    ToolStripMenuItem m = new ToolStripMenuItem(Glyphs[s] + "  " + Status.Names[s]);
                    m.Click += delegate { SetStatus(it, st); };
                    cm.Items.Add(m);
                }
                ToolStripMenuItem del = new ToolStripMenuItem("Excluir");
                del.Click += delegate { DeleteTask(it); };
                cm.Items.Add(new ToolStripSeparator());
                cm.Items.Add(del);
                cm.Show(list, e.Location);
            }
        }

        void OnListDoubleClick(object sender, MouseEventArgs e)
        {
            Item it = ItemAt(e.Location);
            if (it != null && it.Task != null && e.X >= UI.S(40)) EditTask(it);
        }

        void OnListKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Z) { DoUndo(); e.Handled = true; return; }
            if (list.SelectedIndex < 0 || list.SelectedIndex >= items.Count) return;
            Item it = items[list.SelectedIndex];
            if (it.Task == null) return;
            if (e.KeyCode == Keys.Delete) DeleteTask(it);
            else if (e.KeyCode == Keys.Space) { CycleStatus(it); e.Handled = true; }
            else if (e.KeyCode == Keys.Enter) EditTask(it);
        }

        void CycleStatus(Item it)
        {
            SetStatus(it, (it.Task.Status + 1) % 5);
        }

        void SetStatus(Item it, int nw)
        {
            int old = it.Task.Status;
            it.Task.Status = nw;
            // Regra de propagação para os dias seguintes da mesma semana:
            // - "Iniciado" permanece nos dias seguintes da semana.
            // - "Feito", "Impedimento", "Descartado" e "Não iniciado" nunca propagam
            //   esses status para os dias futuros; se estavam "Iniciado", voltam para "Não iniciado".
            DateTime mon = Fmt.Monday(cur);
            for (int i = 0; i < 7; i++)
            {
                DateTime d = mon.AddDays(i);
                if (d <= cur) continue;
                DayEntry de = store.Get(d, false);
                if (de == null) continue;
                foreach (TaskItem o in de.Blk[it.Block])
                {
                    if (!string.Equals(o.Display, it.Task.Display, StringComparison.OrdinalIgnoreCase)) continue;
                    if (nw == Status.Doing)
                        o.Status = Status.Doing;
                    else if (old == Status.Doing && o.Status == Status.Doing)
                        o.Status = Status.Todo;
                }
            }
            Persist();
            Rebuild();
        }

        void EditTask(Item it)
        {
            TaskItem copy = it.Task.Clone();
            using (TaskEditForm f = new TaskEditForm(copy, "Atividade e anotações"))
            {
                if (f.ShowDialog(this) != DialogResult.OK) return;
            }
            int old = it.Task.Status;
            it.Task.Title = copy.Title; it.Task.Topic = copy.Topic; it.Task.Note = copy.Note;
            if (copy.Status != old) { SetStatus(it, copy.Status); return; }
            Persist();
            Rebuild();
        }

        void DeleteTask(Item it)
        {
            int total = 0;
            foreach (DayEntry d in store.Days.Values)
                foreach (TaskItem t in d.Blk[it.Block])
                    if (string.Equals(t.Display, it.Task.Display, StringComparison.OrdinalIgnoreCase)) { total++; break; }

            int scope = 1;
            if (total > 1)
            {
                using (DeleteScopeForm f = new DeleteScopeForm(it.Task.Title, total))
                {
                    if (f.ShowDialog(this) != DialogResult.OK || f.Choice == 0) return;
                    scope = f.Choice;
                }
            }
            else
            {
                if (DarkMsg.Show("Excluir \"" + it.Task.Title + "\" deste dia?", "LiSpect",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            }

            PushUndo();
            if (scope == 1)
            {
                DayEntry day = store.Get(cur, false);
                if (day != null) day.Blk[it.Block].Remove(it.Task);
            }
            else
            {
                string target = it.Task.Display;
                foreach (DayEntry d in store.Days.Values)
                {
                    if (scope == 2 && d.Date < cur) continue;
                    d.Blk[it.Block].RemoveAll(delegate (TaskItem t)
                    {
                        return string.Equals(t.Display, target, StringComparison.OrdinalIgnoreCase);
                    });
                }
            }
            Persist();
            Rebuild();
        }

        // ---------- rascunhos ----------
        static string DraftsPath { get { return Path.Combine(Store.DataDir, "rascunhos.txt"); } }

        void UpdateDraftIndicator()
        {
            bool has = false;
            try { has = File.Exists(DraftsPath) && File.ReadAllText(DraftsPath, Encoding.UTF8).Trim().Length > 0; } catch { }
            bDraft.ForeColor = has ? Color.FromArgb(250, 204, 21) : UI.Dim;
        }

        void OpenDrafts()
        {
            string curText = "";
            try { if (File.Exists(DraftsPath)) curText = File.ReadAllText(DraftsPath, Encoding.UTF8); } catch { }
            using (ScratchpadForm f = new ScratchpadForm(curText))
            {
                DialogResult r = f.ShowDialog(this);
                if (r != DialogResult.OK && r != DialogResult.Yes) return;
                try
                {
                    Directory.CreateDirectory(Store.DataDir);
                    File.WriteAllText(DraftsPath, f.Content.TrimEnd(), new UTF8Encoding(true));
                }
                catch { }
                UpdateDraftIndicator();
                if (r == DialogResult.Yes && !string.IsNullOrEmpty(f.PromoteLine))
                {
                    txtAdd.Text = f.PromoteLine;
                    AddTask();
                }
            }
        }

        void AddTask()
        {
            string text = txtAdd.Text.Trim();
            if (text.Length == 0) return;
            string title, topic;
            Fmt.SplitTitle(text, out title, out topic);
            int b = cmbBlock.SelectedIndex < 0 ? 0 : cmbBlock.SelectedIndex;
            string display = topic.Length > 0 ? title + " (" + topic + ")" : title;
            DateTime from, to; bool skipWknd;
            using (TaskRangeForm rf = new TaskRangeForm("Adicionar atividade: período", display, cur, b))
            {
                if (rf.ShowDialog(this) != DialogResult.OK) return;
                from = rf.From; to = rf.To; b = rf.SelectedBlock; skipWknd = rf.SkipWeekends;
            }
            PushUndo();
            InsertTaskInRange(title, topic, b, from, to, skipWknd);
            cmbBlock.SelectedIndex = b;
            collapsed[b] = false;
            txtAdd.Clear();
            Persist();
            Rebuild();
            txtAdd.Focus();
        }

        void RepeatTask(Item it)
        {
            DateTime from, to; int b = it.Block; bool skipWknd;
            using (TaskRangeForm rf = new TaskRangeForm("Repetir atividade: período", it.Task.Display, cur.AddDays(1), it.Block))
            {
                if (rf.ShowDialog(this) != DialogResult.OK) return;
                from = rf.From; to = rf.To; b = rf.SelectedBlock; skipWknd = rf.SkipWeekends;
            }
            PushUndo();
            InsertTaskInRange(it.Task.Title, it.Task.Topic, b, from, to, skipWknd);
            Persist();
            Rebuild();
        }

        void InsertTaskInRange(string title, string topic, int b, DateTime from, DateTime to, bool skipWknd)
        {
            bool singleDay = from == to;
            for (DateTime dt = from; dt <= to; dt = dt.AddDays(1))
            {
                if (!singleDay && skipWknd)
                {
                    if (dt.DayOfWeek == DayOfWeek.Saturday || dt.DayOfWeek == DayOfWeek.Sunday) continue;
                    DayEntry existing = store.Get(dt, false);
                    string hn;
                    int eff = existing != null ? existing.EffectiveMode : (Holidays.IsHoliday(dt, out hn) ? 1 : 0);
                    if (eff == 1) continue;
                }
                DayEntry day = store.Get(dt, true);
                if (singleDay)
                {
                    int mode = day.EffectiveMode;
                    if (mode == 1) day.Mode = (b == 2) ? 2 : 0;
                    else if (mode == 2 && b < 2) day.Mode = 0;
                }
                string keyDisplay = topic.Length > 0 ? title + " (" + topic + ")" : title;
                bool dup = false;
                foreach (TaskItem x in day.Blk[b])
                    if (string.Equals(x.Display, keyDisplay, StringComparison.OrdinalIgnoreCase)) { dup = true; break; }
                if (dup) continue;
                TaskItem t = new TaskItem();
                t.Title = title; t.Topic = topic;
                day.Blk[b].Add(t);
            }
        }

        void SetMode(int mode)
        {
            PushUndo();
            DayEntry day = store.Get(cur, true);
            day.Mode = mode;
            Persist();
            Rebuild();
        }

        // ---------- semana ----------
        void ReplicateWeek()
        {
            DateTime mon = Fmt.Monday(cur);
            DateTime next = mon.AddDays(7);
            bool any = false, clash = false;
            for (int i = 0; i < 7; i++)
            {
                DayEntry s = store.Get(mon.AddDays(i), false);
                if (s != null && s.Count > 0) any = true;
                DayEntry d = store.Get(next.AddDays(i), false);
                if (d != null && d.Count > 0) clash = true;
            }
            if (!any) { DarkMsg.Show("Esta semana ainda não tem atividades para replicar.", "LiSpect"); return; }
            if (clash && DarkMsg.Show("A próxima semana já tem atividades. Substituir pelo modelo desta semana?", "Replicar semana",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            PushUndo();
            for (int i = 0; i < 7; i++)
            {
                DayEntry s = store.Get(mon.AddDays(i), false);
                DateTime nd = next.AddDays(i);
                if (s == null || s.Count == 0) { store.Days.Remove(nd); continue; }
                DayEntry d = new DayEntry(nd);
                for (int b = 0; b < 3; b++)
                    foreach (TaskItem t in s.Blk[b])
                    {
                        TaskItem c = t.Clone();
                        c.Status = Status.Todo; c.Note = "";
                        d.Blk[b].Add(c);
                    }
                store.Days[nd] = d;
            }
            Persist();
            GoTo(next);
        }

        void DoImport()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Texto (*.txt;*.md)|*.txt;*.md|Todos|*.*";
                ofd.Title = "Importar atividades";
                if (ofd.ShowDialog(this) != DialogResult.OK) return;
                List<DayEntry> days;
                try { days = Fmt.Parse(File.ReadAllText(ofd.FileName, Encoding.UTF8)); }
                catch (Exception ex) { DarkMsg.Show("Não foi possível ler o arquivo: " + ex.Message, "LiSpect"); return; }
                if (days.Count == 0)
                {
                    DarkMsg.Show("Não encontrei dias no arquivo. Veja o formato no Manual do LiSpect.", "LiSpect");
                    return;
                }
                // As datas do arquivo são ignoradas: o usuário escolhe a segunda-feira de início.
                DateTime from, to;
                using (ImportRangeForm rf = new ImportRangeForm(cur))
                {
                    if (rf.ShowDialog(this) != DialogResult.OK) return;
                    from = rf.From; to = rf.To;
                }
                // modelo semanal: primeira ocorrência de cada dia da semana no arquivo
                DayEntry[] tpl = new DayEntry[7];
                foreach (DayEntry d in days)
                {
                    int idx = d.WeekIdx >= 0 ? d.WeekIdx : ((int)d.Date.DayOfWeek + 6) % 7;
                    if (tpl[idx] == null) tpl[idx] = d;
                }
                DateTime firstMonday = Fmt.Monday(from);
                List<DayEntry> gen = new List<DayEntry>();
                for (DateTime dt = from; dt <= to; dt = dt.AddDays(1))
                {
                    int idx = ((int)dt.DayOfWeek + 6) % 7;
                    if (tpl[idx] == null) continue;
                    DayEntry nd = new DayEntry(dt);
                    nd.Mode = tpl[idx].Mode;
                    bool firstWeek = (dt - firstMonday).TotalDays < 7;
                    for (int b = 0; b < 3; b++)
                        foreach (TaskItem t in tpl[idx].Blk[b])
                        {
                            TaskItem c = t.Clone();
                            if (!firstWeek) { c.Status = Status.Todo; c.Note = ""; }
                            nd.Blk[b].Add(c);
                        }
                    gen.Add(nd);
                }
                days = gen;
                if (days.Count == 0)
                {
                    DarkMsg.Show("Nenhum dia do arquivo corresponde ao período escolhido.", "LiSpect");
                    return;
                }

                bool exists = false;
                foreach (DayEntry d in days)
                {
                    DayEntry o = store.Get(d.Date, false);
                    if (o != null && o.Count > 0) { exists = true; break; }
                }
                bool overwrite = false;
                if (exists)
                {
                    DialogResult r = DarkMsg.Show(
                        "Já existem atividades nesses dias.\n\nSim = sobrescrever os dias do arquivo\nNão = apenas incluir o que for novo\nCancelar = nada",
                        "Importar", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (r == DialogResult.Cancel) return;
                    overwrite = r == DialogResult.Yes;
                }
                PushUndo();
                foreach (DayEntry d in days)
                {
                    DayEntry o = store.Get(d.Date, false);
                    if (o == null || overwrite) { store.Days[d.Date] = d; continue; }
                    if (d.Mode >= 0) o.Mode = d.Mode;
                    for (int b = 0; b < 3; b++)
                        foreach (TaskItem t in d.Blk[b])
                        {
                            bool found = false;
                            foreach (TaskItem x in o.Blk[b])
                                if (string.Equals(x.Display, t.Display, StringComparison.OrdinalIgnoreCase)) { found = true; break; }
                            if (!found) o.Blk[b].Add(t);
                        }
                }
                Persist();
                DateTime first = days[0].Date;
                foreach (DayEntry d in days) if (d.Date == DateTime.Today) first = d.Date;
                GoTo(first);
            }
        }

        void DoExport()
        {
            DateTime mon = Fmt.Monday(cur);
            List<DayEntry> days = new List<DayEntry>();
            for (int i = 0; i < 7; i++)
            {
                DayEntry d = store.Get(mon.AddDays(i), false);
                if (d != null) days.Add(d);
            }
            if (days.Count == 0) { DarkMsg.Show("Não há dados nesta semana.", "LiSpect"); return; }
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Texto (*.txt)|*.txt";
                sfd.FileName = "lispect_semana_" + mon.ToString("yyyy-MM-dd") + ".txt";
                if (sfd.ShowDialog(this) != DialogResult.OK) return;
                File.WriteAllText(sfd.FileName, Fmt.Serialize(days), new UTF8Encoding(true));
            }
        }

        // ---------- Sync ----------
        void ShowSync()
        {
            string text = BuildSync();
            using (TextForm f = new TextForm("Resumo da Sync", text)) f.ShowDialog(this);
        }

        string BuildSync()
        {
            DateTime mon = Fmt.Monday(cur);
            List<string> working = new List<string>(), did = new List<string>(), next = new List<string>(), issues = new List<string>();
            Dictionary<string, TaskItem> seen = new Dictionary<string, TaskItem>();
            Dictionary<string, int> blockOf = new Dictionary<string, int>();
            List<string> order = new List<string>();
            for (int i = 0; i < 7; i++)
            {
                DateTime d = mon.AddDays(i);
                if (d > DateTime.Today && mon <= DateTime.Today) break;
                DayEntry de = store.Get(d, false);
                if (de == null) continue;
                for (int b = 0; b < 2; b++)   // Sync é sobre o trabalho: prioritário e iniciativas
                    foreach (TaskItem t in de.Blk[b])
                    {
                        string key = t.Title.ToLower();
                        TaskItem prev;
                        if (!seen.TryGetValue(key, out prev)) { seen[key] = t.Clone(); blockOf[key] = b; order.Add(key); }
                        else
                        {
                            if (t.Status > prev.Status && t.Status != Status.Dropped || t.Status == Status.Issue) prev.Status = t.Status;
                            if (t.Note.Length > 0) prev.Note = t.Note;
                        }
                    }
            }
            foreach (string key in order)
            {
                TaskItem t = seen[key];
                string line = t.Display;
                string firstNote = t.Note.Length > 0 ? t.Note.Split('\n')[0].Trim() : "";
                if (t.Status == Status.Doing) { working.Add(t.Display); did.Add(firstNote.Length > 0 ? line + ": " + firstNote : line + " (em andamento)"); }
                else if (t.Status == Status.Done) did.Add(firstNote.Length > 0 ? line + ": " + firstNote + " (concluído)" : line + " (concluído)");
                else if (t.Status == Status.Issue) issues.Add(firstNote.Length > 0 ? line + ": " + firstNote : line);
                if (t.Status == Status.Doing) next.Add("Seguir com " + line);
                else if (t.Status == Status.Todo && blockOf[key] == 0 && next.Count < 4) next.Add("Começar " + line);
            }
            StringBuilder sb = new StringBuilder();
            sb.Append("Oi, pessoal! Segue minha Sync da semana.\n\n");
            sb.Append("1) No que estou trabalhando\n").Append(Bullets(working, "Ainda definindo o foco da semana.")).Append("\n");
            sb.Append("2) O que fiz / estou fazendo\n").Append(Bullets(did, "Semana começando, ainda sem entregas para contar.")).Append("\n");
            sb.Append("3) Próximos passos\n").Append(Bullets(next, "Seguir o planejamento da semana.")).Append("\n");
            sb.Append("4) Impedimentos\n").Append(Bullets(issues, "Nenhum por enquanto, tudo tranquilo por aqui!"));
            return sb.ToString();
        }

        static string Bullets(List<string> l, string empty)
        {
            if (l.Count == 0) return "- " + empty + "\n";
            StringBuilder sb = new StringBuilder();
            foreach (string s in l) sb.Append("- ").Append(s).Append("\n");
            return sb.ToString();
        }

        void RefreshBlockCombo()
        {
            int idx = cmbBlock.SelectedIndex >= 0 ? cmbBlock.SelectedIndex : 0;
            cmbBlock.Items.Clear();
            for (int i = 0; i < 3; i++) cmbBlock.Items.Add(Blocks.Names[i]);
            cmbBlock.SelectedIndex = Math.Max(0, Math.Min(2, idx));
        }

        // ---------- lembretes ----------
        void DoSettings()
        {
            using (SettingsForm f = new SettingsForm(cfg))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                {
                    cfg.Save();
                    RefreshBlockCombo();
                    Persist();
                    Rebuild();
                }
            }
        }

        void OnTimer(object sender, EventArgs e)
        {
            DateTime now = DateTime.Now;
            string today = now.ToString("yyyy-MM-dd");
            if ((int)now.DayOfWeek == cfg.ReminderDay && cfg.LastReminder != today &&
                now.Hour * 60 + now.Minute >= cfg.ReminderHour * 60 + cfg.ReminderMin)
            {
                cfg.LastReminder = today; cfg.Save();
                pendingAction = "week";
                tray.ShowBalloonTip(10000, "LiSpect", "Hora de deixar a próxima semana organizada. Clique aqui.", ToolTipIcon.Info);
            }
            else if (cfg.SyncReminder && (now.DayOfWeek == DayOfWeek.Monday || now.DayOfWeek == DayOfWeek.Wednesday) &&
                cfg.LastSync != today && now.Hour * 60 + now.Minute >= cfg.SyncHour * 60 + cfg.SyncMin &&
                now.Hour * 60 + now.Minute <= cfg.SyncHour * 60 + cfg.SyncMin + 90)
            {
                cfg.LastSync = today; cfg.Save();
                pendingAction = "sync";
                tray.ShowBalloonTip(10000, "LiSpect",
                    string.Format("Lembrete da Sync ({0:D2}:{1:D2}). Clique para gerar o resumo.", cfg.SyncHour, cfg.SyncMin),
                    ToolTipIcon.Info);
            }
        }

        void OnBalloonClicked(object sender, EventArgs e)
        {
            string a = pendingAction;
            pendingAction = "";
            if (a == "week")
            {
                ShowForm();
                GoTo(DateTime.Today.AddDays(7));
                if (DarkMsg.Show(this, "Replicar a semana atual para a próxima?\n(Os status voltam para \"não iniciado\".)",
                    "Organizar a semana", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cur = DateTime.Today;
                    ReplicateWeek();
                }
            }
            else if (a == "sync")
            {
                ShowForm();
                GoTo(DateTime.Today);
                ShowSync();
            }
        }

        // ---------- iniciar com o Windows ----------
        const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

        static bool IsAutostart()
        {
            using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RunKey, false))
                return k != null && k.GetValue("LiSpect") != null;
        }

        static void SetAutostart(bool on)
        {
            using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RunKey, true))
            {
                if (k == null) return;
                if (on) k.SetValue("LiSpect", "\"" + Application.ExecutablePath + "\" /min");
                else k.DeleteValue("LiSpect", false);
            }
        }
    }
}

