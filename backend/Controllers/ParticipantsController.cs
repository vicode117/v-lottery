using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VLottery.Api.Data;

namespace VLottery.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ParticipantsController : ControllerBase
{
    private readonly LotteryDbContext _context;

    public ParticipantsController(LotteryDbContext context)
    {
        _context = context;
    }

    public class RegistrationRequest
    {
        public required string DeviceIdentifier { get; set; }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegistrationRequest request)
    {
        var existingParticipant = await _context.Participants
            .FirstOrDefaultAsync(p => p.DeviceIdentifier == request.DeviceIdentifier);

        if (existingParticipant != null)
        {
            return Ok(new { lotteryCode = existingParticipant.LotteryCode });
        }

        string newLotteryCode;
        do
        {
            newLotteryCode = GenerateLotteryCode();
        } while (await _context.Participants.AnyAsync(p => p.LotteryCode == newLotteryCode));

        var newParticipant = new Participant
        {
            DeviceIdentifier = request.DeviceIdentifier,
            LotteryCode = newLotteryCode,
            Timestamp = DateTime.UtcNow
        };

        _context.Participants.Add(newParticipant);
        await _context.SaveChangesAsync();

        return Ok(new { lotteryCode = newParticipant.LotteryCode });
    }

    [HttpGet("count")]
    public async Task<IActionResult> GetCount()
    {
        var count = await _context.Participants.CountAsync();
        return Ok(new { count });
    }

    [HttpGet("winner/{drawNumber}")]
    public async Task<IActionResult> GetWinner(int drawNumber)
    {
        var winner = await _context.Participants.FindAsync(drawNumber);

        if (winner == null)
        {
            return NotFound();
        }

        return Ok(winner);
    }

    private static string GenerateLotteryCode(int length = 6)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        return new string(Enumerable.Repeat(chars, length)
            .Select(s => s[Random.Shared.Next(s.Length)]).ToArray());
    }
}
