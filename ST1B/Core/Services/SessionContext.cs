using ST1B.Core.Interfaces;

namespace ST1B.Application.Services
{
    public class SessionContext : ISessionContext
    {
        private int _userId = 0; // 0 ou outro valor para indicar que ninguém está logado

        public int UserId => _userId;

        public void SetCurrentUser(int userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("O ID do usuário deve ser positivo.", nameof(userId));
            }
            _userId = userId;
        }
    }
}