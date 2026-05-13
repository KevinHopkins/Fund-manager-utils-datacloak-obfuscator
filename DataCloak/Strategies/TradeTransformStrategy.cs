using DataCloak.Abstractions;
using DataCloak.Models;

namespace DataCloak.Strategies;

public class TradeTransformStrategy : ITransformStrategy<Trades>
{
    private readonly IUidMapper _uidMapper;
    private readonly IDeterministicHasher _hasher;

    public TradeTransformStrategy(IUidMapper uidMapper, IDeterministicHasher hasher)
    {
        _uidMapper = uidMapper;
        _hasher = hasher;
    }

    public Trades Transform(Trades source)
    {
        ArgumentNullException.ThrowIfNull(source);
        
        var clone = Clone(source);

        // Map unique IDs
        clone.UniqueId = _uidMapper.Map(source.UniqueId);
        clone.Header_FundInstrumentUid = _uidMapper.Map(source.Header_FundInstrumentUid);
        clone.Header_BookVpUid = _uidMapper.Map(source.Header_BookVpUid);
        clone.Header_CancelBookVpUid = _uidMapper.Map(source.Header_CancelBookVpUid);
        clone.Header_DefaultValuationPriceUid = _uidMapper.Map(source.Header_DefaultValuationPriceUid);
        clone.Header_ProductUid = _uidMapper.Map(source.Header_ProductUid);
        clone.FinancialInstrument_FundInstrumentId = _uidMapper.Map(source.FinancialInstrument_FundInstrumentId);

        // Units
        if (decimal.TryParse(source.FinancialInstrument_UnitsNumber, out var units))
        {
            var factor = _hasher.GetDecimal(source.UniqueId + ":units", 0.4m, 0.6m);
            clone.FinancialInstrument_UnitsNumber = Math.Floor(units * factor).ToString();
        }

        // Price
        if (decimal.TryParse(source.Execution_Price, out var price))
        {
            var noise = _hasher.GetDecimal(source.UniqueId + ":price", -0.01m, 0.01m);
            clone.Execution_Price = (Math.Floor((price + noise) * 100m) / 100m).ToString("0.00");
        }

        // Recalculate amounts
        Recalculate(clone);

        return clone;
    }

    private void Recalculate(Trades trade)
    {
        if (decimal.TryParse(trade.Execution_Price, out var price) &&
            decimal.TryParse(trade.FinancialInstrument_UnitsNumber, out var units))
        {
            var gross = units * price;
            trade.FinancialInstrument_GrossAmount = gross.ToString("0.00");
            trade.FinancialInstrument_NetAmount = trade.FinancialInstrument_GrossAmount;
        }
    }

    private Trades Clone(Trades source)
    {

        return new Trades
        {
            UniqueId = source.UniqueId,
            Header_UniqueId = source.Header_UniqueId,
            Header_UpdatedDateTime = source.Header_UpdatedDateTime,
            Header_LOBSystem = source.Header_LOBSystem,
            Header_CreationDateTime = source.Header_CreationDateTime,
            Header_FundInstrumentUid = source.Header_FundInstrumentUid,
            Header_BookVpUid = source.Header_BookVpUid,
            Header_CancelBookVpUid = source.Header_CancelBookVpUid,
            Header_DefaultValuationPriceType = source.Header_DefaultValuationPriceType,
            Header_DefaultValuationPriceUid = source.Header_DefaultValuationPriceUid,
            Header_ProductUid = source.Header_ProductUid,
            Header_ActionDateTime = source.Header_ActionDateTime,
            AccountServicer_AccountServicerBicXorId = source.AccountServicer_AccountServicerBicXorId,
            Order_OrderType = source.Order_OrderType,
            Order_OriginType_Code = source.Order_OriginType_Code,
            Order_OriginType_Value = source.Order_OriginType_Value,
            Order_OrderReference = source.Order_OrderReference,
            Order_TransactionType_Code = source.Order_TransactionType_Code,
            Order_TransactionType_Value = source.Order_TransactionType_Value,
            Order_SaleOrRepurchase = source.Order_SaleOrRepurchase,
            Order_ExpectedSettlementDateTime = source.Order_ExpectedSettlementDateTime,
            Execution_LegId = source.Execution_LegId,
            Execution_Price = source.Execution_Price,
            Execution_PriceType_Code = source.Execution_PriceType_Code,
            Execution_PriceType_Value = source.Execution_PriceType_Value,
            Execution_BookDateTime = source.Execution_BookDateTime,
            Execution_DealReference = source.Execution_DealReference,
            Execution_PriceDateTime = source.Execution_PriceDateTime,
            Execution_TradeDateTime = source.Execution_TradeDateTime,
            Execution_SettlementAmount = source.Execution_SettlementAmount,
            Execution_CashSettlementDate = source.Execution_CashSettlementDate,
            Execution_InSpecie = source.Execution_InSpecie,
            Execution_CumDividendIndicator = source.Execution_CumDividendIndicator,
            OrderStatus_Priced = source.OrderStatus_Priced,
            OrderStatus_Status = source.OrderStatus_Status,
            OrderStatus_Settled = source.OrderStatus_Settled,
            OrderStatus_Executed = source.OrderStatus_Executed,
            OrderStatus_Failed = source.OrderStatus_Failed,
            OrderStatus_Cancelled = source.OrderStatus_Cancelled,
            OrderStatus_Accepted = source.OrderStatus_Accepted,
            InvestmentAccount_AccountId = source.InvestmentAccount_AccountId,
            InvestmentAccount_AccountServicer_AccountServicerBicXorId = source.InvestmentAccount_AccountServicer_AccountServicerBicXorId,
            FinancialInstrument_LegId = source.FinancialInstrument_LegId,
            FinancialInstrument_NetAmount = source.FinancialInstrument_NetAmount,
            FinancialInstrument_GrossAmount = source.FinancialInstrument_GrossAmount,
            FinancialInstrument_UnitsNumber = source.FinancialInstrument_UnitsNumber,
            FinancialInstrument_UnitsOrCash = source.FinancialInstrument_UnitsOrCash,
            FinancialInstrument_CurrencyCode = source.FinancialInstrument_CurrencyCode,
            FinancialInstrument_FundInstrumentId = source.FinancialInstrument_FundInstrumentId,
            FinancialInstrument_EstimatedNetAmount = source.FinancialInstrument_EstimatedNetAmount,
            FinancialInstrument_EstimatedGrossAmount = source.FinancialInstrument_EstimatedGrossAmount,
            FinancialInstrument_EstimatedUnitsNumber = source.FinancialInstrument_EstimatedUnitsNumber,
            RelatedPartyDistributor_RelatedPartyId = source.RelatedPartyDistributor_RelatedPartyId,
            OrderCancellation_CreationDateTime = source.OrderCancellation_CreationDateTime,
            OrderCancellation_TradeCancelledDateTime = source.OrderCancellation_TradeCancelledDateTime,
            OrderCancellation_BookCancelledDateTime = source.OrderCancellation_BookCancelledDateTime,
            OrderCancellation_PriceCancelledDateTime = source.OrderCancellation_PriceCancelledDateTime,
            OrderCancellation_CancelledPrice = source.OrderCancellation_CancelledPrice,
            OrderCancellation_CancelledPriceType_Code = source.OrderCancellation_CancelledPriceType_Code,
            OrderCancellation_CancelledPriceType_Value = source.OrderCancellation_CancelledPriceType_Value,
            OrderCancellation_CumDividendIndicator = source.OrderCancellation_CumDividendIndicator,
            OrderCancellation_CancelMonUnpriced = source.OrderCancellation_CancelMonUnpriced
        };
    }
}