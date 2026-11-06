using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace KTrain12306.Model
{
    [JsonObject(NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class OrderDTO
    {
        public string SequenceNo { get; set; }
        public string OrderDate { get; set; }
        public int? TicketTotalnum { get; set; }
        public decimal? TicketPriceAll { get; set; }
        public string CancelFlag { get; set; }
        public string ResignFlag { get; set; }
        public string ReturnFlag { get; set; }
        public string PrintEticketFlag { get; set; }
        public string PayFlag { get; set; }
        public string PayResignFlag { get; set; }
        public string ConfirmFlag { get; set; }
        public List<Ticket> Tickets { get; set; }
        public string ReserveFlagQuery { get; set; }
        public string IfShowResigningInfo { get; set; }

        // 特殊小驼峰字段显式声明，防止被蛇形策略误转
        [JsonProperty("recordCount")]
        public string RecordCount { get; set; }

        [JsonProperty("isNeedSendMailAndMsg")]
        public string IsNeedSendMailAndMsg { get; set; }

        public List<string> ArrayPassserNamePage { get; set; }
        public List<string> FromStationNamePage { get; set; }
        public List<string> ToStationNamePage { get; set; }

        public string StartTrainDatePage { get; set; }
        public string StartTimePage { get; set; }
        public string ArriveTimePage { get; set; }
        public string TrainCodePage { get; set; }
        public string TicketTotalPricePage { get; set; }
        public string ComeGoTravellerOrderPage { get; set; }

        [JsonProperty("canOffLinePay")]
        public string CanOffLinePay { get; set; }

        public string IfDeliver { get; set; }
        public string InsureQueryNo { get; set; }
        public string SyxFlag { get; set; }
    }

    [JsonObject(NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class Ticket
    {
        public StationTrainDTO StationTrainDTO { get; set; }
        public PassengerDTO PassengerDTO { get; set; }
        public string TicketNo { get; set; }
        public string SequenceNo { get; set; }
        public string BatchNo { get; set; }
        public string TrainDate { get; set; }
        public string TrainDateLocal { get; set; }
        public string CoachNo { get; set; }
        public string CoachName { get; set; }
        public string SeatNo { get; set; }
        public string SeatName { get; set; }
        public string SeatFlag { get; set; }
        public string SeatTypeCode { get; set; }
        public string SeatTypeName { get; set; }
        public string TicketTypeCode { get; set; }
        public string TicketTypeName { get; set; }
        public string ReserveTime { get; set; }
        public string LimitTime { get; set; }
        public string LoseTime { get; set; }
        public string PayLimitTime { get; set; }
        public decimal? TicketPrice { get; set; }
        public string PrintEticketFlag { get; set; }
        public string EticketFlag { get; set; }
        public string ResignFlag { get; set; }
        public string ReturnFlag { get; set; }
        public string ReturnMsg { get; set; }
        public string ConfirmFlag { get; set; }
        public string PayModeCode { get; set; }
        public string TicketStatusCode { get; set; }
        public string TicketStatusName { get; set; }
        public string CancelFlag { get; set; }
        public int? AmountChar { get; set; }
        public string TradeMode { get; set; }
        public string StartTrainDatePage { get; set; }
        public string StrTicketPricePage { get; set; }
        public string ComeGoTravellerTicketPage { get; set; }
        public string ReturnDeliverFlag { get; set; }
        public string DeliverFeeChar { get; set; }
        public bool? IsNeedAlertFlag { get; set; }
        public string IsDeliver { get; set; }
        public string DynamicProp { get; set; }
        public string FeeChar { get; set; }
        public string InsureQueryNo { get; set; }
        public string ColumnNineMsg { get; set; }
        public string LcFlag { get; set; }
        public string IntegralPayFlag { get; set; }
        public string TrmsPriceRate { get; set; }
        public string TrmsPriceNumber { get; set; }
        public string TrmsServiceCode { get; set; }
        public string ExtTicketNo { get; set; }
        public string BookUserName { get; set; }
        public string SaleModeType { get; set; }
        public string IfCash { get; set; }
        public string AlternateFlag { get; set; }

        [JsonProperty("has608Message")]
        public string Has608Message { get; set; } // 此字段本身为驼峰加数字，需显式声明

        public string InvoiceState { get; set; }
        public string OfflineReturnDate { get; set; }
        public string PurposeCode { get; set; }
        public string TradeNo { get; set; }
        public string ResignInfo { get; set; }
        public string FeatureLabel { get; set; }
        public string DwFlag { get; set; }
        public string SyxFlag { get; set; }
        public double? PreferenceRate { get; set; }
        public string PreferenceWord { get; set; }
        public string XwzhMsg { get; set; }
    }

    [JsonObject(NamingStrategyType = typeof(SnakeCaseNamingStrategy))]
    public class PassengerDTO
    {
        public string PassengerName { get; set; }
        public DateTime BornDate { get; set; }
        public string CountryCode { get; set; }
        //1:身份证 P:台湾居民居住证 K:港澳居民居住证 H:外国人永久居留身份证 A:外国护照 B:中国护照 C:港澳居民来往内地通行证 G:台湾居民来往大陆通行证
        public string PassengerIdTypeCode { get; set; }
        public string PassengerIdTypeName { get; set; }
        public string PassengerIdNo { get; set; } //模糊后
        public string TotalTimes { get; set; } //?
        public string AllEncStr { get; set; } //?
        public string IsAdult { get; set; }

        [JsonProperty("IsYongThan10")] //typo by 12306
        public string IsYoungerThan10 { get; set; }
        [JsonProperty("IsYongThan14")] //typo by 12306
        public string IsYoungerThan14 { get; set; }
        [JsonProperty("IsOldThan60")]
        public string IsOlderThan60 { get; set; }
        public string MobileCode { get; set; }
        [JsonProperty("temporay_age60")]
        public string TemporayAge60 { get; set; }
    }

    
}
