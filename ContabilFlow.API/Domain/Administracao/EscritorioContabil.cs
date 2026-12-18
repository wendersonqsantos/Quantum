
using System;
using System.Linq;
using System.Net.Mail;
using System.Text.RegularExpressions;
using ContabilFlow.API.Domain.Shared;

namespace ContabilFlow.API.Domain.Administracao
{
    public class EscritorioContabil
    {
        
        // Identificação
        public int Id { get; private set; }

        public string RazaoSocial { get; private set; } = string.Empty;

        public string NomeFantasia { get; private set; } = string.Empty;

        public string CNPJ { get; private set; } = string.Empty;

        // Contato
        public string Email { get; private set; } = string.Empty;

        public string Telefone { get; private set; } = string.Empty;

        // Controle
        public StatusEscritorio Status { get; private set; }

        public DateTimeOffset DataCriacao { get; private set; }

        public DateTimeOffset? DataAtualizacao { get; private set; }

        // Construtor para o Entity Framework
        private EscritorioContabil()
        {
        }

        // Construtor principal
        public EscritorioContabil(
            string razaoSocial,
            string nomeFantasia,
            string cnpj,
            string email,
            string telefone)
        {
            RazaoSocial = ValidarNome(razaoSocial);
            NomeFantasia = nomeFantasia?.Trim() ?? string.Empty;
            CNPJ = ValidacaoDocumento.ValidarEObterCNPJ(cnpj);
            Email = ValidarEmail(email);
            Telefone = ValidarTelefone(telefone);

            Status = StatusEscritorio.Pendente;

            DataCriacao = DateTimeOffset.UtcNow;
        }

       
        // Atualização cadastral

        public void AtualizarDados(
            string razaoSocial,
            string nomeFantasia,
            string email,
            string telefone)
        {
            VerificarSeEncerrado();

            // Primeiro validamos todos os dados
            string novaRazaoSocial = ValidarNome(razaoSocial);

            string novoNomeFantasia =
                nomeFantasia?.Trim() ?? string.Empty;

            string novoEmail = ValidarEmail(email);

            string novoTelefone = ValidarTelefone(telefone);

            // Somente depois de todas as validações,
            // atualizamos os atributos
            RazaoSocial = novaRazaoSocial;
            NomeFantasia = novoNomeFantasia;
            Email = novoEmail;
            Telefone = novoTelefone;

            RegistrarAtualizacao();
        }


        // Ativação
        public void Ativar()
        {
            if (Status != StatusEscritorio.Pendente)
                throw new InvalidOperationException(
                    "Somente escritórios pendentes podem ser ativados."
                );

            Status = StatusEscritorio.Ativo;
            RegistrarAtualizacao();
        }

        // Suspensão
        public void Suspender()
        {
            if (Status != StatusEscritorio.Ativo)
                throw new InvalidOperationException(
                    "Somente escritórios ativos podem ser suspensos."
                );

            Status = StatusEscritorio.Suspenso;
            RegistrarAtualizacao();
        }

        // Reativação
        public void Reativar()
        {
            if (Status != StatusEscritorio.Suspenso)
                throw new InvalidOperationException(
                    "Somente escritórios suspensos podem ser reativados."
                );

            Status = StatusEscritorio.Ativo;
            RegistrarAtualizacao();
        }

        // Encerramento definitivo
        public void Encerrar()
        {
            if (Status == StatusEscritorio.Encerrado)
                throw new InvalidOperationException(
                    "O escritório já está encerrado."
                );

            Status = StatusEscritorio.Encerrado;
            RegistrarAtualizacao();
        }

        // Validações privadas

        private static string ValidarNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException(
                    "A razão social é obrigatória."
                );

            if (nome.Trim().Length > 150)
                throw new ArgumentException(
                    "A razão social deve possuir até 150 caracteres."
                );

            return nome.Trim();
        }

        private static string ValidarEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return string.Empty;

            email = email.Trim();

            try
            {
                var endereco = new MailAddress(email);

                if (!string.Equals(
                    endereco.Address,
                    email,
                    StringComparison.OrdinalIgnoreCase))
                    throw new FormatException();

                return email;
            }
            catch (FormatException)
            {
                throw new ArgumentException(
                    "Endereço de e-mail inválido."
                );
            }
        }

        private static string ValidarTelefone(string telefone)
        {
            if (string.IsNullOrWhiteSpace(telefone))
                return string.Empty;

            string valor = Regex.Replace(
                telefone,
                @"\D",
                ""
            );

            if (valor.Length < 10 || valor.Length > 13)
                throw new ArgumentException(
                    "Telefone inválido."
                );

            return valor;
        }

        private void VerificarSeEncerrado()
        {
            if (Status == StatusEscritorio.Encerrado)
                throw new InvalidOperationException(
                    "Não é possível alterar um escritório encerrado."
                );
        }

        private void RegistrarAtualizacao()
        {
            DataAtualizacao = DateTimeOffset.UtcNow;
        }
    }
}
