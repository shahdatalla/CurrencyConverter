using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;

namespace CurrencyConverter
{
    public class RateSheet
    {
        public DateTime Date { get; private set; }
        public IReadOnlyDictionary<string, decimal> Rates { get; private set; }
        public RateSheet(DateTime date, Dictionary<string, decimal> rates) { Date = date; Rates = rates; }
    }

    class RateFile
    {
        public string date { get; set; }
        public string @base { get; set; }
        public Dictionary<string, decimal> rates { get; set; }
    }

    public interface IRateRepository
    {
        IList<RateSheet> All { get; }
        RateSheet Latest { get; }
        void ImportShahd(string path);
    }

    public class JsonRateRepository : IRateRepository
    {
        private readonly SortedList<DateTime, RateSheet> archive = new SortedList<DateTime, RateSheet>();
        public IList<RateSheet> All { get { return archive.Values; } }
        public RateSheet Latest { get { return archive.Count == 0 ? null : archive.Values[archive.Count - 1]; } }

        public void ImportShahd(string path)
        {
            var f = new JavaScriptSerializer().Deserialize<RateFile>(File.ReadAllText(path));
            DateTime d;
            if (f == null || !DateTime.TryParseExact(f.date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                throw new InvalidDataException("التاريخ غير صحيح");
            decimal usd;
            if (f.@base != "USD" || f.rates == null || !f.rates.TryGetValue("USD", out usd) || usd != 1m)
                throw new InvalidDataException("يجب أن يكون الدولار هو العملة المرجعية وسعره 1");
            if (f.rates.Values.Any(r => r <= 0)) throw new InvalidDataException("يجب أن تكون الأسعار موجبة");
            archive[d] = new RateSheet(d, f.rates);
        }
    }

    public static class Converter
    {
        public static decimal ConvertShahd(decimal amount, decimal from, decimal to)
        {
            if (amount < 0) throw new ArgumentException("المبلغ سالب");
            return amount * to / from;
        }
    }
}
