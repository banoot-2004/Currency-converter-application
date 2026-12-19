using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Web.Script.Serialization;

namespace CurrencyConverterApplication
{
    public class DailyFile
    {
        public string date { get; set; }
        public string @base { get; set; }
        public Dictionary<string, decimal> rates { get; set; }
    }

    public class RateArchive
    {
        public SortedList<DateTime, Dictionary<string, decimal>> Days =
            new SortedList<DateTime, Dictionary<string, decimal>>();

        public string LoadFile(string path)
        {
            try
            {
                string json = File.ReadAllText(path);
                JavaScriptSerializer reader = new JavaScriptSerializer();
                DailyFile dailyFile = reader.Deserialize<DailyFile>(json);
                if (dailyFile == null)
                    return "تاريخ غير صالح";

                DateTime date;
                if (!DateTime.TryParseExact(dailyFile.date, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
                    return "تاريخ غير صالح";

                if (dailyFile.@base != "USD" || dailyFile.rates == null)
                    return "يجب أن يكون الدولار العملة المرجعية بسعر 1";

                if (!dailyFile.rates.ContainsKey("USD") || dailyFile.rates["USD"] != 1)
                    return "يجب أن يكون الدولار العملة المرجعية بسعر 1";

                foreach (KeyValuePair<string, decimal> rate in dailyFile.rates)
                {
                    if (rate.Value <= 0 || rate.Key.Length != 3)
                        return "تحقق من رموز العملات والأسعار الموجبة";
                    foreach (char letter in rate.Key)
                        if (letter < 'A' || letter > 'Z')
                            return "رمز العملة غير صالح";
                }

                Days[date] = dailyFile.rates;
                return "";
            }
            catch (Exception)
            {
                return "تعذرت قراءة الملف، تحقق من صيغة البيانات وصلاحية الوصول";
            }
        }

        public string LoadFiles(string[] files)
        {
            string errors = "";
            foreach (string file in files)
            {
                string message = LoadFile(file);
                if (message != "")
                    errors += Path.GetFileName(file) + " — " + message + Environment.NewLine;
            }
            return errors;
        }

        public string CurrencyName(string code)
        {
            switch (code)
            {
                case "USD": return "الدولار الأمريكي";
                case "ILS": return "الشيكل";
                case "JOD": return "الدينار الأردني";
                case "EGP": return "الجنيه المصري";
                case "SAR": return "الريال السعودي";
                case "AED": return "الدرهم الإماراتي";
                case "KWD": return "الدينار الكويتي";
                case "QAR": return "الريال القطري";
                case "BHD": return "الدينار البحريني";
                case "OMR": return "الريال العماني";
                case "TRY": return "الليرة التركية";
                default: return code;
            }
        }
    }
}
