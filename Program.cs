using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace CurrencyConverter
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            Application.EnableVisualStyles();
            var repo = new JsonRateRepository();
            string dir = Path.Combine(Application.StartupPath, "Data");
            if (Directory.Exists(dir))
                foreach (var file in Directory.GetFiles(dir, "*.json"))
                    try { repo.ImportShahd(file); }
                    catch (Exception ex) { Ui.MsgShahd("فشل قراءة " + Path.GetFileName(file) + ": " + ex.Message); }
            while (true)
            {
                using (var login = new LoginForm())
                    if (login.ShowDialog() != DialogResult.OK) break;
                var main = new MainForm(repo);
                Application.Run(main);
                if (!main.LoggedOut) break;
            }
        }
    }

    public static class Ui
    {
        public static readonly Color Dark = Color.FromArgb(23, 59, 94), Blue = Color.FromArgb(36, 107, 160);
        public static void MsgShahd(string text)
        {
            MessageBox.Show(text, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign);
        }
    }

    public abstract class BaseForm : Form
    {
        protected BaseForm()
        {
            RightToLeft = RightToLeft.Yes; RightToLeftLayout = true;
            Font = new Font("Segoe UI", 11); BackColor = Color.FromArgb(245, 247, 250);
            Text = "Currency Converter Application"; StartPosition = FormStartPosition.CenterScreen;
        }
        protected T AddShahd<T>(T c, int x, int y, int w = 200) where T : Control
        {
            c.SetBounds(x, y, w, 32); Controls.Add(c); return c;
        }
        protected Label TitleShahd(string text, int x, int y, int w = 400) { return AddShahd(new Label { Text = text }, x, y, w); }
        protected Button BtnShahd(string text, int x, int y, EventHandler click, int w = 160)
        {
            var b = AddShahd(new Button { Text = text, BackColor = Ui.Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat }, x, y, w);
            b.Click += click; return b;
        }
        protected ComboBox ComboShahd(int x, int y, int w = 200) { return AddShahd(new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }, x, y, w); }
        protected DataGridView GridShahd(int x, int y, params string[] headers)
        {
            var g = AddShahd(new DataGridView
            {
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false,
                MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White
            }, x, y);
            g.Size = new Size(620, 340);
            foreach (var h in headers) g.Columns.Add(h, h);
            // منع الترتيب بالنقر على رأس العمود حتى يبقى رقم الصف مطابقاً لترتيب القائمة
            foreach (DataGridViewColumn c in g.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
            return g;
        }
    }

    public class LoginForm : BaseForm
    {
        public LoginForm()
        {
            ClientSize = new Size(460, 280);
            TitleShahd("نظام تحويل العملات", 140, 25);
            TitleShahd("اسم المستخدم", 40, 80, 120); var user = AddShahd(new TextBox(), 170, 80, 240);
            TitleShahd("كلمة المرور", 40, 130, 120); var pass = AddShahd(new TextBox { UseSystemPasswordChar = true }, 170, 130, 240);
            AcceptButton = BtnShahd("تسجيل الدخول", 40, 190, (s, e) =>
            {
                if (user.Text == "Admin" && pass.Text == "123") DialogResult = DialogResult.OK;
                else { Ui.MsgShahd("اسم المستخدم أو كلمة المرور غير صحيحة"); pass.Clear(); pass.Focus(); }
            }, 370);
        }
    }

    public class MainForm : BaseForm
    {
        private readonly Panel content = new Panel { Dock = DockStyle.Fill };
        private readonly Panel side = new Panel { Dock = DockStyle.Left, Width = 190, BackColor = Ui.Dark };
        public IRateRepository Repo { get; private set; }
        public List<Tuple<string, string>> Favorites { get; private set; }
        public bool LoggedOut { get; private set; }

        public MainForm(IRateRepository repo)
        {
            Repo = repo; Favorites = new List<Tuple<string, string>>();
            ClientSize = new Size(880, 540); MinimumSize = Size;
            Controls.Add(content); Controls.Add(side);
            NavShahd("القائمة", () => side.Width = side.Width > 60 ? 50 : 190);
            NavShahd("الرئيسية", () => OpenShahd(new HomePage()), typeof(HomePage));
            NavShahd("أسعار العملات", () => OpenShahd(new RatesPage(this)), typeof(RatesPage));
            NavShahd("تحويل العملات", () => OpenShahd(new ConvertPage(this)), typeof(ConvertPage));
            NavShahd("المفضلة", () => OpenShahd(new FavoritesPage(this)), typeof(FavoritesPage));
            NavShahd("التحليل التاريخي", () => OpenShahd(new HistoryPage(this)), typeof(HistoryPage));
            NavShahd("تسجيل الخروج", () => { LoggedOut = true; Favorites.Clear(); Close(); });
            OpenShahd(new HomePage());
        }
        private void NavShahd(string text, Action action, Type pageType = null)
        {
            var b = new Button { Text = text, Tag = pageType, Dock = DockStyle.Top, Height = 52, FlatStyle = FlatStyle.Flat, ForeColor = Color.White };
            b.FlatAppearance.BorderSize = 0;
            b.Click += (s, e) => action();
            side.Controls.Add(b); b.BringToFront();
        }
        // تلوين زر الصفحة المفتوحة حالياً في القائمة الجانبية
        private void HighlightShahd(Type pageType)
        {
            foreach (Control c in side.Controls) c.BackColor = Equals(c.Tag, pageType) ? Ui.Blue : Ui.Dark;
        }
        public void OpenShahd(BaseForm page)
        {
            HighlightShahd(page.GetType());
            while (content.Controls.Count > 0) content.Controls[0].Dispose();
            page.TopLevel = false; page.FormBorderStyle = FormBorderStyle.None; page.Dock = DockStyle.Fill;
            content.Controls.Add(page); page.Show();
        }
    }
}
