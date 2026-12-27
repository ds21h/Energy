using System;
using System.Collections.Generic;
using System.Text;

namespace Energy {
    internal interface IDayTotal {

        public string xYear {
            get;
        }

        public string xMonth {
            get;
        }

        public string xDay {
            get;
        }

        public string xConsumed {
            get;
        }

        public string xConsumedNet {
            get;
        }

        public string xProduced {
            get;
        }

        public string xProducedNet {
            get;
        }

        public string xConsumedPrice {
            get;
        }

        public string xProducedPrice {
            get;
        }

        public string xResortVar {
            get;
        }

        public string xTax {
            get;
        }

        public string xTotalPriceExVAT {
            get;
        }

        public string xTotalPriceInVAT {
            get;
        }

        public string xPriceKWhCons {
            get;
        }

        public string xPriceKWhConsNet {
            get;
        }

        public string xPriceKWhProd {
            get;
        }

        public bool xIsTotal {
            get;
        }
    }
}
