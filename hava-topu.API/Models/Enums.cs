using System.Text.Json.Serialization;

namespace hava_topu.API.Models;

[JsonConverter(typeof(JsonStringEnumConverter))] 
public enum NbaMonth
{
    October,
    November,
    December,
    January,
    February,
    March,
    April,
    May,
    June
}