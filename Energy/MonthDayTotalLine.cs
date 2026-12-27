using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using static SkiaSharp.HarfBuzz.SKShaper;

namespace Energy {
    internal class MonthDayTotalLine: IDayTotal {
        private CultureInfo mCulture = new CultureInfo("nl-NL");
        private int mYear;
        private int mMonth;
        private List<DayTotal> mDays;
        public string xYear {
            get {
                return mYear.ToString();
            }
        }

        public string xMonth {
            get {
                return mMonth.ToString();
            }
        }

        public string xDay {
            get {
                return "Totaal";
            }
        }

        public string xConsumed {
            get {
                double lConsumed = 0;

                foreach (DayTotal lDayTotal in mDays) {
                    lConsumed += lDayTotal.xConsumed;
                }
                return lConsumed.ToString("###,##0.000", mCulture);
            }
        }

        private double sConsumedNet {
            get {
                double lConsumedNet = 0;

                foreach (DayTotal lDayTotal in mDays) {
                    lConsumedNet += lDayTotal.xConsumedNet;
                }
                return lConsumedNet;
            }
        }

        public string xConsumedNet {
            get {
                return sConsumedNet.ToString("###,##0.000", mCulture);
            }
        }

        public string xProduced {
            get {
                double lProduced = 0;

                foreach (DayTotal lDayTotal in mDays) {
                    lProduced += lDayTotal.xProduced;
                }
                return lProduced.ToString("###,##0.000", mCulture);
            }
        }

        private double sProducedNet {
            get {
                double lProducedNet = 0;

                foreach (DayTotal lDayTotal in mDays) {
                    lProducedNet += lDayTotal.xProducedNet;
                }
                return lProducedNet;
            }
        }

        public string xProducedNet {
            get {
                return sProducedNet.ToString("###,##0.000", mCulture);
            }
        }

        private double sConsumedPriceNet {
            get {
                double lConsumedPriceNet = 0;

                foreach (DayTotal lDayTotal in mDays) {
                    lConsumedPriceNet += lDayTotal.xConsumedPriceNet;
                }
                return lConsumedPriceNet;
            }
        }

        public string xConsumedPrice {
            get {
                return sConsumedPriceNet.ToString("###,##0.000", mCulture);
            }
        }

        public string xProducedPrice {
            get {
                double lProducedPrice = 0;

                foreach (DayTotal lDayTotal in mDays) {
                    lProducedPrice += lDayTotal.xProducedPrice;
                }
                return lProducedPrice.ToString("###,##0.000", mCulture);
            }
        }

        public string xResortVar {
            get {
                double lResortVar = 0;

                foreach (DayTotal lDayTotal in mDays) {
                    lResortVar += lDayTotal.xConsumedResortPrice;
                }
                return lResortVar.ToString("###,##0.000", mCulture);
            }
        }

        public string xTax {
            get {
                double lTax = 0;

                foreach (DayTotal lDayTotal in mDays) {
                    lTax += lDayTotal.xTax;
                }
                return lTax.ToString("###,##0.000", mCulture);
            }
        }

        private double sConsumedPrice {
            get {
                double lConsumedPrice = 0;

                foreach (DayTotal lDayTotal in mDays) {
                    lConsumedPrice += lDayTotal.xConsumedPrice;
                }
                return lConsumedPrice;
            }
        }

        private double sProducedPrice {
            get {
                double lProducedPrice = 0;

                foreach (DayTotal lDayTotal in mDays) {
                    lProducedPrice += lDayTotal.xProducedPrice;
                }
                return lProducedPrice;
            }
        }

        public string xTotalPriceExVAT {
            get {
                return (sConsumedPrice - sProducedPrice).ToString("###,##0.000", mCulture);
            }
        }

        private double sTotalPriceInVAT {
            get {
                return (sConsumedPrice * 1.21 - sProducedPrice);
            }
        }

        public string xTotalPriceInVAT {
            get {
                return sTotalPriceInVAT.ToString("###,##0.000", mCulture);
            }
        }

        public string xPriceKWhCons {
            get {
                double lConsumedNet;
                string lResult;

                lConsumedNet = sConsumedNet;
                if (lConsumedNet == 0) {
                    lResult = "0,000";
                } else {
                    lResult = ((sConsumedPrice * 1.21) / lConsumedNet).ToString("###,##0.000", mCulture);
                }
                return lResult;
            }
        }

        public string xPriceKWhConsNet {
            get {
                double lConsumedNet;
                string lResult;

                lConsumedNet = sConsumedNet;
                if (lConsumedNet == 0) {
                    lResult = "0,000";
                } else {
                    lResult = (sConsumedPriceNet / lConsumedNet).ToString("###,##0.000", mCulture);
                }
                return lResult;
            }
        }

        public string xPriceKWhProd {
            get {
                double lProducedNet;
                string lResult;

                lProducedNet = sProducedNet;
                if (lProducedNet == 0) {
                    lResult = "0,000";
                } else {
                    lResult = (sProducedPrice / lProducedNet).ToString("###,##0.000", mCulture);
                }
                return lResult;
            }
        }

        public bool xIsTotal {
            get {
                return true;
            }
        }

        internal MonthDayTotalLine(int pYear, int pMonth) {
            mYear = pYear;
            mMonth = pMonth;
            mDays = new List<DayTotal>(36);
        }

        internal void xAddDay(DayTotal pDayTotal) {
            mDays.Add(pDayTotal);
        }
    }
}
