# BibliotecaApi

API REST para controle de uma biblioteca desenvolvida em C# com ASP.NET Core. O sistema permite o cadastro de usuários, livros e empréstimos, além do controle de devoluções e cálculo de multas por atraso.

---

## Tecnologias utilizadas

- .NET 8
- ASP.NET Core
- Dapper
- SQLite
- JWT Bearer Authentication
- Swagger / OpenAPI

---

## Como executar o projeto

**Pré-requisitos**

- Visual Studio 2022 com o pacote *ASP.NET and web development* instalado
- .NET 8 SDK

**Passos**

1. Clone o repositório
2. Abra o arquivo `BibliotecaApi.sln` no Visual Studio
3. Pressione F5 para compilar e executar
4. O Swagger abrirá automaticamente em `https://localhost:7208/swagger`

O banco de dados SQLite já está incluído no projeto e não requer instalação ou configuração adicional.

---

## Autenticação

A API utiliza autenticação Bearer JWT. Para acessar os endpoints protegidos, faça uma requisição para `POST /Auth/Login` com as credenciais abaixo, copie o token retornado e insira no Swagger clicando em **Authorize** e digitando `Bearer {token}`.

```json
{
  "usuario": "admin",
  "senha": "admin123"
}
```

Os endpoints de Livro e Emprestimo requerem autenticação. Os endpoints `POST /Auth/Login` e `POST /Usuario/Cadastrar` são públicos.

---

## Endpoints disponíveis

**Auth**
- `POST /Auth/Login` — realiza login e retorna o token JWT

**Usuario**
- `POST /Usuario/Cadastrar` — cadastra um novo usuário

**Livro** (requer autenticação)
- `POST /Livro/Cadastrar` — cadastra um novo livro
- `GET /Livro/Listar` — lista todos os livros cadastrados

**Emprestimo** (requer autenticação)
- `POST /Emprestimo/Cadastrar` — registra um novo empréstimo
- `POST /Emprestimo/Devolver` — registra a devolução de um empréstimo

---

## Desafios implementados

### 1. Validar CPF duplicado

No cadastro de usuário, o sistema verifica se o CPF informado já existe antes de inserir. Caso já esteja cadastrado, retorna erro com a mensagem correspondente.

Arquivos alterados: `UsuarioRepository.cs`, `CadastrarUsuarioUC.cs`

---

### 2. Validar ISBN do livro

O campo ISBN é validado para aceitar apenas 13 dígitos numéricos. Qualquer valor fora desse formato retorna erro antes de chegar ao banco de dados.

Arquivo alterado: `LivroEntity.cs`

---

### 3. Corrigir bug do cálculo de multa

O código original calculava multa mesmo quando o livro era devolvido dentro do prazo. O bug foi corrigido para que a multa só seja gerada quando a data de devolução for posterior à data prevista.

Arquivo alterado: `EmprestimoEntity.cs`

---

### 4. Corrigir bug de livro já emprestado

O sistema agora verifica se o livro já possui um empréstimo ativo antes de registrar um novo. Caso esteja indisponível, retorna erro com a mensagem adequada.

Arquivos alterados: `EmprestimoRepository.cs`, `CadastrarEmprestimoUC.cs`

---

### 5. Listar todos os livros

Criado o endpoint `GET /Livro/Listar` que retorna a lista completa de livros cadastrados com id, título, autor e ISBN.

Arquivos criados e alterados: `LivroRepository.cs`, `ListarLivrosOutputDTO.cs`, `ListarLivrosUC.cs`, `LivroController.cs`

---

### 6. Impedir novo empréstimo se o usuário tiver atraso

O sistema valida se o usuário possui algum empréstimo em atraso, ou seja, não devolvido e com data prevista no passado. Caso possua, o novo empréstimo é bloqueado.

Além da validação em tempo real, a tabela de usuários recebe uma marcação `tem_atraso` que é atualizada automaticamente: definida como verdadeiro ao bloquear o empréstimo e redefinida como falso ao registrar a devolução.

A coluna foi adicionada ao banco via SQL:
```sql
ALTER TABLE Usuarios ADD COLUMN tem_atraso INTEGER DEFAULT 0;
```

Arquivos alterados: `UsuarioEntity.cs`, `EmprestimoRepository.cs`, `UsuarioRepository.cs`, `CadastrarEmprestimoUC.cs`, `DevolverEmprestimoUC.cs`

---

### 7. Nova regra de multa escalonada

O cálculo de multa foi atualizado para seguir a regra abaixo. Qualquer fração de dia é contada como dia completo.

- Até 3 dias de atraso: R$ 2,00 por dia
- A partir do 4º dia: R$ 3,50 por dia
- Limite máximo: R$ 50,00

Exemplos: 2 dias resulta em R$ 4,00. 5 dias resulta em R$ 13,00 (3 x R$ 2,00 + 2 x R$ 3,50). 20 dias resulta em R$ 50,00 pelo limite máximo.

Arquivo alterado: `EmprestimoEntity.cs`

---

### 8. Autenticação Bearer JWT

Implementada autenticação com token JWT para proteger os endpoints sensíveis. Requisições sem token válido retornam status 401 Unauthorized.

Arquivos criados e alterados: `LoginInputDTO.cs`, `AuthController.cs`, `LivroController.cs`, `EmprestimoController.cs`, `Program.cs`, `appsettings.json`

---

## Observações

Durante o desenvolvimento foram identificados e corrigidos dois bugs presentes no projeto original.

O primeiro estava no `DevolverEmprestimoUC`: após atualizar o registro do empréstimo, o código chamava novamente o método de cadastro, gerando um registro duplicado no banco. A chamada incorreta foi removida.

O segundo estava no `ObterPorIdAsync` do `EmprestimoRepository`: o método não buscava o campo `valor` do banco de dados, o que resultava no total da devolução sendo calculado incorretamente como zero. O campo foi adicionado ao SELECT.
