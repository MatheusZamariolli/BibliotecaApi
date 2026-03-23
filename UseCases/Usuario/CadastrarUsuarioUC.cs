using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Repositories;
using BibliotecaApi.UseCases.Usuario.DTO;

namespace BibliotecaApi.UseCases.Usuario;

public class CadastrarUsuarioUC
{
    private UsuarioRepository _repository = new UsuarioRepository();

    public async Task<int> Execute(CadastrarUsuarioInputDTO input)
    {
        if (await _repository.CPFJaExiste(input.CPF))
           throw new Exception("Usuário com este CPF já está cadastrado.");

        try
        {
            var usuario = new UsuarioEntity();
            usuario.Cadastrar(input.Nome, input.CPF, input.Email);
            int idNovoUsuario = await _repository.Cadastrar(usuario);
            return idNovoUsuario;
        }
        catch (Exception ex)
        {
            throw new Exception("Erro ao cadastrar usuário: " + ex.Message);
        }
    }
}