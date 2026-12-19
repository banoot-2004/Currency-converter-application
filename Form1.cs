using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverterApplication
{
    public partial class Form1 : Form
    {
        RateArchive rateArchive = new RateArchive();
        List<CurrencyPair> favoritePairs = new List<CurrencyPair>();
        Dictionary<string, Currency> latestRates = new Dictionary<string, Currency>();
        bool loadingRates;

        public Form1()
        {
            InitializeComponent();
            OpenPage(HomePage, HomeBtn);
            string folder = Path.Combine(Application.StartupPath, "Data");
            if (Directory.Exists(folder))
                ImportFiles(Directory.GetFiles(folder, "*.json"));
            else
                RefreshData();
        }

        private void OpenPage(Panel page, Button button)
        {
            foreach (Panel currentPage in ContentPanel.Controls)
            {
                currentPage.Visible = currentPage == page;
            }
            foreach (Button menuButton in MenuPanel.Controls)
            {
                menuButton.BackColor = MenuPanel.BackColor;
            }
            button.BackColor = System.Drawing.Color.FromArgb(37, 106, 156);
            page.BringToFront();
        }

        private void MenuBtn_Click(object sender, EventArgs e)
        {
            if (MenuPanel.Width == 242)
                MenuPanel.Width = 86;
            else
                MenuPanel.Width = 242;

            foreach (Button item in MenuPanel.Controls)
            {
                if (MenuPanel.Width == 86)
                    item.Text = item.AccessibleDescription;
                else
                    item.Text = item.AccessibleName;
            }
        }

        private void HomeBtn_Click(object sender, EventArgs e)
        {
            OpenPage(HomePage, HomeBtn);
        }

        private void RatesBtn_Click(object sender, EventArgs e)
        {
            OpenPage(RatesPage, RatesBtn);
        }

        private void ConvertPageBtn_Click(object sender, EventArgs e)
        {
            OpenPage(ConvertPage, ConvertPageBtn);
        }

        private void FavoritesBtn_Click(object sender, EventArgs e)
        {
            OpenPage(FavoritesPage, FavoritesBtn);
        }

        private void HistoryBtn_Click(object sender, EventArgs e)
        {
            OpenPage(HistoryPage, HistoryBtn);
            DrawChart();
        }

        private void LogoutBtn_Click(object sender, EventArgs e)
        {
            favoritePairs.Clear();
            Close();
        }

        private void ImportBtn_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "JSON (*.json)|*.json";
                dialog.Multiselect = true;
                if (dialog.ShowDialog() == DialogResult.OK)
                    ImportFiles(dialog.FileNames);
            }
        }

        private void ImportFiles(string[] files)
        {
            string errors = rateArchive.LoadFiles(files);
            RefreshData();
            if (errors != "")
                MessageBox.Show(errors, "ملفات لم تُحمّل");
        }

        private void RefreshData()
        {
            loadingRates = true;
            DatesBox.Items.Clear();
            FromBox.Items.Clear();
            ToBox.Items.Clear();
            HistoryBox.Items.Clear();
            latestRates.Clear();

            foreach (DateTime date in rateArchive.Days.Keys)
            {
                DatesBox.Items.Add(date.ToString("dd-MM-yyyy"));
                foreach (string code in rateArchive.Days[date].Keys)
                    if (code != "USD" && !HistoryBox.Items.Contains(code))
                        HistoryBox.Items.Add(code);
            }

            int lastDateIndex = rateArchive.Days.Count - 1;
            bool hasRates = lastDateIndex >= 0;
            AddBtn.Enabled = hasRates;
            SwapBtn.Enabled = hasRates;
            ConvertBtn.Enabled = hasRates;
            if (!hasRates)
            {
                HomeStatus.Text = "لا توجد أسعار. افتح صفحة الأسعار لاستيراد الملفات.";
                RatesStatus.Text = "لا توجد بيانات متاحة";
                LatestLabel.Text = "استورد ملف الأسعار أولاً";
                loadingRates = false;
                return;
            }

            DateTime latestDate = rateArchive.Days.Keys[lastDateIndex];
            foreach (KeyValuePair<string, decimal> rate in rateArchive.Days[latestDate])
            {
                string code = rate.Key;
                string name = rateArchive.CurrencyName(code);
                Currency currency = new Currency(code, name, rate.Value);
                latestRates.Add(code, currency);
                FromBox.Items.Add(code);
                ToBox.Items.Add(code);
            }

            HomeStatus.Text = "";
            LatestLabel.Text = $"أحدث تاريخ للأسعار: {latestDate:yyyy-MM-dd}";
            StartDate.Value = rateArchive.Days.Keys[0];
            EndDate.Value = latestDate;
            if (HistoryBox.Items.Contains("ILS"))
                HistoryBox.SelectedItem = "ILS";
            else if (HistoryBox.Items.Count > 0)
                HistoryBox.SelectedIndex = 0;
            FromBox.SelectedItem = "USD";
            if (latestRates.ContainsKey("ILS"))
                ToBox.SelectedItem = "ILS";
            else
                ToBox.SelectedItem = "USD";
            DatesBox.SelectedIndex = lastDateIndex;
            loadingRates = false;
            ShowResult();
        }

        private void DatesBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (DatesBox.SelectedIndex < 0) return;
            DateTime date = rateArchive.Days.Keys[DatesBox.SelectedIndex];
            List<Currency> rows = new List<Currency>();
            foreach (KeyValuePair<string, decimal> rate in rateArchive.Days[date])
            {
                string name = rateArchive.CurrencyName(rate.Key);
                rows.Add(new Currency(rate.Key, name, rate.Value));
            }

            RatesGrid.DataSource = rows;
            RatesGrid.Columns[0].FillWeight = 25;
            RatesGrid.Columns[1].FillWeight = 46;
            RatesGrid.Columns[2].FillWeight = 29;
            RatesGrid.Columns[2].HeaderText = "لكل دولار";
            RatesGrid.Columns[2].DefaultCellStyle.Format = "F4";
            RatesStatus.Text = $"عدد العملات: {rows.Count}";
        }

        private void ShowResult()
        {
            SaveStatus.Text = "";
            if (loadingRates || FromBox.SelectedIndex < 0 || ToBox.SelectedIndex < 0) return;
            Currency fromCurrency = latestRates[FromBox.Text];
            Currency toCurrency = latestRates[ToBox.Text];
            try
            {
                decimal unitRate = fromCurrency.ConvertTo(1, toCurrency);
                decimal result = fromCurrency.ConvertTo(AmountNum.Value, toCurrency);
                UnitLabel.Text = $"1 {FromBox.Text} = {unitRate:F6} {ToBox.Text}";
                ResultLabel.Text = $"{result:N4} {ToBox.Text}";
            }
            catch (OverflowException)
            {
                UnitLabel.Text = "";
                ResultLabel.Text = "القيمة خارج النطاق";
            }
        }

        private void ConvertBtn_Click(object sender, EventArgs e)
        {
            ShowResult();
        }

        private void SwapBtn_Click(object sender, EventArgs e)
        {
            int fromIndex = FromBox.SelectedIndex;
            loadingRates = true;
            FromBox.SelectedIndex = ToBox.SelectedIndex;
            ToBox.SelectedIndex = fromIndex;
            loadingRates = false;
            ShowResult();
        }

        private void UpdateFavoritesGrid()
        {
            FavoritesGrid.DataSource = null;
            FavoritesGrid.DataSource = favoritePairs;
            FavoritesGrid.Columns[0].HeaderText = "من عملة";
            FavoritesGrid.Columns[1].HeaderText = "إلى عملة";
            FavoriteStatus.Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج";
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            if (latestRates.Count == 0) return;
            foreach (CurrencyPair pair in favoritePairs)
            {
                if (pair.من == FromBox.Text && pair.إلى == ToBox.Text)
                {
                    SaveStatus.Text = "هذا الزوج موجود في المفضلة";
                    return;
                }
            }
            favoritePairs.Add(new CurrencyPair(latestRates[FromBox.Text], latestRates[ToBox.Text]));
            UpdateFavoritesGrid();
            SaveStatus.Text = "تم حفظ الزوج في المفضلة";
        }

        private void UseBtn_Click(object sender, EventArgs e)
        {
            if (FavoritesGrid.SelectedRows.Count == 0) return;
            CurrencyPair pair = FavoritesGrid.SelectedRows[0].DataBoundItem as CurrencyPair;
            if (!latestRates.ContainsKey(pair.من) || !latestRates.ContainsKey(pair.إلى))
            {
                MessageBox.Show("الزوج غير متاح في أحدث الأسعار");
                return;
            }
            FromBox.SelectedItem = pair.من;
            ToBox.SelectedItem = pair.إلى;
            OpenPage(ConvertPage, ConvertPageBtn);
            ShowResult();
        }

        private void FavoritesGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                UseBtn_Click(sender, e);
        }

        private void DeleteBtn_Click(object sender, EventArgs e)
        {
            if (FavoritesGrid.SelectedRows.Count == 0) return;
            CurrencyPair pair = FavoritesGrid.SelectedRows[0].DataBoundItem as CurrencyPair;
            favoritePairs.Remove(pair);
            UpdateFavoritesGrid();
            SaveStatus.Text = "";
        }

        private void DrawBtn_Click(object sender, EventArgs e)
        {
            DrawChart();
        }

        private void DrawChart()
        {
            PriceChart.Series.Clear();
            StatsLabel.Text = "";
            DateTime startDay = StartDate.Value.Date;
            DateTime endDay = EndDate.Value.Date;
            if (startDay > endDay)
            {
                StatsLabel.Text = "تاريخ البداية يجب ألّا يتجاوز تاريخ النهاية";
                return;
            }

            string code = HistoryBox.Text;
            Series line = new Series(code + " / USD");
            line.ChartType = SeriesChartType.Line;
            line.XValueType = ChartValueType.DateTime;
            line.MarkerStyle = MarkerStyle.Circle;
            line.MarkerSize = 10;
            line.BorderWidth = 3;
            line.Color = System.Drawing.Color.FromArgb(37, 106, 156);
            PriceChart.Series.Add(line);
            int dayCount = 0;
            decimal lowestRate = 0;
            decimal highestRate = 0;
            decimal averageRate = 0;
            foreach (DateTime date in rateArchive.Days.Keys)
            {
                if (date < startDay || date > endDay) continue;
                if (!rateArchive.Days[date].ContainsKey(code)) continue;
                decimal rate = rateArchive.Days[date][code];
                line.Points.AddXY(date, rate);
                if (dayCount == 0 || rate < lowestRate) lowestRate = rate;
                if (dayCount == 0 || rate > highestRate) highestRate = rate;
                dayCount++;
                decimal difference = rate - averageRate;
                averageRate = averageRate + difference / dayCount;
            }

            if (dayCount == 0)
            {
                StatsLabel.Text = "لا توجد أسعار لهذه الفترة";
                return;
            }
            Axis axis = PriceChart.ChartAreas[0].AxisX;
            double firstDay = line.Points[0].XValue;
            double lastDay = line.Points[dayCount - 1].XValue;
            double margin = 0.5;
            if (dayCount > 1)
                margin = (lastDay - firstDay) / 8;
            axis.Minimum = firstDay - margin;
            axis.Maximum = lastDay + margin;
            axis.CustomLabels.Clear();
            string format = "dd-MM";
            if (startDay.Year != endDay.Year)
                format = "dd-MM-yy";

            int daysPerLabel = (int)Math.Ceiling((lastDay - firstDay) / 5);
            if (daysPerLabel < 1)
                daysPerLabel = 1;
            for (double day = firstDay; day <= lastDay; day += daysPerLabel)
            {
                string label = DateTime.FromOADate(day).ToString(format);
                double labelWidth = daysPerLabel * 0.45;
                axis.CustomLabels.Add(day - labelWidth, day + labelWidth, label);
            }
            StatsLabel.Text = $"عدد الأيام: {dayCount}     •     أدنى: {lowestRate:F4}     •     أعلى: {highestRate:F4}     •     المتوسط: {averageRate:F4}";
        }
    }
}
