using System;
using System.Collections.Generic;
using System.Text;

namespace Energy {
    internal interface IMonthTotal {
        public string xYear { get; }

        public string xMonth { get; }

        public string xDaysInMonth { get; }

        public string xConsumed { get; }

        public string xConsumedNet { get; }

        public string xProduced { get; }

        public string xProducedNet { get; }

        public string xConsumedPriceNet { get; }

        public string xProducedPrice { get; }

        public string xTariff { get; }

        public string xTax { get; }

        public string xTaxDiscount { get; }

        public string xResort { get; }

        public string xResortVar { get; }

        public string xTotalPriceExTVA { get; }

        public string xTotalPriceInTVA { get; }

        public bool xIsTotal { get; }
    }
}
