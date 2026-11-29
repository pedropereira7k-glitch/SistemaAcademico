using System;
using System.Collections.Generic;

namespace SistemaCadastroAlunos;

public class Disciplina
{
    public string Nome { get; set; }
    public Professor ProfessorResponsavel { get; set; }

    List<Aluno> AlunosMatriculados { get; set; } = new List<Aluno>();
    List<Nota> NotasLancadas { get; set; } = new List<Nota>();

    public Disciplina(string nome, Professor professor)
    {
        Nome = nome;
        ProfessorResponsavel = professor;
    }

    public void LancarNota(
        Professor professorQueEstaLancado,
        Aluno alunoRecebendoNota,
        double valorNota
    )
    {
        if (professorQueEstaLancado.RegistroFuncional != ProfessorResponsavel.RegistroFuncional)
        {
            Console.WriteLine(
                "ERRO: Este professor não é o responsável por esta disciolina e não pode lançar notas!"
            );
            return;
        }

        Nota notaNova = new Nota(alunoRecebendoNota, valorNota);
        NotasLancadas.Add(notaNova);

        Console.WriteLine(
            $"Nota {NotasLancadas} lançada com sucesso para o aluno {alunoRecebendoNota.Nome!}"
        );
    }
}
