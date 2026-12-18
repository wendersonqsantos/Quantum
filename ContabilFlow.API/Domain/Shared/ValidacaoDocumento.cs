
using System;
using System.Linq;

namespace ContabilFlow.API.Domain.Shared
{

    public static class ValidacaoDocumento
    {
        public static string ValidarEObterCPF(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                throw new ArgumentException("O CPF é obrigatório.");

            string numero = new string(
                cpf.Where(char.IsAsciiDigit).ToArray());

            if (numero.Length != 11)
                throw new ArgumentException("CPF inválido.");

            if (numero.Distinct().Count() == 1)
                throw new ArgumentException("CPF inválido.");

            int soma = 0;

            for (int i = 0; i < 9; i++)
                soma += (numero[i] - '0') * (10 - i);

            int resto = soma % 11;
            int primeiroDigito = resto < 2 ? 0 : 11 - resto;

            soma = 0;

            for (int i = 0; i < 10; i++)
                soma += (numero[i] - '0') * (11 - i);

            resto = soma % 11;
            int segundoDigito = resto < 2 ? 0 : 11 - resto;

            if (numero[9] - '0' != primeiroDigito ||
                numero[10] - '0' != segundoDigito)
                throw new ArgumentException("CPF inválido.");

            return numero;
        }

        public static string ValidarEObterCNPJ(string cnpj)
        {
            if (string.IsNullOrWhiteSpace(cnpj))
                throw new ArgumentException("O CNPJ é obrigatório.");

            string numero = new string(
                cnpj.ToUpperInvariant()
                    .Where(char.IsAsciiLetterOrDigit)
                    .ToArray());

            if (numero.Length != 14)
                throw new ArgumentException("CNPJ inválido.");

            if (numero.Distinct().Count() == 1)
                throw new ArgumentException("CNPJ inválido.");

            // Os 12 primeiros caracteres podem ser letras ou números.
            if (!numero.Take(12).All(char.IsAsciiLetterOrDigit))
                throw new ArgumentException("CNPJ inválido.");

            // Os dois últimos caracteres devem ser numéricos.
            if (!numero.Skip(12).All(char.IsAsciiDigit))
                throw new ArgumentException("CNPJ inválido.");

            int primeiroDigito = CalcularDigitoVerificador(
                numero.Substring(0, 12));

            int segundoDigito = CalcularDigitoVerificador(
                numero.Substring(0, 12) + primeiroDigito);

            if (numero[12] - '0' != primeiroDigito ||
                numero[13] - '0' != segundoDigito)
                throw new ArgumentException("CNPJ inválido.");

            return numero;
        }

        private static int CalcularDigitoVerificador(string valor)
        {
            int[] pesos = valor.Length == 12
                ? new[] { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 }
                : new[] { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };

            int soma = 0;

            for (int i = 0; i < valor.Length; i++)
            {
                int caractere = valor[i] - 48;
                soma += caractere * pesos[i];
            }

            int resto = soma % 11;

            return resto < 2 ? 0 : 11 - resto;
        }
    }
}
