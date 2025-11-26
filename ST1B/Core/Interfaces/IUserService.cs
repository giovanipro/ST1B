namespace ST1B.Core.Interfaces
{
    public interface IUserService
    {
        /// <summary>
        /// Obtém o ID (Primary Key) do usuário que está atualmente logado.
        /// </summary>
        /// <returns>O ID do usuário (int).</returns>
        int GetLoggedInUserId();
    }
}