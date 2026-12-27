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
    /// Interaction logic for pgeTotal.xaml
    /// </summary>
    public partial class pgeMonthTotal: Page {
        private ObservableCollection<IMonthTotal> mTotalLines;

        public pgeMonthTotal() {
            InitializeComponent();
            mTotalLines = new ObservableCollection<IMonthTotal>();
            lstTotals.ItemsSource = mTotalLines;
            xRefresh();
        }

        internal void xRefresh() {
            int lLastYear = 0;
            YearTotalLine? lYearTotal = null;

            mTotalLines.Clear();
            foreach (MonthTotal lMonthTotal in Data.getInstance.xDisplayData.xMonthTotals) {
                if (lMonthTotal.xYear != lLastYear) {
                    if (lYearTotal != null) {
                        mTotalLines.Add(lYearTotal);
                    }
                    lLastYear = lMonthTotal.xYear;
                    lYearTotal = new YearTotalLine(lLastYear);
                }
                lYearTotal!.xAddMonth(lMonthTotal);
                mTotalLines.Add(new MonthTotalLine(lMonthTotal));
            }
            if (lYearTotal != null) {
                mTotalLines.Add(lYearTotal);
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
                lStreamOut.WriteLine("Year;Month;Days;Consumed;ConsumedNet;Produced;ProducedNet;ConsumedPrice;ProducedPrice;ResortFixed;ResortVar;ProviderTariff;Tax;TaxRefund;TotalExcl;TotalIncl");
                foreach (MonthTotalLine bLine in mTotalLines) {
                    lBuilder = new StringBuilder();
                    lBuilder.AppendLine(string.Format("{0};{1};{2};{3};{4};{5};{6};{7};{8};{9};{10};{11};{12};{13};{14};{15}",
                        bLine.xYear,
                        bLine.xMonth,
                        bLine.xDaysInMonth,
                        bLine.xConsumed,
                        bLine.xConsumedNet,
                        bLine.xProduced,
                        bLine.xProducedNet,
                        bLine.xConsumedPriceNet,
                        bLine.xProducedPrice,
                        bLine.xResort,
                        bLine.xResortVar,
                        bLine.xTariff,
                        bLine.xTax,
                        bLine.xTaxDiscount,
                        bLine.xTotalPriceExTVA,
                        bLine.xTotalPriceInTVA));
                    lStreamOut.Write(lBuilder.ToString());
                }
                lStreamOut.Close();
            }

        }
    }
}
