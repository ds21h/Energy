using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace Energy {
    /// <summary>
    /// Interaction logic for pgeDayTotal.xaml
    /// </summary>
    public partial class pgeDayTotal: Page {
        private ObservableCollection<IDayTotal> mTotalLines;

        public pgeDayTotal() {
            InitializeComponent();
            mTotalLines = new ObservableCollection<IDayTotal>();
            lstTotals.ItemsSource = mTotalLines;
            xRefresh();
        }

        internal void xRefresh() {
            int lLastYear = 0;
            int lLastMonth = 0;
            MonthDayTotalLine? lMonthTotal = null;

            mTotalLines.Clear();
            foreach (DayTotal lDayTotal in Data.getInstance.xDisplayData.xDayTotals) {
                if (lDayTotal.xMonth != lLastMonth || lDayTotal.xYear != lLastYear) {
                    if (lMonthTotal != null) {
                        mTotalLines.Add(lMonthTotal);
                    }
                    lLastYear = lDayTotal.xYear;
                    lLastMonth = lDayTotal.xMonth;
                    lMonthTotal = new MonthDayTotalLine(lLastYear, lDayTotal.xMonth);
                }
                lMonthTotal!.xAddDay(lDayTotal);
                mTotalLines.Add(new DayTotalLine(lDayTotal));
            }
            if (lMonthTotal != null) {
                mTotalLines.Add(lMonthTotal);
            }
        }

        private void BtnExport_Click(object sender, RoutedEventArgs e) {
            SaveFileDialog lDialog;
            string? lFileName = null;

            lDialog = new SaveFileDialog();
            lDialog.DefaultExt = ".csv";
            lDialog.Filter = "csv files (*.csv)|*.csv|All files (*.*)|*.*";
            lDialog.AddExtension = true;
            if (lDialog.ShowDialog() == true) {
                lFileName = lDialog.FileName;
                StringBuilder lBuilder;
                StreamWriter lStreamOut;

                lStreamOut = new StreamWriter(lFileName, false);
                lStreamOut.WriteLine("Year;Month;Day;Consumed;ConsumedNet;Produced;ProducedNet;ConsumedPrice;ProducedPrice;ResortVar;Tax;TotalExcl;TotalIncl;PriceKWhExcl;PriceKWhIncl;PriceKWhProd");
                foreach (DayTotalLine bLine in mTotalLines) {
                    lBuilder = new StringBuilder();
                    lBuilder.AppendLine(string.Format("{0};{1};{2};{3};{4};{5};{6};{7};{8};{9};{10};{11};{12};{13};{14};{15}",
                        bLine.xYear,
                        bLine.xMonth,
                        bLine.xDay,
                        bLine.xConsumed,
                        bLine.xConsumedNet,
                        bLine.xProduced,
                        bLine.xProducedNet,
                        bLine.xConsumedPrice,
                        bLine.xProducedPrice,
                        bLine.xResortVar,
                        bLine.xTax,
                        bLine.xTotalPriceExVAT,
                        bLine.xTotalPriceInVAT,
                        bLine.xPriceKWhConsNet,
                        bLine.xPriceKWhCons,
                        bLine.xPriceKWhProd));
                    lStreamOut.Write(lBuilder.ToString());
                }
                lStreamOut.Close();
            }

        }
    }
}
