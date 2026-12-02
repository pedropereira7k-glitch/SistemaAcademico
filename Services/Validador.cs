namespace SistemaAcademico.Services;

using System;
using System.Text.RegularExpressions;

public static class Validador
{
  public static string NormalizarCpf(string? cpf)
  {
    if (string.IsNullOrWhiteSpace(cpf))
    {
      return "";
    }

    string resultado = "";

    foreach (char c in cpf)
    {
      if (char.IsDigit(c))
      {
        resultado += c;
      }
    }

    return resultado;
  }

  public static bool CpfValido(string? cpf)
  {
    if (string.IsNullOrWhiteSpace(cpf))
    {
      return false;
    }

    foreach (char c in cpf)
    {
      if (!char.IsDigit(c) && c != '.' && c != '-' && c != ' ')
      {
        return false;
      }
    }

    string cpfLimpo = NormalizarCpf(cpf);

    if (cpfLimpo.Length != 11)
    {
      return false;
    }

    bool todoIguais = true;
    foreach (char c in cpfLimpo)
    {
      if (c != cpfLimpo[0])
      {
        todoIguais = false;
        break;
      }
    }

    if (todoIguais)
    {
      return false;
    }

    int[] digitos = new int[11];
    for (int i = 0; i < cpfLimpo.Length; i++)
    {
      digitos[i] = cpfLimpo[i] - '0';
    }

    int soma = 0;
    for (int i = 0; i < 9; i++)
    {
      soma += digitos[i] * (10 - i);
    }

    int resto = soma % 11;

    int primeitoDigitoEsperado;

    if (resto < 2)
    {
      primeitoDigitoEsperado = 0;
    }
    else
    {
      primeitoDigitoEsperado = 11 - resto;
    }

    if (primeitoDigitoEsperado != digitos[9])
    {
      return false;
    }
  }
}
