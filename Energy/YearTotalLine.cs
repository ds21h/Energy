using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Energy {
    internal class YearTotalLine : IMonthTotal{
        private CultureInfo mCulture = new CultureInfo("nl-NL");
        private int mYear;
        private List<MonthTotal> mMonths;
        public string xYear {
            get {
                return mYear.ToString();
            }
        }

        public string xMonth {
            get {
                return "Totaal";
            }
        }

        public string xDaysInMonth {
            get {
                int lDaysInMonth = 0;

                foreach (MonthTotal lMonthTotal in mMonths) {
                    lDaysInMonth += lMonthTotal.xDaysInMonth;
                }
                return lDaysInMonth.ToString();
            }
        }

        public string xConsumed {
            get {
                double lConsumed = 0;

                foreach (MonthTotal lMonthTotal in mMonths) {
                    lConsumed += lMonthTotal.xConsumed;
                }
                return lConsumed.ToString("###,##0.000", mCulture);
            }
        }

        public string xConsumedNet {
            get {
                double lConsumedNet = 0;

                foreach (MonthTotal lMonthTotal in mMonths) {
                    lConsumedNet += lMonthTotal.xConsumedNet;
                }
                return lConsumedNet.ToString("###,##0.000", mCulture);
            }
        }

        public string xProduced {
            get {
                double lProduced = 0;

                foreach (MonthTotal lMonthTotal in mMonths) {
                    lProduced += lMonthTotal.xProduced;
                }
                return lProduced.ToString("###,##0.000", mCulture);
            }
        }

        public string xProducedNet {
            get {
                double lProducedNet = 0;

                foreach (MonthTotal lMonthTotal in mMonths) {
                    lProducedNet += lMonthTotal.xProducedNet;
                }
                return lProducedNet.ToString("###,##0.000", mCulture);
            }
        }

        private double sConsumedPriceNet {
            get {
                double lConsumedResortPriceNet = 0;

                foreach (MonthTotal lMonthTotal in mMonths) {
                    lConsumedResortPriceNet += lMonthTotal.xConsumedPriceNet;
                }
                return lConsumedResortPriceNet;
            }
        }

        public string xConsumedPriceNet {
            get {
                return sConsumedPriceNet.ToString("###,##0.000", mCulture);
            }
        }

        private double sProducedPrice {
            get {
                double lProducedPrice = 0;

                foreach (MonthTotal lMonthTotal in mMonths) {
                    lProducedPrice += lMonthTotal.xProducedPrice;
                }
                return lProducedPrice;
            }
        }

        public string xProducedPrice {
            get {
                return sProducedPrice.ToString("###,##0.000", mCulture);
            }
        }

        private double sTariff {
            get {
                double lTariff = 0;
                double lResult;

                foreach (MonthTotal lMonthTotal in mMonths) {
                    if (Data.getInstance.xProviders.xSelectedProvider.xPeriod == Provider.TariffPeriod.Month) {
                        lResult = Data.getInstance.xProviders.xSelectedProvider.xTariff;
                    } else {
                        lResult = Data.getInstance.xProviders.xSelectedProvider.xTariff * lMonthTotal.xDaysInMonth;
                    }
                    lTariff += lResult;
                }
                return lTariff;
            }
        }

        public string xTariff {
            get {
                return sTariff.ToString("###,##0.000", mCulture);
            }
        }

        private double sTax {
            get {
                double lTax = 0;

                foreach (MonthTotal lMonthTotal in mMonths) {
                    lTax += lMonthTotal.xTax;
                }
                return lTax;
            }
        }

        public string xTax {
            get {
                return sTax.ToString("###,##0.000", mCulture);
            }
        }

        private double sTaxDiscount {
            get {
                double lTaxDiscount = 0;
                double lResult;

                foreach (MonthTotal lMonthTotal in mMonths) {

                    if (Data.getInstance.xSituations.xSelectedSituation.xBusiness) {
                        lResult = 0.00;
                    } else {
                        lResult = (lMonthTotal.xDaysInMonth) * Data.getInstance.xTaxes.xReturn;
                    }
                    lTaxDiscount += lResult;
                }
                return lTaxDiscount;
            }
        }

        public string xTaxDiscount {
            get {
                return sTaxDiscount.ToString("###,##0.000", mCulture);
            }
        }

        private double sResort {
            get {
                double lResort = 0;

                foreach (MonthTotal lMonthTotal in mMonths) {
                    lResort += (lMonthTotal.xDaysInMonth) * Data.getInstance.xResort.xSelectedResortTariff.xPriceDay;
                }
                return lResort;
            }
        }

        public string xResort {
            get {
                return sResort.ToString("###,##0.000", mCulture);
            }
        }

        private double sResortVar {
            get {
                double lResortVar = 0;

                foreach (MonthTotal lMonthTotal in mMonths) {
                    lResortVar += lMonthTotal.xConsumedResortPrice;
                }
                return lResortVar;
            }
        }

        public string xResortVar {
            get {
                return sResortVar.ToString("###,##0.000", mCulture);
            }
        }

        public string xTotalPriceExTVA {
            get {
                return (sConsumedPriceNet + sResortVar + sResort + sTariff + sTax + sTaxDiscount - sProducedPrice).ToString("###,##0.000", mCulture);
            }
        }

        public string xTotalPriceInTVA {
            get {
                return (((sConsumedPriceNet + sResortVar + sResort + sTariff + sTax + sTaxDiscount) * 1.21) - sProducedPrice).ToString("###,##0.000", mCulture);
            }
        }

        public bool xIsTotal {
            get {
                return true;
            }
        }

        internal YearTotalLine(int pYear) {
            mYear = pYear;
            mMonths = new List<MonthTotal>(16);
        }

        internal void xAddMonth(MonthTotal pMonthTotal) {
            mMonths.Add(pMonthTotal);
        }
    }
}
