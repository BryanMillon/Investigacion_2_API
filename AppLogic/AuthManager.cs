using DataAccess.Crud;
using DTO;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AppLogic
{
    public interface IAuthManager
    {
        LoginResponse? Login(LoginRequest request);
    }

    public class AuthManager : IAuthManager
    {
        private readonly IConfiguration _config;

        public AuthManager(IConfiguration config)
        {
            _config = config;
        }

        public LoginResponse? Login(LoginRequest request)
        {
            var crud = new UserCrud();
            var user = crud.GetByCredentials(request.UserName, request.Password);

            if (user == null) return null;

            return new LoginResponse
            {
                Token = GenerateToken(user),
                FullName = user.FullName,
                Role = user.Role
            };
        }

        private string GenerateToken(User user)
        {
            // PASO 1: Crear la lista de claims (datos del usuario que van dentro del token)
            var claimsList = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()), // ID único del usuario
        new Claim(ClaimTypes.Name,           user.UserName),      // nombre de usuario
        new Claim(ClaimTypes.Email,          user.Email),         // correo electrónico
        new Claim(ClaimTypes.Role,           user.Role)           // rol: Admin, Patient, Doctor, etc
    };

            // PASO 2: Si el usuario es un paciente, agregar su PatientId al token
 
            if (user.Role == "Patient")
            {
                // Buscar en la BD el PatientId que corresponde a este UserId
                var patientCrud = new PatientCrud();
                var patientId = patientCrud.GetPatientIdByUserId(user.Id);

                // Si encontró el PatientId, agregarlo como claim personalizado
                if (patientId.HasValue)
                    claimsList.Add(new Claim("PatientId", patientId.Value.ToString()));
            }

            // PASO 3: Crear la llave de seguridad usando la clave secreta del appsettings.json
     
            var key = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

            // Definir el algoritmo de firma: HMAC SHA256
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // PASO 4: Construir el token JWT con toda la información
            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],       // quién emite el token: "MedicalSolutionAPI"
                audience: _config["Jwt:Audience"],     // para quién es: "MedicalSolutionClient"
                claims: claimsList,                  // los datos del usuario
                expires: DateTime.UtcNow.AddHours(8), // el token vence en 8 horas
                signingCredentials: creds                        // la firma de seguridad
            );

            // PASO 5: Convertir el token a string (eyJhbGci...) y devolverlo
        
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}