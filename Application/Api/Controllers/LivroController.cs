using BibliotecaApi.Application.Api.Responses;
using BibliotecaApi.UseCases.Livro;
using BibliotecaApi.UseCases.Livro.DTO;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using Microsoft.AspNetCore.Authorization;

namespace BibliotecaApi.Application.Api.Controllers;

[ApiController]
[Route("[controller]/[action]")]
[Authorize]
public class LivroController : Controller
{
    private readonly CadastrarLivroUC _cadastrarLivroUC = new CadastrarLivroUC();

 
    [HttpPost]
    [SwaggerOperation(Summary = "Adiciona uma nova categoria retornando o seu respectivo Id")]
    [SwaggerResponse(StatusCodes.Status201Created, Type = typeof(ApiResponse<int>))]
    [SwaggerResponse(StatusCodes.Status400BadRequest)]
    [SwaggerResponse(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Cadastrar(CadastrarLivroInputDTO input)
    {
        try
        {
            int newId = await _cadastrarLivroUC.Execute(input);
            return Ok(ApiResponse<int>.Ok(newId));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<int>.Falha(ex.Message));
        }

    }

    private readonly ListarLivrosUC _listarLivrosUC = new ListarLivrosUC();


    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        try
        {
            List<ListarLivrosOutputDTO> list = await _listarLivrosUC.Execute();
            return Ok(ApiResponse<List<ListarLivrosOutputDTO>>.Ok(list));
        }
        catch (Exception ex)
        {
            return BadRequest(ApiResponse<List<ListarLivrosOutputDTO>>.Falha(ex.Message));
        }

    }
}
