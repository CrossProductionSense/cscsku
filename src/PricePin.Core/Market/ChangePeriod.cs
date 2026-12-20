// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using System.Text.Json.Serialization;

namespace PricePin.Core.Market;

/// <summary>The time span a widget's change and sparkline cover.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<ChangePeriod>))]
public enum ChangePeriod
{
    Hour,
    Day,
    Week,
}
