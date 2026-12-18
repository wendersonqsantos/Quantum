
using System;
using System.Collections.Generic;

namespace ContabilFlow.API.Domain.Administracao
{
    public class PerfilAcesso
    {
        // Identificação
        public int Id { get; private set; }

        public int EscritorioContabilId { get; private set; }
        public ICollection<UsuarioPerfil> UsuariosPerfis { get; private set; }
    = new List<UsuarioPerfil>();

        public ICollection<PerfilPermissao> Permissoes
        { get; private set; } = new List<PerfilPermissao>();

        public EscritorioContabil EscritorioContabil
        {
            get;
            private set;
        } = null!;

        // Dados do perfil
        public string Nome { get; private set; } = string.Empty;

        public string Descricao { get; private set; } = string.Empty;

        // Controle
        public bool Ativo { get; private set; }

        // Relacionamentos
        public ICollection<UsuarioPerfil> UsuariosPerfil { get; private set; }
     = new List<UsuarioPerfil>();

        public ICollection<PerfilPermissao> Permissao { get; private set; }
            = new List<PerfilPermissao>();

        // Datas
        public DateTimeOffset DataCriacao { get; private set; }

        public DateTimeOffset? DataAtualizacao
        { get; private set; }

        // Construtor para Entity Framework
        private PerfilAcesso()
        {
        }

        // Construtor principal
        public PerfilAcesso(
            EscritorioContabil escritorioContabil,
            string nome,
            string descricao)
        {
            if (escritorioContabil == null)
                throw new ArgumentNullException(
                    nameof(escritorioContabil),
                    "O escritório contábil é obrigatório."
                );

            if (escritorioContabil.Status != StatusEscritorio.Ativo)
                throw new InvalidOperationException(
                    "Somente escritórios ativos podem cadastrar perfis."
                );

            EscritorioContabil = escritorioContabil;
            EscritorioContabilId = escritorioContabil.Id;

            Nome = ValidarNome(nome);
            Descricao = ValidarDescricao(descricao);

            Ativo = true;

            DataCriacao = DateTimeOffset.UtcNow;
        }

        // Atualização cadastral
        public void AtualizarDados(
            string nome,
            string descricao)
        {
            string novoNome = ValidarNome(nome);
            string novaDescricao = ValidarDescricao(descricao);

            Nome = novoNome;
            Descricao = novaDescricao;

            RegistrarAtualizacao();
        }

        // Ativação
        public void Ativar()
        {
            if (Ativo)
                throw new InvalidOperationException(
                    "O perfil já está ativo."
                );

            Ativo = true;

            RegistrarAtualizacao();
        }

        // Inativação
        public void Inativar()
        {
            if (!Ativo)
                throw new InvalidOperationException(
                    "O perfil já está inativo."
                );

            Ativo = false;

            RegistrarAtualizacao();
        }

        // Validações
        private static string ValidarNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException(
                    "O nome do perfil é obrigatório."
                );

            nome = nome.Trim();

            if (nome.Length > 100)
                throw new ArgumentException(
                    "O nome deve possuir até 100 caracteres."
                );

            return nome;
        }

        private static string ValidarDescricao(string descricao)
        {
            if (descricao == null)
                throw new ArgumentNullException(
                    nameof(descricao)
                );

            descricao = descricao.Trim();

            if (descricao.Length > 300)
                throw new ArgumentException(
                    "A descrição deve possuir até 300 caracteres."
                );

            return descricao;
        }

        // Registro de atualização
        private void RegistrarAtualizacao()
        {
            DataAtualizacao = DateTimeOffset.UtcNow;
        }
    }
}
