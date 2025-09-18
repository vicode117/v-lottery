namespace VLottery.Api.Data;

public class Participant
{
    public int Id { get; set; }
    public required string DeviceIdentifier { get; set; }
    public required string LotteryCode { get; set; }
    public DateTime Timestamp { get; set; }
}
