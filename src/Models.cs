using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace LiSpect
{
    public static class Status
    {
        public const int Todo = 0, Doing = 1, Done = 2, Issue = 3, Dropped = 4;
        public static readonly string[] Emoji = { "\u23F3", "\U0001F4BB", "\u2714\uFE0F", "\u26A0\uFE0F", "\u274C" };
        public static readonly string[] Names = { "Não iniciado", "Iniciado", "Feito", "Impedimento / não entregue", "Descartado" };
    }

    public static class Blocks
    {
        public static readonly string[] Names = { "Prioritário", "Iniciativas", "Desenvolvimento Pessoal" };
        public static readonly string[] Full = { "Bloco Prioritário (Obrigatório / Core)", "Bloco Iniciativas (Melhorias / Extras do Trabalho)", "Bloco Desenvolvimento Pessoal (Estudos)" };
    }

    public class TaskItem
    {
        public int Status;
        public string Title = "";
        public string Topic = "";
        public string Note = "";

        public string Display
        {
            get { return Topic.Length > 0 ? Title + " (" + Topic + ")" : Title; }
        }

        public TaskItem Clone()
        {
            TaskItem t = new TaskItem();
            t.Status = Status; t.Title = Title; t.Topic = Topic; t.Note = Note;
            return t;
        }
    }

    public class DayEntry
    {
        public DateTime Date;
        // -1 automático (feriado => sem tarefas), 0 normal, 1 sem expediente, 2 somente desenvolvimento pessoal
        public int Mode = -1;
        public int WeekIdx = -1;   // 0 = segunda ... 6 = domingo, conforme o nome no cabeçalho
        public List<TaskItem>[] Blk = new List<TaskItem>[3];

        public DayEntry(DateTime d)
        {
            Date = d.Date;
            for (int i = 0; i < 3; i++) Blk[i] = new List<TaskItem>();
        }

        public int Count
        {
            get { return Blk[0].Count + Blk[1].Count + Blk[2].Count; }
        }

        public int EffectiveMode
        {
            get
            {
                if (Mode >= 0) return Mode;
                string n;
                return Holidays.IsHoliday(Date, out n) ? 1 : 0;
            }
        }
    }

    public static class Holidays
    {
        static DateTime Easter(int y)
        {
            int a = y % 19, b = y / 100, c = y % 100, d = b / 4, e = b % 4;
            int f = (b + 8) / 25, g = (b - f + 1) / 3;
            int h = (19 * a + b - d - g + 15) % 30;
            int i = c / 4, k = c % 4;
            int l = (32 + 2 * e + 2 * i - h - k) % 7;
            int m = (a + 11 * h + 22 * l) / 451;
            int month = (h + l - 7 * m + 114) / 31;
            int day = ((h + l - 7 * m + 114) % 31) + 1;
            return new DateTime(y, month, day);
        }

        public static bool IsHoliday(DateTime d, out string name)
        {
            name = null;
            string[] fixedH = { "01-01|Confraternização Universal", "04-21|Tiradentes", "05-01|Dia do Trabalho", "09-07|Independência",
                                "10-12|Nossa Sra. Aparecida", "11-02|Finados", "11-15|Proclamação da República",
                                "11-20|Consciência Negra", "12-25|Natal" };
            string key = d.ToString("MM-dd", CultureInfo.InvariantCulture);
            foreach (string s in fixedH)
            {
                if (s.StartsWith(key + "|")) { name = s.Substring(6); return true; }
            }
            DateTime easter = Easter(d.Year);
            if (d.Date == easter.AddDays(-48).Date) { name = "Segunda de Carnaval"; return true; }
            if (d.Date == easter.AddDays(-47).Date) { name = "Terça de Carnaval"; return true; }
            if (d.Date == easter.AddDays(-2).Date) { name = "Sexta-feira Santa"; return true; }
            if (d.Date == easter.AddDays(60).Date) { name = "Corpus Christi"; return true; }
            return false;
        }
    }

    public static class Fmt
    {
        public static readonly string[] DayNames = { "Domingo", "Segunda", "Terça", "Quarta", "Quinta", "Sexta", "Sábado" };

        static readonly Regex DayRx = new Regex(
            @"^[^\p{L}]*(Segunda|Ter[cç]a|Quarta|Quinta|Sexta|S[aá]bado|Domingo)(?:-feira)?\s*(?:[-–:]\s*)?(?:(\d{1,2})\.(\d{1,2})(?:\.(\d{4}))?)?\s*:?\s*(?:\|\s*(\w+))?\s*$",
            RegexOptions.IgnoreCase);
        static readonly Regex TaskRx = new Regex(@"^\[([^\]]*)\]\s*(.*)$");
        static readonly Regex TopicRx = new Regex(@"^(.*?)\s*\((.*)\)\s*$");

        public static DateTime Monday(DateTime d)
        {
            return d.Date.AddDays(-(((int)d.DayOfWeek + 6) % 7));
        }

        public static string DayLabel(DateTime d)
        {
            return DayNames[(int)d.DayOfWeek] + " - " + d.ToString("dd.MM", CultureInfo.InvariantCulture);
        }

        public static void SplitTitle(string text, out string title, out string topic)
        {
            text = (text ?? "").Trim().TrimEnd(';').Trim();
            Match m = TopicRx.Match(text);
            if (m.Success && m.Groups[1].Value.Trim().Length > 0)
            {
                title = m.Groups[1].Value.Trim();
                topic = m.Groups[2].Value.Trim();
            }
            else
            {
                title = text;
                topic = "";
            }
        }

        static int ParseStatus(string tag)
        {
            if (tag.Contains("\u23F3")) return Status.Todo;
            if (tag.Contains("\U0001F4BB")) return Status.Doing;
            if (tag.Contains("\u2714") || tag.Contains("\u2713") || tag.Trim().ToLower() == "x") return Status.Done;
            if (tag.Contains("\u26A0")) return Status.Issue;
            if (tag.Contains("\u274C") || tag.Contains("\u2716")) return Status.Dropped;
            return Status.Todo;
        }

        static DateTime BuildDate(int day, int month, string yearText)
        {
            int year;
            DateTime today = DateTime.Today;
            if (!string.IsNullOrEmpty(yearText)) year = int.Parse(yearText);
            else
            {
                year = today.Year;
                DateTime probe;
                try { probe = new DateTime(year, month, day); } catch { return DateTime.MinValue; }
                if ((probe - today).TotalDays > 200) year--;
                else if ((probe - today).TotalDays < -200) year++;
            }
            try { return new DateTime(year, month, day); } catch { return DateTime.MinValue; }
        }

        // Aceita o formato do LiSpect (## / # / [x]) e também o texto original do lispect.md.
        public static List<DayEntry> Parse(string text)
        {
            List<DayEntry> result = new List<DayEntry>();
            DayEntry cur = null;
            int block = 0;
            foreach (string raw in text.Split('\n'))
            {
                string line = raw.Replace("\r", "").Replace("\\[", "[").Replace("\\]", "]")
                                 .Replace("*", "").Replace("\uFE0F", "").Trim();
                if (line.Length == 0) continue;

                if (!line.StartsWith("["))
                {
                    Match dm = DayRx.Match(line);
                    if (dm.Success)
                    {
                        string wn = dm.Groups[1].Value.ToLower();
                        int wIdx = wn.StartsWith("seg") ? 0 : wn.StartsWith("ter") ? 1 : wn.StartsWith("qua") ? 2 :
                                   wn.StartsWith("qui") ? 3 : wn.StartsWith("sex") ? 4 : wn.StartsWith("s") ? 5 : 6;
                        DateTime d;
                        if (dm.Groups[2].Success && dm.Groups[2].Value.Length > 0)
                            d = BuildDate(int.Parse(dm.Groups[2].Value), int.Parse(dm.Groups[3].Value), dm.Groups[4].Value);
                        else
                            d = Monday(DateTime.Today).AddDays(wIdx);   // sem data: só vale a ordem dos dias
                        if (d == DateTime.MinValue) { cur = null; continue; }
                        cur = new DayEntry(d);
                        cur.WeekIdx = wIdx;
                        string mode = dm.Groups[5].Value.ToLower();
                        if (mode == "feriado") cur.Mode = 1;
                        else if (mode == "pessoal") cur.Mode = 2;
                        else if (mode == "normal") cur.Mode = 0;
                        result.Add(cur);
                        block = 0;
                        continue;
                    }
                    string low = line.ToLower();
                    if (low.Contains("priorit") || (Blocks.Names[0].Length > 0 && low.Contains(Blocks.Names[0].ToLower()))) { block = 0; continue; }
                    if (low.Contains("iniciativ") || (Blocks.Names[1].Length > 0 && low.Contains(Blocks.Names[1].ToLower()))) { block = 1; continue; }
                    if (low.Contains("pessoal") || low.Contains("desenvolvimento") || (Blocks.Names[2].Length > 0 && low.Contains(Blocks.Names[2].ToLower()))) { block = 2; continue; }
                    continue;
                }

                Match tm = TaskRx.Match(line);
                if (!tm.Success || cur == null) continue;
                TaskItem t = new TaskItem();
                t.Status = ParseStatus(tm.Groups[1].Value);
                string rest = tm.Groups[2].Value.Trim();
                int sep = rest.IndexOf(" :: ", StringComparison.Ordinal);
                string note = "";
                if (sep >= 0)
                {
                    note = rest.Substring(sep + 4).Trim().Replace("<br>", "\n");
                    rest = rest.Substring(0, sep);
                }
                string title, topic;
                SplitTitle(rest, out title, out topic);
                if (title.Length == 0) continue;
                t.Title = title; t.Topic = topic; t.Note = note;
                cur.Blk[block].Add(t);
            }
            return result;
        }

        public static string Serialize(IEnumerable<DayEntry> days)
        {
            StringBuilder sb = new StringBuilder();
            foreach (DayEntry d in days)
            {
                sb.Append("## ").Append(DayNames[(int)d.Date.DayOfWeek]).Append(" - ")
                  .Append(d.Date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture));
                if (d.Mode == 1) sb.Append(" | feriado");
                else if (d.Mode == 2) sb.Append(" | pessoal");
                else if (d.Mode == 0) sb.Append(" | normal");
                sb.Append("\r\n");
                for (int b = 0; b < 3; b++)
                {
                    sb.Append("# ").Append(Blocks.Names[b]).Append("\r\n");
                    foreach (TaskItem t in d.Blk[b])
                    {
                        sb.Append("[").Append(Status.Emoji[t.Status]).Append("] ").Append(t.Display);
                        if (t.Note.Length > 0)
                            sb.Append(" :: ").Append(t.Note.Replace("\r", "").Replace("\n", "<br>"));
                        sb.Append("\r\n");
                    }
                }
                sb.Append("\r\n");
            }
            return sb.ToString();
        }
    }

    public class Store
    {
        public SortedDictionary<DateTime, DayEntry> Days = new SortedDictionary<DateTime, DayEntry>();
        readonly string path;

        public Store(string p) { path = p; }

        public static string DataDir
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LiSpect"); }
        }

        public void Load()
        {
            if (!File.Exists(path)) return;
            foreach (DayEntry d in Fmt.Parse(File.ReadAllText(path, Encoding.UTF8))) Days[d.Date] = d;
        }

        public void Save()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            List<DayEntry> keep = new List<DayEntry>();
            foreach (DayEntry d in Days.Values) if (d.Count > 0 || d.Mode >= 0) keep.Add(d);
            string tmp = path + ".tmp";
            File.WriteAllText(tmp, Fmt.Serialize(keep), new UTF8Encoding(true));
            File.Copy(tmp, path, true);
            File.Delete(tmp);
        }

        public DayEntry Get(DateTime d, bool create)
        {
            DayEntry e;
            if (Days.TryGetValue(d.Date, out e)) return e;
            if (!create) return null;
            e = new DayEntry(d);
            Days[d.Date] = e;
            return e;
        }
    }

    public class Settings
    {
        public int ReminderDay = 5;
        public int ReminderHour = 16;
        public int ReminderMin = 0;
        public bool TopMost = true;
        public bool ShowInTaskbar = true;
        public bool SyncReminder = true;
        public int SyncHour = 10;
        public int SyncMin = 50;
        public string[] BlockNames = new string[] { "Prioritário", "Iniciativas", "Desenvolvimento Pessoal" };
        public string LastReminder = "";
        public string LastSync = "";

        static string FilePath { get { return Path.Combine(Store.DataDir, "config.txt"); } }

        public void ApplyBlocks()
        {
            string[] def = new string[] { "Prioritário", "Iniciativas", "Desenvolvimento Pessoal" };
            for (int i = 0; i < 3; i++)
            {
                string n = (BlockNames[i] ?? "").Trim();
                BlockNames[i] = n.Length > 0 ? n : def[i];
                Blocks.Names[i] = BlockNames[i];
            }
        }

        public static Settings Load()
        {
            Settings s = new Settings();
            try
            {
                if (!File.Exists(FilePath)) { s.ApplyBlocks(); return s; }
                foreach (string line in File.ReadAllLines(FilePath, Encoding.UTF8))
                {
                    int i = line.IndexOf('=');
                    if (i < 0) continue;
                    string k = line.Substring(0, i).Trim(), v = line.Substring(i + 1).Trim();
                    switch (k)
                    {
                        case "ReminderDay": s.ReminderDay = int.Parse(v); break;
                        case "ReminderHour": s.ReminderHour = int.Parse(v); break;
                        case "ReminderMin": s.ReminderMin = int.Parse(v); break;
                        case "TopMost": s.TopMost = v == "1"; break;
                        case "ShowInTaskbar": s.ShowInTaskbar = v == "1"; break;
                        case "SyncReminder": s.SyncReminder = v == "1"; break;
                        case "SyncHour": s.SyncHour = int.Parse(v); break;
                        case "SyncMin": s.SyncMin = int.Parse(v); break;
                        case "Block0": if (v.Length > 0) s.BlockNames[0] = v; break;
                        case "Block1": if (v.Length > 0) s.BlockNames[1] = v; break;
                        case "Block2": if (v.Length > 0) s.BlockNames[2] = v; break;
                        case "LastReminder": s.LastReminder = v; break;
                        case "LastSync": s.LastSync = v; break;
                    }
                }
            }
            catch { }
            s.ApplyBlocks();
            return s;
        }

        public void Save()
        {
            try
            {
                ApplyBlocks();
                Directory.CreateDirectory(Store.DataDir);
                File.WriteAllLines(FilePath, new string[] {
                    "ReminderDay=" + ReminderDay, "ReminderHour=" + ReminderHour, "ReminderMin=" + ReminderMin,
                    "TopMost=" + (TopMost ? "1" : "0"), "ShowInTaskbar=" + (ShowInTaskbar ? "1" : "0"),
                    "SyncReminder=" + (SyncReminder ? "1" : "0"), "SyncHour=" + SyncHour, "SyncMin=" + SyncMin,
                    "Block0=" + BlockNames[0], "Block1=" + BlockNames[1], "Block2=" + BlockNames[2],
                    "LastReminder=" + LastReminder, "LastSync=" + LastSync }, new UTF8Encoding(true));
            }
            catch { }
        }
    }
}
