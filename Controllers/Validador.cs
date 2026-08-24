// Arquivo: Controllers/Validador.cs
using SistemaGestao.Models;

namespace SistemaGestao.Controllers;

public static class Validador
{
    public static string ValidarAluno(Aluno aluno)
    {
        if (string.IsNullOrWhiteSpace(aluno.Nome)) return "O Nome é obrigatório.";
        if (string.IsNullOrWhiteSpace(aluno.Cpf) || aluno.Cpf.Length != 11) return "CPF inválido (deve ter exatamente 11 dígitos).";
        if (string.IsNullOrWhiteSpace(aluno.Matricula)) return "A Matrícula é obrigatória.";
        if (string.IsNullOrWhiteSpace(aluno.Curso)) return "O Curso é obrigatório.";

        return "OK";
    }

    public static string ValidarDocente(Docente docente)
    {
        if (string.IsNullOrWhiteSpace(docente.Nome)) return "O Nome é obrigatório.";
        if (string.IsNullOrWhiteSpace(docente.Cpf) || docente.Cpf.Length != 11) return "CPF inválido (deve ter 11 dígitos).";
        if (string.IsNullOrWhiteSpace(docente.AreaAtuacao)) return "A Área de Atuação é obrigatória.";
        if (string.IsNullOrWhiteSpace(docente.Titulacao)) return "A Titulação é obrigatória.";

        return "OK";
    }

    public static string ValidarFornecedor(Fornecedor fornecedor)
    {
        if (string.IsNullOrWhiteSpace(fornecedor.Nome)) return "O Nome Fantasia é obrigatório.";
        if (string.IsNullOrWhiteSpace(fornecedor.Cnpj) || fornecedor.Cnpj.Length != 14) return "CNPJ inválido (deve ter 14 dígitos).";
        if (string.IsNullOrWhiteSpace(fornecedor.RazaoSocial)) return "A Razão Social é obrigatória.";
        if (string.IsNullOrWhiteSpace(fornecedor.TipoServico)) return "O Tipo de Serviço é obrigatório.";

        return "OK";
    }
}