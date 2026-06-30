namespace Application.Interfaces.Common
{
    public interface ICurrentUserService
    {
        int UserId { get; }
        string? Username { get; }
        bool IsAuthenticated { get; }
    }
}
