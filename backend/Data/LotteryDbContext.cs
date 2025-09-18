using Microsoft.EntityFrameworkCore;

namespace VLottery.Api.Data;

public class LotteryDbContext : DbContext
{
    public LotteryDbContext(DbContextOptions<LotteryDbContext> options) : base(options)
    {
    }

    public DbSet<Participant> Participants { get; set; }
}
