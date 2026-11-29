using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Energy {
    internal class DisplayLine {
        private CultureInfo mCulture = new CultureInfo("nl-NL");
        DataLine mDataLine;
        private double mNetConsumed;
        private double mNetProduced;
        private double mResortPrice;
        private double mBattery;
        private double mConsumedPrice;
        private double mConsumedResortPrice;
        private double mConsumedPriceNet;
        private double mTax;
        private double mProducedPrice;

        public string xTimeStampUTCStr {
            get {
                return mDataLine.xTimeStampUTC.ToString(mCulture);
            }
        }

        public string xTimeStampLocalStr {
            get {
                return mDataLine.xTimeStampLocal.ToString(mCulture);
            }
        }

        internal DateTime xTimeStampLocal {
            get {
                return mDataLine.xTimeStampLocal;
            }
        }

        public string xMeterConsumedStr {
            get {
                return mDataLine.xMeterConsumed.ToString("###,##0.000", mCulture);
            }
        }

        public bool xConsumedEstimated {
            get {
                return mDataLine.xConsumedEstimated;
            }
        }

        public string xMeterProducedStr {
            get {
                return mDataLine.xMeterProduced.ToString("###,##0.000", mCulture);
            }
        }

        public bool xProducedEstimated {
            get {
                return mDataLine.xProducedEstimated;
            }
        }

        public string xPriceStr {
            get {
                return mDataLine.xPrice.ToString("###,##0.000", mCulture);
            }
        }

        public string xResortPriceStr {
            get {
                return mResortPrice.ToString("###,##0.000", mCulture);
            }
        }

        public bool xLowTariff {
            get {
                return mDataLine.xLowTariff;
            }
        }

        public string xConsumedStr {
            get {
                return mDataLine.xConsumed.ToString("###,##0.000", mCulture);
            }
        }

        internal double xConsumed {
            get {
                return mDataLine.xConsumed;
            }
        }

        public string xProducedStr {
            get {
                return mDataLine.xProduced.ToString("###,##0.000", mCulture);
            }
        }

        internal double xProduced {
            get {
                return mDataLine.xProduced;
            }
        }

        internal double xNetConsumed {
            get {
                return mNetConsumed;
            }
        }

        public string xNetConsumedStr {
            get {
                return mNetConsumed.ToString("###,##0.000", mCulture);
            }
        }

        internal double xNetProduced {
            get {
                return mNetProduced;
            }
        }

        public string xNetProducedStr {
            get {
                return mNetProduced.ToString("###,##0.000", mCulture);
            }
        }

        public string xConsumedPriceStr {
            get {
                return mConsumedPrice.ToString("##0.000", mCulture);
            }
        }

        public string xConsumedResortPriceStr {
            get {
                return mConsumedPrice.ToString("##0.000", mCulture);
            }
        }

        internal double xConsumedPrice {
            get {
                return mConsumedPrice;
            }
        }

        internal double xConsumedResortPrice {
            get {
                return mConsumedResortPrice;
            }
        }

        internal double xConsumedPriceNet {
            get {
                return mConsumedPriceNet;
            }
        }

        public string xProducedPriceStr {
            get {
                return mProducedPrice.ToString("##0.000", mCulture);
            }
        }

        internal double xProducedPrice {
            get {
                return mProducedPrice;
            }
        }

        internal double xTax {
            get {
                return mTax;
            }
        }

        internal double xBattery {
            get {
                return mBattery;
            }
        }

        public string xBatteryStr {
            get {
                return mBattery.ToString("##0.000", mCulture);
            }
        }

/*        internal DisplayLine(DataLine pDataLine, int pMaxBattery, double pLastBattery) {
            mDataLine = pDataLine;
            sGetResortPrice();
            sCalculateBattery(pMaxBattery, pLastBattery);
            sCalculatePrices();
        } */

        internal DisplayLine(DataLine pDataLine) {
            mDataLine = pDataLine;
            sGetResortPrice();
            sCalculateBattery();
            sCalculatePrices();
        }

        private void sCalculatePrices() {
            Provider lProvider;
            double lTax;

            lProvider = Data.getInstance.xProviders.xSelectedProvider;
            lTax = Data.getInstance.xTaxes.xTax;
            if (lProvider.xConsumedFixedPriceHigh == 0) {
                mConsumedPrice = mNetConsumed * (mDataLine.xPrice + mResortPrice + lProvider.xConsumedExtra + lTax);
                mConsumedPriceNet = mNetConsumed * (mDataLine.xPrice + lProvider.xConsumedExtra);
            } else {
                if (mDataLine.xLowTariff) {
                    mConsumedPrice = mNetConsumed * (lProvider.xConsumedFixedPriceLow + mResortPrice + lProvider.xConsumedExtra + lTax);
                    mConsumedPriceNet = mNetConsumed * (lProvider.xConsumedFixedPriceLow + lProvider.xConsumedExtra);
                } else {
                    mConsumedPrice = mNetConsumed * (lProvider.xConsumedFixedPriceHigh + mResortPrice + lProvider.xConsumedExtra + lTax);
                    mConsumedPriceNet = mNetConsumed * (lProvider.xConsumedFixedPriceHigh + lProvider.xConsumedExtra);
                }
            }
            mConsumedResortPrice = mNetConsumed * mResortPrice;
            mTax = mNetConsumed * lTax;
            if (lProvider.xProducedFixedPriceHigh == 0) {
                mProducedPrice = mNetProduced * (mDataLine.xPrice - lProvider.xProducedExtra);
            } else {
                if (mDataLine.xLowTariff) {
                    mProducedPrice = mNetProduced * (lProvider.xProducedFixedPriceLow - lProvider.xProducedExtra);
                } else {
                    mProducedPrice = mNetProduced * (lProvider.xProducedFixedPriceHigh - lProvider.xProducedExtra);
                }
            }
        }

/*        private void sCalculateBattery(int pMaxBattery, double pLastBattery) {
            double lBatteryOld;

            lBatteryOld = pLastBattery + mDataLine.xProduced;
            if (lBatteryOld > pMaxBattery) {
                mNetProduced = lBatteryOld - pMaxBattery;
                lBatteryOld = pMaxBattery;
            } else {
                mNetProduced = 0;
            }
            lBatteryOld -= mDataLine.xConsumed;
            if (lBatteryOld < 0) {
                mNetConsumed = -lBatteryOld;
                lBatteryOld = 0;
            } else {
                mNetConsumed = 0;
            }
            mBattery = lBatteryOld;
        } */

        private void sCalculateBattery() {
            Battery lBattery;

            lBattery = Data.getInstance.xSituations.xSelectedSituation.xBattery;
            mNetProduced = lBattery.xCharge(mDataLine.xProduced);
            mNetConsumed = lBattery.xDisCharge(mDataLine.xConsumed);
            mBattery = lBattery.xCurrentCharge;
        }

        private void sGetResortPrice() {
            mResortPrice = Data.getInstance.xResort.xResortTariff(mDataLine.xTimeStampLocal);
        }
    }
}
