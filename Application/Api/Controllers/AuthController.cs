using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using BibliotecaApi.UseCases.Auth.DTO;

namespace BibliotecaApi.Application.Api.Controllers;

[ApiController]
[Route("[controller]/[action]")]
public class AuthController : Controller
{
    private readonly IConfiguration _configuration;

    public AuthController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpPost]
    public IActionResult Login([FromBody] LoginInputDTO input)
    {
        string usuarioValido = _configuration["Auth:Usuario"]!;
        string senhaValida = _configuration["Auth:Senha"]!;

        if (input.Usuario != usuarioValido || input.Senha != senhaValida)
            return Unauthorized("Usuário ou senha inválidos.");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            expires: DateTime.Now.AddHours(8),
            signingCredentials: credentials
        );

        string tokenGerado = new JwtSecurityTokenHandler().WriteToken(token);
        return Ok(tokenGerado);
    }
}