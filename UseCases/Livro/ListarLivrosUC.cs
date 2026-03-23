using BibliotecaApi.Domain.Entities;
using BibliotecaApi.Infrastructure.Repositories;
using BibliotecaApi.UseCases.Livro.DTO;

namespace BibliotecaApi.UseCases.Livro
{
    public class ListarLivrosUC
    {
        private LivroRepository _repository = new LivroRepository();

        public async Task<List<ListarLivrosOutputDTO>> Execute()
        {
            try
            {
                List<LivroEntity> livros = await _repository.Listar();
                List<ListarLivrosOutputDTO> result = new List<ListarLivrosOutputDTO>();
                foreach (var livro in livros)
                {
                    ListarLivrosOutputDTO dto = new ListarLivrosOutputDTO();
                    dto.Id = livro.Id ?? 0;
                    dto.Titulo = livro.Titulo;
                    dto.Autor = livro.Autor;
                    dto.ISBN = livro.ISBN;
                    result.Add(dto);
                }
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao listar livros: " + ex.Message);
            }
        }
    }
}