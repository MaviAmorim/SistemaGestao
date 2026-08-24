
namespace SistemaGestao.Models;
public class Pessoa
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
}


public class PessoaFisica : Pessoa
{
    public string Cpf { get; set; } = string.Empty;
}

public class PessoaJuridica : Pessoa
{
    public string Cnpj { get; set; } = string.Empty;
    public string RazaoSocial { get; set; } = string.Empty;
}


public class Aluno : PessoaFisica
{
    public string Matricula { get; set; } = string.Empty;
    public string Curso { get; set; } = string.Empty;
}

public class Docente : PessoaFisica
{
    public string AreaAtuacao { get; set; } = string.Empty;
    public string Titulacao { get; set; } = string.Empty;
}

public class Fornecedor : PessoaJuridica
{
    public string TipoServico { get; set; } = string.Empty;
}