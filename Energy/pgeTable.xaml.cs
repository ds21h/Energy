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
    /// Interaction logic for pgeTable.xaml
    /// </summary>
    public partial class pgeTable: Page {
        private ObservableCollection<DisplayLine> mDataLines;
        public pgeTable() {
            InitializeComponent();
            mDataLines = new ObservableCollection<DisplayLine>(Data.getInstance.xDisplayData.xDisplayLines);
            lstIntervals.ItemsSource = mDataLines;
        }

        internal void xRefresh() {
            mDataLines.Clear();
            foreach (DisplayLine lLine in Data.getInstance.xDisplayData.xDisplayLines) {
                mDataLines.Add(lLine);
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
                lStreamOut.WriteLine("TimeStampUTC;TimeStampLocal;MeterConsumed;ConsumedEstimated;MeterProduced;ProducedEstimated;Price;ProviderPrice;LowTariff;Consumed;Produced;ConsumedNet;PriceConsumed;ProvidedNet;PriceProvided;Battery");
                foreach (DisplayLine bLine in mDataLines) {
                    lBuilder = new StringBuilder();
                    lBuilder.AppendLine(string.Format("{0};{1};{2};{3};{4};{5};{6};{7};{8};{9};{10};{11};{12};{13};{14};{15}",
                        bLine.xTimeStampUTCStr,
                        bLine.xTimeStampLocalStr,
                        bLine.xMeterConsumedStr,
                        bLine.xConsumedEstimated,
                        bLine.xMeterProducedStr,
                        bLine.xProducedEstimated,
                        bLine.xPriceStr,
                        bLine.xResortPriceStr,
                        bLine.xLowTariff,
                        bLine.xConsumedStr,
                        bLine.xProducedStr,
                        bLine.xNetConsumedStr,
                        bLine.xConsumedPriceStr,
                        bLine.xNetProducedStr,
                        bLine.xProducedPriceStr,
                        bLine.xBatteryStr));
                    lStreamOut.Write(lBuilder.ToString());
                }
                lStreamOut.Close();
            }
        }
    }
}
