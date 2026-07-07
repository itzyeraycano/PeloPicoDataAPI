using PeloPicoData.Core.DTOs;
using System.Threading.Tasks;

namespace PeloPicoData.Logic.Interfaces
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto);
        Task<(string Token, string Role)> LoginAsync(LoginDto dto);
        void Logout();
        void SetAuthCookie(string token);
    }
}