
using ApiJWT.Models.Custom;

namespace ApiJWT.Services
{
    public interface IAutorizacionService
    {
        //Devuelve un AutorizacionResponse y recibe como parametro un AutorizacionRequest
        Task<AutorizacionResponse> DevolverToken(AutorizacionRequest autorizacion);
        Task<AutorizacionResponse> DevolverRefreshToken(RefreshTokenRequest refreshTokenRequest, int idUsuario);
    }
}
