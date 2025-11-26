using ST1B.Core.Interfaces;
using System;

namespace ST1B.Application.Services
{
    // A classe que implementa IUserService (anteriormente mencionada)
    public class UserService : IUserService
    {
        private readonly ISessionContext _sessionContext;

        public UserService(ISessionContext sessionContext)
        {
            _sessionContext = sessionContext;
        }

        public int GetLoggedInUserId()
        {
            if (_sessionContext.UserId <= 0)
            {
                // Lança exceção se for tentado usar o serviço sem login
                throw new InvalidOperationException("Nenhum usuário logado. Ação de auditoria falhou.");
            }
            return _sessionContext.UserId;
        }
    }
}