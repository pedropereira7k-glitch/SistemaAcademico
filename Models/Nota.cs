namespace SistemaCadastroAlunos;

public class Nota
{
  public Aluno AlunoAssociado { get; set; }
  public double Valor { get; set; }

  public Nota(Aluno aluno, double valor)
  {
    if (valor < 0 || valor > 10)
      throw new ArgumentException("A nota deve ser um valor ente 0 e 10");

    AlunoAssociado = aluno ?? throw new ArgumentException(nameof(aluno), "O aluno associado não pode ser nulo.");

    Valor = valor;
  }
}