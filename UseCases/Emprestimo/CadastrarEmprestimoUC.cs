using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Repositories;
using BibliotecaApi.UseCases.Emprestimo.DTO;

namespace BibliotecaApi.UseCases.Emprestimo;

public class CadastrarEmprestimoUC
{
    private readonly EmprestimoRepository _emprestimoRepository = new EmprestimoRepository();
    private readonly LivroRepository _livroRepository = new LivroRepository();
    private readonly UsuarioRepository _usuarioRepository = new UsuarioRepository();

    public async Task<int> Execute(CadastrarEmprestimoInputDTO input)
    {
        if (await _emprestimoRepository.LivroJaEstaEmprestado(input.IdLivro))
            throw new Exception("Este livro já está emprestado e ainda não foi devolvido.");

        if (await _emprestimoRepository.UsuarioTemAtraso(input.IdUsuario))
        {
            await _usuarioRepository.AtualizarAtraso(input.IdUsuario, true);
            throw new Exception("Usuário com empréstimo em atraso não pode realizar novo empréstimo.");
        }

        try
        {
            var emprestimo = new EmprestimoEntity();    
            
            emprestimo.Cadastrar(input.IdUsuario, input.IdLivro, input.DataPrevistaDevolucao);             

            int idEmprestimo = await _emprestimoRepository.Cadastrar(emprestimo);

            // Marca o livro como indisponível
            await _livroRepository.MarcarComoIndisponivel(input.IdLivro);

            return idEmprestimo;
        }
        catch (Exception ex)
        {
            throw new Exception("Erro ao cadastrar empréstimo: " + ex.Message);
        }
    }
}
