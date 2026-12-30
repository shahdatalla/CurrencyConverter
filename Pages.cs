using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter
{
    public class HomePage : BaseForm
    {
        public HomePage()
        {
            TitleShahd("نظام تحويل العملات", 30, 30);
            TitleShahd("مرحباً بك في نظام تحويل العملات", 30, 80);
            TitleShahd("إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً", 30, 130, 550);
            TitleShahd("اختر إحدى الوظائف من القائمة الجانبية", 30, 180);
        }
    }

    public class RatesPage : BaseForm
    {
        static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            {"USD","دولار أمريكي"},{"ILS","شيكل"},{"JOD","دينار أردني"},{"EGP","جنيه مصري"},{"SAR","ريال سعودي"},
            {"AED","درهم إماراتي"},{"KWD","دينار كويتي"},{"QAR","ريال قطري"},{"BHD","دينار بحريني"},{"OMR","ريال عماني"},{"TRY","ليرة تركية"}
        };
        private readonly IRateRepository repo;
        private readonly ComboBox dates;
        private readonly DataGridView grid;
        private readonly Label info;

        public RatesPage(MainForm main)
        {
            repo = main.Repo;
            TitleShahd("أسعار العملات اليومية", 30, 20);
            TitleShahd("التاريخ", 30, 65, 70); dates = ComboShahd(110, 65);
            BtnShahd("استيراد JSON", 490, 65, ImportShahd);
            grid = GridShahd(30, 115, "الرمز", "العملة", "لكل دولار");
            info = TitleShahd("", 30, 470, 600);
            dates.SelectedIndexChanged += (s, e) => ShowSheetShahd();
            LoadDatesShahd();
        }
        private void LoadDatesShahd()
        {
            dates.Items.Clear();
            foreach (var s in repo.All) dates.Items.Add(s.Date.ToString("yyyy-MM-dd"));
            if (dates.Items.Count > 0) dates.SelectedIndex = dates.Items.Count - 1;
            else info.Text = "لا توجد أسعار، استورد ملف JSON";
        }
        private void ShowSheetShahd()
        {
            var sheet = repo.All[dates.SelectedIndex];
            grid.Rows.Clear();
            foreach (var r in sheet.Rates)
                grid.Rows.Add(r.Key, Names.ContainsKey(r.Key) ? Names[r.Key] : r.Key, r.Value.ToString("F4"));
            info.Text = "عدد العملات: " + sheet.Rates.Count + "    تاريخ البيانات: " + dates.Text;
        }
        private void ImportShahd(object sender, EventArgs e)
        {
            using (var d = new OpenFileDialog { Filter = "JSON|*.json", Multiselect = true })
            {
                if (d.ShowDialog() != DialogResult.OK) return;
                foreach (var file in d.FileNames)
                    try { repo.ImportShahd(file); }
                    catch (Exception ex) { Ui.MsgShahd("فشل قراءة " + Path.GetFileName(file) + ": " + ex.Message); }
                LoadDatesShahd();
            }
        }
    }

    public class ConvertPage : BaseForm
    {
        private readonly RateSheet sheet;
        private readonly ComboBox from, to;
        private readonly TextBox amount, result;
        private readonly Label rate;

        public ConvertPage(MainForm main, string source = "USD", string target = "ILS")
        {
            sheet = main.Repo.Latest;
            TitleShahd("تحويل العملات", 30, 20);
            if (sheet == null) { TitleShahd("لا توجد أسعار متاحة", 30, 70); return; }
            TitleShahd("أحدث تاريخ للأسعار: " + sheet.Date.ToString("yyyy-MM-dd"), 30, 55);
            TitleShahd("من عملة", 30, 100, 150); from = ComboShahd(200, 100, 260);
            TitleShahd("المبلغ", 30, 145, 150); amount = AddShahd(new TextBox { Text = "100" }, 200, 145, 260);
            BtnShahd("تبديل العملات", 200, 190, (s, e) => { var t = from.SelectedItem; from.SelectedItem = to.SelectedItem; to.SelectedItem = t; }, 260);
            TitleShahd("إلى عملة", 30, 235, 150); to = ComboShahd(200, 235, 260);
            TitleShahd("المبلغ بعد التحويل", 30, 280, 160); result = AddShahd(new TextBox { ReadOnly = true }, 200, 280, 260);
            foreach (var code in sheet.Rates.Keys) { from.Items.Add(code); to.Items.Add(code); }
            from.SelectedItem = sheet.Rates.ContainsKey(source) ? source : "USD";
            to.SelectedItem = sheet.Rates.ContainsKey(target) ? target : "USD";
            BtnShahd("تحويل", 390, 325, (s, e) => CalculateShahd(true), 100);
            BtnShahd("إضافة للمفضلة", 200, 325, (s, e) =>
            {
                var pair = Tuple.Create(from.Text, to.Text);
                if (main.Favorites.Contains(pair)) Ui.MsgShahd("الزوج موجود مسبقاً");
                else { main.Favorites.Add(pair); Ui.MsgShahd("تمت الإضافة للمفضلة"); }
            });
            rate = TitleShahd("", 200, 375);
            from.SelectedIndexChanged += (s, e) => CalculateShahd(false);
            to.SelectedIndexChanged += (s, e) => CalculateShahd(false);
            amount.TextChanged += (s, e) => CalculateShahd(false);
            CalculateShahd(false);
        }
        private void CalculateShahd(bool warn)
        {
            if (from.SelectedItem == null || to.SelectedItem == null) return;
            decimal f = sheet.Rates[from.Text], t = sheet.Rates[to.Text], value;
            rate.Text = "\u200E1 " + from.Text + " = " + (t / f).ToString("F6") + " " + to.Text;
            result.Clear();
            try
            {
                if (!decimal.TryParse(amount.Text, out value) || value < 0) { if (warn) Ui.MsgShahd("أدخل مبلغاً رقمياً غير سالب"); return; }
                result.Text = Converter.ConvertShahd(value, f, t).ToString("F4") + " " + to.Text;
            }
            catch (OverflowException) { if (warn) Ui.MsgShahd("المبلغ كبير جداً"); }
        }
    }

    public class FavoritesPage : BaseForm
    {
        public FavoritesPage(MainForm main)
        {
            TitleShahd("التحويلات المفضلة", 30, 20);
            var grid = GridShahd(30, 115, "من عملة", "إلى عملة");
            foreach (var p in main.Favorites) grid.Rows.Add(p.Item1, p.Item2);
            Action use = () =>
            {
                if (grid.CurrentRow == null) return;
                var p = main.Favorites[grid.CurrentRow.Index];
                BeginInvoke(new Action(() => main.OpenShahd(new ConvertPage(main, p.Item1, p.Item2))));
            };
            BtnShahd("استخدام الزوج", 30, 65, (s, e) => use());
            BtnShahd("حذف المحدد", 210, 65, (s, e) =>
            {
                if (grid.CurrentRow == null) return;
                int i = grid.CurrentRow.Index;
                main.Favorites.RemoveAt(i); grid.Rows.RemoveAt(i);
            });
            grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) use(); };
            TitleShahd("انقر نقراً مزدوجاً على الصف لاستخدام الزوج", 30, 470);
        }
    }

    public class HistoryPage : BaseForm
    {
        public HistoryPage(MainForm main)
        {
            var all = main.Repo.All;
            TitleShahd("التحليل التاريخي مقابل الدولار", 30, 15);
            TitleShahd("من تاريخ", 30, 55, 80); var start = PickerShahd(120, 55);
            TitleShahd("إلى تاريخ", 30, 100, 80); var end = PickerShahd(120, 100);
            TitleShahd("العملة", 390, 55, 60); var currency = ComboShahd(460, 55, 160);
            if (all.Count > 0) { start.Value = all[0].Date; end.Value = all[all.Count - 1].Date; }
            foreach (var c in all.SelectMany(s => s.Rates.Keys).Distinct().Where(c => c != "USD")) currency.Items.Add(c);
            if (currency.Items.Contains("ILS")) currency.SelectedItem = "ILS";
            var chart = AddShahd(new Chart(), 30, 145); chart.Size = new Size(620, 300);
            var area = new ChartArea(); chart.ChartAreas.Add(area);
            area.AxisX.Title = "التاريخ"; area.AxisY.Title = "وحدات لكل دولار";
            area.AxisX.Interval = 1; area.AxisY.IsStartedFromZero = false; area.AxisY.LabelStyle.Format = "F4";
            var line = chart.Series.Add("rate");
            line.ChartType = SeriesChartType.Line; line.BorderWidth = 3; line.MarkerStyle = MarkerStyle.Circle; line.MarkerSize = 8;
            var stats = TitleShahd("", 30, 460, 640);
            BtnShahd("عرض الرسم", 460, 100, (s, e) =>
            {
                line.Points.Clear(); stats.Text = "";
                if (start.Value.Date > end.Value.Date) { Ui.MsgShahd("تاريخ البداية يجب أن يسبق تاريخ النهاية"); return; }
                var values = new List<decimal>();
                foreach (var sheet in all.Where(x => x.Date >= start.Value.Date && x.Date <= end.Value.Date))
                {
                    decimal v;
                    if (!sheet.Rates.TryGetValue(currency.Text, out v)) continue;
                    values.Add(v); line.Points.AddXY(sheet.Date.ToString("dd-MM"), v);
                }
                if (values.Count == 0) { Ui.MsgShahd("لا توجد بيانات في هذه الفترة"); return; }
                stats.Text = string.Format("عدد الأيام: {0}    أدنى: {1:F4}    أعلى: {2:F4}    المتوسط: {3:F4}",
                    values.Count, values.Min(), values.Max(), values.Average());
            });
        }
        private DateTimePicker PickerShahd(int x, int y)
        {
            return AddShahd(new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd" }, x, y);
        }
    }
}
