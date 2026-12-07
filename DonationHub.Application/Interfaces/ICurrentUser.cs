namespace DonationHub.Application.Interfaces;

public interface ICurrentUser
{
    Guid? UserId { get; }
}
