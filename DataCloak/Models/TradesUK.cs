
namespace DataCloak.Models
{
#nullable disable
    public class Trades
    {
        public string UniqueId { get; set; }
        public string Header_UniqueId { get; set; }
        public string Header_UpdatedDateTime { get; set; }
        public string Header_LOBSystem { get; set; }
        public string Header_CreationDateTime { get; set; }
        public string Header_FundInstrumentUid { get; set; }
        public string Header_BookVpUid { get; set; }
        public string Header_CancelBookVpUid { get; set; }
        public string Header_DefaultValuationPriceType { get; set; }
        public string Header_DefaultValuationPriceUid { get; set; }
        public string Header_ProductUid { get; set; }
        public string Header_ActionDateTime { get; set; }

        public string AccountServicer_AccountServicerBicXorId { get; set; }

        public string Order_OrderType { get; set; }
        public string Order_OriginType_Code { get; set; }
        public string Order_OriginType_Value { get; set; }
        public string Order_OrderReference { get; set; }
        public string Order_TransactionType_Code { get; set; }
        public string Order_TransactionType_Value { get; set; }
        public string Order_SaleOrRepurchase { get; set; }
        public string Order_ExpectedSettlementDateTime { get; set; }

        public string Execution_LegId { get; set; }
        public string Execution_Price { get; set; }
        public string Execution_PriceType_Code { get; set; }
        public string Execution_PriceType_Value { get; set; }
        public string Execution_BookDateTime { get; set; }
        public string Execution_DealReference { get; set; }
        public string Execution_PriceDateTime { get; set; }
        public string Execution_TradeDateTime { get; set; }
        public string Execution_SettlementAmount { get; set; }
        public string Execution_CashSettlementDate { get; set; }
        public string Execution_InSpecie { get; set; }
        public string Execution_CumDividendIndicator { get; set; }

        public string OrderStatus_Priced { get; set; }
        public string OrderStatus_Status { get; set; }
        public string OrderStatus_Settled { get; set; }
        public string OrderStatus_Executed { get; set; }
        public string OrderStatus_Failed { get; set; }
        public string OrderStatus_Cancelled { get; set; }
        public string OrderStatus_Accepted { get; set; }

        public string InvestmentAccount_AccountId { get; set; }
        public string InvestmentAccount_AccountServicer_AccountServicerBicXorId { get; set; }

        public string FinancialInstrument_LegId { get; set; }
        public string FinancialInstrument_NetAmount { get; set; }
        public string FinancialInstrument_GrossAmount { get; set; }
        public string FinancialInstrument_UnitsNumber { get; set; }
        public string FinancialInstrument_UnitsOrCash { get; set; }
        public string FinancialInstrument_CurrencyCode { get; set; }
        public string FinancialInstrument_FundInstrumentId { get; set; }
        public string FinancialInstrument_EstimatedNetAmount { get; set; }
        public string FinancialInstrument_EstimatedGrossAmount { get; set; }
        public string FinancialInstrument_EstimatedUnitsNumber { get; set; }

        public string RelatedParty_Distributor_RelatedPartyId { get; set; }

        public string OrderCancellation_CreationDateTime { get; set; }
        public string OrderCancellation_TradeCancelledDateTime { get; set; }
        public string OrderCancellation_BookCancelledDateTime { get; set; }
        public string OrderCancellation_PriceCancelledDateTime { get; set; }
        public string OrderCancellation_CancelledPrice { get; set; }
        public string OrderCancellation_CancelledPriceType_Code { get; set; }
        public string OrderCancellation_CancelledPriceType_Value { get; set; }
        public string OrderCancellation_CumDividendIndicator { get; set; }
        public string OrderCancellation_CancelMonUnpriced { get; set; }
    }
}