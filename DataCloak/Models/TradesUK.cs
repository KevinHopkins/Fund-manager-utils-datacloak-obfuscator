

#nullable disable

namespace DataCloak.Models
{
    public class Trades
    {
        public string UniqueId { get; set; }
        public string HeaderUniqueId { get; set; }
        public string HeaderUpdatedDateTime { get; set; }
        public string HeaderLOBSystem { get; set; }
        public string HeaderCreationDateTime { get; set; }
        public string HeaderFundInstrumentUid { get; set; }
        public string HeaderBookVpUid { get; set; }
        public string HeaderCancelBookVpUid { get; set; }
        public string HeaderDefaultValuationPriceType { get; set; }
        public string HeaderDefaultValuationPriceUid { get; set; }
        public string HeaderProductUid { get; set; }
        public string HeaderActionDateTime { get; set; }

        public string AccountServicerAccountServicerBicXorId { get; set; }

        public string OrderOrderType { get; set; }
        public string OrderOriginTypeCode { get; set; }
        public string OrderOriginTypeValue { get; set; }
        public string OrderOrderReference { get; set; }
        public string OrderTransactionTypeCode { get; set; }
        public string OrderTransactionTypeValue { get; set; }
        public string OrderSaleOrRepurchase { get; set; }
        public string OrderExpectedSettlementDateTime { get; set; }

        public string ExecutionLegId { get; set; }
        public string ExecutionPrice { get; set; }
        public string ExecutionPriceTypeCode { get; set; }
        public string ExecutionPriceTypeValue { get; set; }
        public string ExecutionBookDateTime { get; set; }
        public string ExecutionDealReference { get; set; }
        public string ExecutionPriceDateTime { get; set; }
        public string ExecutionTradeDateTime { get; set; }
        public string ExecutionSettlementAmount { get; set; }
        public string ExecutionCashSettlementDate { get; set; }
        public string ExecutionInSpecie { get; set; }
        public string ExecutionCumDividendIndicator { get; set; }

        public string OrderStatusPriced { get; set; }
        public string OrderStatusStatus { get; set; }
        public string OrderStatusSettled { get; set; }
        public string OrderStatusExecuted { get; set; }
        public string OrderStatusFailed { get; set; }
        public string OrderStatusCancelled { get; set; }
        public string OrderStatusAccepted { get; set; }

        public string InvestmentAccountAccountId { get; set; }
        public string InvestmentAccountAccountServicerAccountServicerBicXorId { get; set; }

        public string FinancialInstrumentLegId { get; set; }
        public string FinancialInstrumentNetAmount { get; set; }
        public string FinancialInstrumentGrossAmount { get; set; }
        public string FinancialInstrumentUnitsNumber { get; set; }
        public string FinancialInstrumentUnitsOrCash { get; set; }
        public string FinancialInstrumentCurrencyCode { get; set; }
        public string FinancialInstrumentFundInstrumentId { get; set; }
        public string FinancialInstrumentEstimatedNetAmount { get; set; }
        public string FinancialInstrumentEstimatedGrossAmount { get; set; }
        public string FinancialInstrumentEstimatedUnitsNumber { get; set; }

        public string RelatedPartyDistributorRelatedPartyId { get; set; }

        public string OrderCancellationCreationDateTime { get; set; }
        public string OrderCancellationTradeCancelledDateTime { get; set; }
        public string OrderCancellationBookCancelledDateTime { get; set; }
        public string OrderCancellationPriceCancelledDateTime { get; set; }
        public string OrderCancellationCancelledPrice { get; set; }
        public string OrderCancellationCancelledPriceTypeCode { get; set; }
        public string OrderCancellationCancelledPriceTypeValue { get; set; }
        public string OrderCancellationCumDividendIndicator { get; set; }
        public string OrderCancellationCancelMonUnpriced { get; set; }
    }
}