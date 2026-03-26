using DataCloak.Abstractions;
using DataCloak.Models;

namespace DataCloak;

public class TradeTransformStrategy
{
    private readonly IUidMapper _uidMapper;
    private readonly IDeterministicHasher _hasher;
    
    public TradeTransformStrategy(IUidMapper uidMapper, IDeterministicHasher hasher)
    {
        _uidMapper = uidMapper;
        _hasher = hasher;
    }
    
    public Trades Transform(Trades trade)
    {
        var newTrade = Clone(trade);

        // UID mapping
        newTrade.UniqueId = _uidMapper.Map(trade.UniqueId);

        // Units → scaled

  if (decimal.TryParse(trade.FinancialInstrument_UnitsNumber, out var units))
  {
      var factor = _hasher.GetDecimal(trade.UniqueId + ":units", 0.4m, 0.6m);

      var transformed = Math.Floor(units * factor);

      newTrade.FinancialInstrument_UnitsNumber = transformed.ToString();
  }
  else
  {
      // Fallback if parsing fails
      newTrade.FinancialInstrument_UnitsNumber = trade.FinancialInstrument_UnitsNumber;
  }
  

        // Price → rounded + noise
        if (decimal.TryParse(trade.Execution_Price, out var price))
        {
            var noise = _hasher.GetDecimal(trade.UniqueId + ":price", -0.01m, 0.01m);

            var transformed = Math.Floor((price + noise) * 100m) / 100m;

            newTrade.Execution_Price = transformed.ToString("0.00");
        }
        else
        {
            newTrade.Execution_Price = trade.Execution_Price;
        }

        // Recalculate amounts
        Recalculate(newTrade);

        // Remap relationships
        newTrade.Header_BookVpUid = _uidMapper.Map(trade.Header_BookVpUid);
        newTrade.Header_ProductUid = _uidMapper.Map(trade.Header_ProductUid);
        newTrade.Header_FundInstrumentUid = _uidMapper.Map(trade.Header_FundInstrumentUid);

        return newTrade;
    }
    
    private void Recalculate(Trades trade)
    {
        if (decimal.TryParse(trade.Execution_Price, out var price))
        {
            var noise = _hasher.GetDecimal(trade.UniqueId + ":price", -0.01m, 0.01m);

            var transformed = Math.Floor((price + noise) * 100m) / 100m;

            trade.Execution_Price = transformed.ToString("0.00");
        }
        else
        {
            trade.Execution_Price = trade.Execution_Price;
        }
        // TODO Fix Net amount calculations
        trade.FinancialInstrument_NetAmount =
            trade.FinancialInstrument_GrossAmount;
    }

private Trades Clone(Trades source)
{
    if (source == null) return null;

    return new Trades
    {
        // Identity
        UniqueId = source.UniqueId,

        // Header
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

        // Account Servicer
        AccountServicer_AccountServicerBicXorId = source.AccountServicer_AccountServicerBicXorId,

        // Order
        Order_OrderType = source.Order_OrderType,
        Order_OriginType_Code = source.Order_OriginType_Code,
        Order_OriginType_Value = source.Order_OriginType_Value,
        Order_OrderReference = source.Order_OrderReference,
        Order_TransactionType_Code = source.Order_TransactionType_Code,
        Order_TransactionType_Value = source.Order_TransactionType_Value,
        Order_SaleOrRepurchase = source.Order_SaleOrRepurchase,
        Order_ExpectedSettlementDateTime = source.Order_ExpectedSettlementDateTime,

        // Execution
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

        // Order Status
        OrderStatus_Priced = source.OrderStatus_Priced,
        OrderStatus_Status = source.OrderStatus_Status,
        OrderStatus_Settled = source.OrderStatus_Settled,
        OrderStatus_Executed = source.OrderStatus_Executed,
        OrderStatus_Failed = source.OrderStatus_Failed,
        OrderStatus_Cancelled = source.OrderStatus_Cancelled,
        OrderStatus_Accepted = source.OrderStatus_Accepted,

        // Investment Account
        InvestmentAccount_AccountId = source.InvestmentAccount_AccountId,
        InvestmentAccount_AccountServicer_AccountServicerBicXorId =
            source.InvestmentAccount_AccountServicer_AccountServicerBicXorId,

        // Financial Instrument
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

        // Related Party
        RelatedPartyDistributor_RelatedPartyId = source.RelatedPartyDistributor_RelatedPartyId,

        // Order Cancellation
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