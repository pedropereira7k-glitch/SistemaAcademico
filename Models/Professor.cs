namespace SistemaCadastroAlunos;

public class Professor : Pessoa
{
  public string RegistroFuncional { get; set; }

  public Professor(string nome, string cpf, string email, string registroFuncional)
    : base(nome, cpf, email)
  {
    if (string.IsNullOrWhiteSpace(registroFuncional))
      throw new ArgumentException("O registro funcional é obrigatŕio e não pode ser vazio.");

    RegistroFuncional = registroFuncional;
  }
}