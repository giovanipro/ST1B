namespace ST1B.Core.Interfaces
{
    public interface ISessionContext
    {
        int UserId { get; }
        void SetCurrentUser(int userId);
    }
}