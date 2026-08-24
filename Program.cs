// Arquivo: Program.cs
using System;
using SistemaGestao.Models;
using SistemaGestao.Controllers;

namespace SistemaGestao;

class Program
{
    static void Main()
    {
        Console.WriteLine("--- VALIDANDO O SISTEMA ---");

        // Criando um aluno de teste
        Aluno alunoTeste = new Aluno();
        alunoTeste.Nome = "Jorge Amado";
        alunoTeste.Cpf = "12345678900";
        alunoTeste.Matricula = "2026001";
        alunoTeste.Curso = "Sistemas Para Internet";

        Console.WriteLine($"\nTestando cadastro do aluno: {alunoTeste.Nome}");

        // Chamando a classe Validador
        string resultado = Validador.ValidarAluno(alunoTeste);

        if (resultado == "OK")
        {
            Console.WriteLine("Sucesso! Os dados estão corretos e prontos para o banco.");
        }
       else
        {
            Console.WriteLine($"Erro detectado: {resultado}");
        }

        Docente docenteTeste = new Docente();
        docenteTeste.Nome = "Paula Araujo";
        docenteTeste.Cpf = "65375315009";
        docenteTeste.AreaAtuacao = " Tecnologia";
        docenteTeste.Titulacao = "Mestre";

        Console.WriteLine($"\nTestando cadastro do docente: {docenteTeste.Nome}");

        string resultadoDocente = Validador.ValidarDocente(docenteTeste);

        if (resultadoDocente == "OK")
        {
            Console.WriteLine("Sucesso! Os dados estão corretos e prontos para o banco.");
        }
        else
        {
            Console.WriteLine($"Erro detectado: {resultadoDocente}");
        }



    }
}