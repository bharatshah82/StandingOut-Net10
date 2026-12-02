using StandingOut.Business.Services.Interfaces;
using System;
using JWT;
using JWT.Algorithms;
using JWT.Serializers;
using DTO = StandingOut.Data.DTO;
using JWT.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;

namespace StandingOut.Business.Services
{
    public class JWTService : IJWTService
    {
        public void Dispose()
        {
            GC.Collect();
        }
        private readonly IConfiguration _configuration;
        private IJsonSerializer _serializer = new JsonNetSerializer();
        private IDateTimeProvider _provider = new UtcDateTimeProvider();
        private IBase64UrlEncoder _urlEncoder = new JwtBase64UrlEncoder();
        private IJwtAlgorithm _algorithm = new HMACSHA256Algorithm();
        public JWTService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public DateTime GetExpiryTimestamp(string accessToken)
        {
            try
            {
                IJwtValidator _validator = new JwtValidator(_serializer, _provider);
                IJwtDecoder decoder = new JwtDecoder(_serializer, _validator, _urlEncoder, _algorithm);
                var token = decoder.DecodeToObject<DTO.SystemObjects.JwtToken>(accessToken);
                DateTimeOffset dateTimeOffset = DateTimeOffset.FromUnixTimeSeconds(token.exp);
                return dateTimeOffset.UtcDateTime;
            }
            catch (TokenExpiredException)
            {
                return DateTime.MinValue;
            }
            catch (SignatureVerificationException)
            {
                return DateTime.MinValue;
            }
            catch (Exception)
            {
                // ... remember to handle the generic exception ...
                return DateTime.MinValue;
            }
        }

        public bool TryValidateToken(string accessToken, out DateTime expiresUtc)
        {
            expiresUtc = DateTime.MinValue;

            if (string.IsNullOrWhiteSpace(accessToken))
                return false;

            var parameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])),
                ValidateIssuer = true,
                ValidIssuer = _configuration["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = _configuration["Jwt:Audience"],
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            try
            {
                new JwtSecurityTokenHandler().ValidateToken(accessToken, parameters, out var validatedToken);
                expiresUtc = validatedToken.ValidTo;
                return true;
            }
            catch (SecurityTokenException)
            {
                return false;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
