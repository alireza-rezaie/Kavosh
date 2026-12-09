namespace Domain.Entities.Identity;

public class RaffleWinner
{
    public int Id { get; set; }
    public int MemberUserId { get; set; }
    public DateTime DrawnAt { get; set; }

    // A restarted raffle soft-deletes old winner rows instead of removing history.
    public bool Deleted { get; set; }
}
