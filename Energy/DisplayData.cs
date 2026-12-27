using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Shapes;

namespace Energy {
    internal class DisplayData {
        private List<DisplayLine> mDisplayLines = new List<DisplayLine>();
        private List<MonthTotal> mMonthTotals = new List<MonthTotal>();
        private List<DayTotal> mDayTotals = new List<DayTotal>();

        internal List<DisplayLine> xDisplayLines {
            get {
                return mDisplayLines;
            }
        }

        internal List<MonthTotal> xMonthTotals {
            get {
                return mMonthTotals;
            }
        }

        internal List<DayTotal> xDayTotals {
            get {
                return mDayTotals;
            }
        }

        internal DisplayData() {
            sProcessLines();
        }

        private void sProcessLines() {
            List<DataLine> lDataLines;
            int lYear;
            int lMonth;
            int lDay;
            MonthTotal lMonthTotal = new MonthTotal(0, 0);
            DayTotal lDayTotal = new DayTotal(0, 0, 0);
            DisplayLine lDisplayLine;

            lDataLines = Data.getInstance.xExtData.xLines;
            mMonthTotals.Clear();
            mDayTotals.Clear();
            if (lDataLines.Count > 0) {
                lYear = lDataLines[0].xTimeStampLocal.Year;
                lMonth = lDataLines[0].xTimeStampLocal.Month;
                mDisplayLines = new List<DisplayLine>(lDataLines.Count);
                foreach (DataLine lDataLine in lDataLines) {
                    lYear = lDataLine.xTimeStampLocal.Year;
                    lMonth = lDataLine.xTimeStampLocal.Month;
                    lDay = lDataLine.xTimeStampLocal.Day;
                    if (!lMonthTotal.xIsCurrent(lYear, lMonth)) {
                        lMonthTotal = new MonthTotal(lYear, lMonth);
                        mMonthTotals.Add(lMonthTotal);
                    }
                    if (!lDayTotal.xIsCurrent(lYear, lMonth, lDay)) {
                        lDayTotal = new DayTotal(lYear, lMonth, lDay);
                        mDayTotals.Add(lDayTotal);
                    }
                    lDisplayLine = new DisplayLine(lDataLine);
                    mDisplayLines.Add(lDisplayLine);
                    lMonthTotal.xAddLine(lDisplayLine);
                    lDayTotal.xAddLine(lDisplayLine);
                }
            }
        }
    }
}
