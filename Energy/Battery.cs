using System;
using System.Collections.Generic;
using System.Text;

namespace Energy {
    internal class Battery {
        private double mCapacity;
        private double mCurrentCharge;
        private int mEfficiencyCharge;
        private int mEfficiencyDischarge;

        internal double xCapacity {
            get {
                return mCapacity;
            }
        }

        internal int xEfficiencyCharge {
            get {
                return mEfficiencyCharge;
            }
        }

        internal int xEfficiencyDischarge {
            get {
                return mEfficiencyDischarge;
            }
        }   

        internal double xCurrentCharge {
            get {
                return mCurrentCharge;
            }
        }

        internal Battery(double pCapacity, int pEfficiencyCharge, int pEfficiencyDischarge) {
            mCapacity = pCapacity;
            mCurrentCharge = 0;
            mEfficiencyCharge = pEfficiencyCharge;
            mEfficiencyDischarge = pEfficiencyDischarge;
        }

        internal double xCharge(double pKWh) {
            double lChargeRoom;
            double lRemaining;

            lChargeRoom = (mCapacity - mCurrentCharge) * 100 / mEfficiencyCharge;
            lRemaining = pKWh - lChargeRoom;
            if (lRemaining >= 0) {
                mCurrentCharge = mCapacity;
            } else {
                mCurrentCharge += pKWh * mEfficiencyCharge / 100;
                lRemaining = 0;
            }
            return lRemaining;
        }

        internal double xDisCharge(double pKWh) {
            double lDisChargeRoom;
            double lRemaining;

            lDisChargeRoom = mCurrentCharge * mEfficiencyDischarge / 100;
            lRemaining = pKWh - lDisChargeRoom;
            if (lRemaining >= 0) {
                mCurrentCharge = 0;
            } else {
                mCurrentCharge -= pKWh * 100 / mEfficiencyDischarge;
                lRemaining = 0;
            }
            return lRemaining;
        }
    }
}
