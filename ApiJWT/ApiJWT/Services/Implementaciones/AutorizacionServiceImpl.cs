using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Mvc;


using Microsoft.IdentityModel.JsonWebTokens;

using ApiJWT.Models;
using ApiJWT.Models.Custom;
using System.Security.Cryptography;

namespace ApiJWT.Services.Implementaciones
{
    public class AutorizacionServiceImpl : IAutorizacionService
    {
        private readonly DbapijwtContext _dbapijwtContext;
        //Es una interfaz que te permite leer la configuración de tu aplicación, venga de donde venga
        private readonly IConfiguration _configuracion;

        public AutorizacionServiceImpl(DbapijwtContext dbapijwtContext, IConfiguration configuracion)
        {
            _dbapijwtContext = dbapijwtContext;
            _configuracion = configuracion;
        }
        private string GenerarToken(string IdUsuario)
        {
            //Así accedemos al valor que tenemos dentro de nuestro appsetings.json
            var key = _configuracion.GetValue<string>("JwtSettings:key");
            //Convertimos la llave en un array convirtiendo la info a bytes
            //Para firmar un token, la criptografía solo trabaja con bytes.
            /*
                JWT se firma con criptografía
                Criptografía usa bytes
                El string es solo una forma cómoda de guardar la clave
                UTF8 > ASCII
             */
            var keyBytes = Encoding.UTF8.GetBytes(key);
            /*
                Piensa en ClaimsIdentity como el pasaporte oficial del usuario dentro de tu API 🛂
                ¿Qué es ClaimsIdentity?
                Es una clase que agrupa claims y dice:
                “Esta identidad pertenece a alguien y estos son sus datos verificados”.
                Un claim es una afirmación:
                “este usuario se llama Tomás”
                “su id es 42”
                “tiene rol Admin”
                Contiene la informacion  del idUsuario
             */
            var claims = new ClaimsIdentity();
            claims.AddClaim(new Claim(ClaimTypes.NameIdentifier, IdUsuario));
            //Crear Credencial
            var credencialesToken = new SigningCredentials(
                new SymmetricSecurityKey(keyBytes),
                SecurityAlgorithms.HmacSha256Signature
                );
            /*
                Es un objeto que describe un token antes de crearlo.
                Tú no firmas nada aquí.
                Tú solo dices:
                “Quiero un token así, con estas reglas”.
                Luego el token handler lo fabrica.
             */
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = claims,
                Expires = DateTime.UtcNow.AddMinutes(1),
                SigningCredentials = credencialesToken
            };

            var tokenHandler = new JsonWebTokenHandler();
            return tokenHandler.CreateToken(tokenDescriptor);
            /*Forma con using System.IdentityModel.Tokens.Jwt;
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenConfig = tokenHandler.CreateToken(tokenDescriptor);

            string tokenCreado = tokenHandler.WriteToken(tokenConfig);
            return tokenCreado;
            */
        }
        //Ese método es una fábrica de llaves ultra seguras
        private string GenerarRefreshToken()
        {
            var byteArray = new byte[64];
            var refreshToken = "";

            using(var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(byteArray);
                refreshToken = Convert.ToBase64String(byteArray);
            }
            return refreshToken;
        }

        private async Task<AutorizacionResponse> GuardarHistorialRefreshToken(
            int idUsuario,
            string token,
            string refreshToken
            ){
            var historialRefreshToken = new HistorialRefreshToken
            {
                IdUsuario = idUsuario,
                Token = token,
                RefreshToken = refreshToken,
                FechaCreacion = DateTime.UtcNow,
                //Normalmente se ponen horas o dias pero por ejemplo solo se pone minutos 
                FechaExpiracion = DateTime.UtcNow.AddMinutes(2)
                
            };
            await _dbapijwtContext.HistorialRefreshTokens.AddAsync( historialRefreshToken );
            await _dbapijwtContext.SaveChangesAsync();

            return new AutorizacionResponse() {Token = token, RefreshToken = refreshToken, Resultado = true, Msg = "Ok" };
        }


        public async Task<AutorizacionResponse> DevolverToken(AutorizacionRequest autorizacion)
        {

            var usuario_encontrado = _dbapijwtContext.Usuarios.FirstOrDefault(x =>
                x.NombreUsuario == autorizacion.NombreUsuario &&
                x.Clave == autorizacion.Clave
            );
            if (usuario_encontrado == null)
            {
                return await Task.FromResult<AutorizacionResponse>(null);
            }
            string tokenCreado = GenerarToken(usuario_encontrado.IdUsuario.ToString());
            string refreshTokenCreado = GenerarRefreshToken();
            //return new AutorizacionResponse() { Token = tokenCreado,Resultado=true,Msg="Ok"};
            return await GuardarHistorialRefreshToken(usuario_encontrado.IdUsuario,tokenCreado,refreshTokenCreado);
            
        }

        public async Task<AutorizacionResponse> DevolverRefreshToken(RefreshTokenRequest refreshTokenRequest, int idUsuario)
        {
            var refreshTokenEncontrado = _dbapijwtContext.HistorialRefreshTokens.FirstOrDefault(x =>
                x.Token == refreshTokenRequest.TokenExpirado &&
                x.RefreshToken == refreshTokenRequest.RefreshToken &&
                x.IdUsuario == idUsuario);

            if (refreshTokenEncontrado == null)
                return new AutorizacionResponse { Resultado = false, Msg = "No existe Refresh" };

            var refreshTokenCreado = GenerarRefreshToken();
            var tokenCreado = GenerarToken(idUsuario.ToString());

            return await GuardarHistorialRefreshToken(idUsuario,tokenCreado,refreshTokenCreado);
        }
    }
}
