using ApiJWT.Models.Custom;
using ApiJWT.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using System.Security.Claims;
namespace ApiJWT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IAutorizacionService _autorizacionService;

        public UsuarioController(IAutorizacionService autorizacionService)
        {
            _autorizacionService = autorizacionService;
        }

        [HttpPost]
        [Route("Autenticar")]
        public async Task<IActionResult> Autenticar([FromBody] AutorizacionRequest autorizacion)
        {
            var resultado_autorizacion = await _autorizacionService.DevolverToken(autorizacion);
            if(resultado_autorizacion == null)
                return Unauthorized();
            return Ok(resultado_autorizacion);
        }

        #region
        /*
         Metodo con using System.IdentityModel.Tokens.Jwt;
            [HttpPost]
            [Route("ObtenerRefreshToken")]
            public async Task<IActionResult> ObtenerRefreshToken([FromBody] RefreshTokenRequest request)
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var tokenExpiradoSupuestamente = tokenHandler.ReadJwtToken(request.TokenExpirado);

                if(tokenExpiradoSupuestamente.ValidTo > DateTime.UtcNow)
                    return BadRequest(new AutorizacionResponse {Resultado= false, Msg="Token no ha expirado" });
            
                string idUsuario = tokenExpiradoSupuestamente.Claims.First(x=>
                    x.Type == JwtRegisteredClaimNames.NameId).Value.ToString();

                var autorizacionResponse = await _autorizacionService.DevolverRefreshToken(request, int.Parse(idUsuario));

                if (autorizacionResponse.Resultado)
                    return Ok(autorizacionResponse);
                else
                    return BadRequest(autorizacionResponse);
            }

         */
        #endregion
        //metodo con using Microsoft.IdentityModel.JsonWebTokens;
        [HttpPost]
        [Route("ObtenerRefreshToken")]
        public async Task<IActionResult> ObtenerRefreshToken([FromBody] RefreshTokenRequest request)
        {
            var tokenHandler = new JsonWebTokenHandler();
            var tokenExpiradoSupuestamente = tokenHandler.ReadJsonWebToken(request.TokenExpirado);


            if (tokenExpiradoSupuestamente.ValidTo > DateTime.UtcNow)
                return BadRequest(new AutorizacionResponse
                {
                    Resultado = false,
                    Msg = "Token no ha expirado"
                });

            string idUsuario = tokenExpiradoSupuestamente.Claims
                .First(x => x.Type == ClaimTypes.NameIdentifier)
                .Value.ToString();

            var autorizacionResponse =
                await _autorizacionService.DevolverRefreshToken(request, int.Parse(idUsuario));

            if (autorizacionResponse.Resultado)
                return Ok(autorizacionResponse);
            else
                return BadRequest(autorizacionResponse);
        }

    }
}
