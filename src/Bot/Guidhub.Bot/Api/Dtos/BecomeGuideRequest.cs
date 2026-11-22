using System.Text.Json.Serialization;

namespace Guidhub.Bot.Api.Dtos;

public sealed record BecomeGuideRequest(
    [property: JsonPropertyName("bio")] string Bio,
    [property: JsonPropertyName("paymentDetails")] string PaymentDetails);
