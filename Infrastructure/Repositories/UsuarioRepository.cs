using Dapper;
using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Data;

namespace BibliotecaApi.Infrastructure.Repositories;

public class UsuarioRepository
{
    private readonly DbSession _session;

    public UsuarioRepository()
    {
        _session = new DbSession(ConfigurationHelper.GetConfiguration());
    }

    public async Task<int> Cadastrar(UsuarioEntity usuario)
    {
        const string sql = "INSERT INTO Usuarios (nome, cpf, email) VALUES (@nome, @cpf, @email) RETURNING id";

        var parameters = new
        {
            nome = usuario.Nome,
            cpf = usuario.CPF,
            email = usuario.Email
        };

        using (var connection = _session.Connection)
        {
            var result = await _session.Connection.QueryFirstAsync<int>(sql, parameters);
            return result;
        }
    }

    public async Task<bool> CPFJaExiste(string cpf)
    {
        const string sql = "SELECT 1 FROM Usuarios WHERE cpf = @cpf";
        var result = await _session.Connection.QueryFirstOrDefaultAsync<int?>(sql, new { cpf });
        if (result != null)
            return true;
        else
            return false;
    }

    public async Task AtualizarAtraso(int idUsuario, bool temAtraso)
    {
        const string sql = "UPDATE Usuarios SET tem_atraso = @tem_atraso WHERE id = @id";
        await _session.Connection.ExecuteAsync(sql, new { tem_atraso = temAtraso, id = idUsuario });
    }

}
