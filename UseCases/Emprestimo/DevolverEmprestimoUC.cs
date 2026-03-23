using BibliotecaApi.Infrastructure.Repositories;
using BibliotecaApi.UseCases.Emprestimo.DTO;

namespace BibliotecaApi.UseCases.Emprestimo;

public class DevolverEmprestimoUC
{
    private readonly EmprestimoRepository _emprestimoRepository = new EmprestimoRepository();
    private readonly LivroRepository _livroRepository = new LivroRepository();
    private readonly UsuarioRepository _usuarioRepository = new UsuarioRepository();

    public async Task<string> Execute(DevolverEmprestimoInputDTO input)
    {
        try
        {
            var emprestimo = await _emprestimoRepository.ObterPorIdAsync(input.IdEmprestimo);

            if (emprestimo == null)
                throw new Exception("Empréstimo não encontrado.");

            if (emprestimo.DataDevolucao != null)
                throw new Exception("Este empréstimo já foi devolvido.");

            emprestimo.RegistrarDevolucao();

            await _emprestimoRepository.Atualizar(emprestimo);

            await _livroRepository.MarcarComoDisponivel(emprestimo.IdLivro);

            await _usuarioRepository.AtualizarAtraso(emprestimo.IdUsuario, false);

            return $"Empréstimo devolvido com sucesso. Multa: R${emprestimo.Multa:F2}, Total a pagar: R${emprestimo.Total:F2}";
        }
        catch (Exception ex)
        {
            throw new Exception("Erro ao devolver o  empréstimo: " + ex.Message);
        }
    }
}
