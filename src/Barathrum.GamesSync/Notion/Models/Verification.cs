using Barathrum.GamesSync.Notion.Enums;

namespace Barathrum.GamesSync.Notion.Models;

internal sealed record Verification
{
    public required VerificationState State { get; init; }
    public User? VerifiedBy { get; init; }
    public Date? Date { get; init; }
}
