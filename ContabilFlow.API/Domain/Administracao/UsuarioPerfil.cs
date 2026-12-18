
using System;

namespace ContabilFlow.API.Domain.Administracao
{
    public class UsuarioPerfil
    {
        // Identificação e relacionamento
        public int UsuarioId { get; private set; }

        public Usuario Usuario
        {
            get;
            private set;
        } = null!;

        public int PerfilAcessoId { get; private set; }

        public PerfilAcesso PerfilAcesso
        {
            get;
            private set;
        } = null!;

        // Data da associação
        public DateTimeOffset DataCriacao { get; private set; }

        // Construtor para Entity Framework
        private UsuarioPerfil()
        {
        }

        // Construtor principal
        public UsuarioPerfil(
            Usuario usuario,
            PerfilAcesso perfilAcesso)
        {
            if (usuario == null)
                throw new ArgumentNullException(
                    nameof(usuario),
                    "O usuário é obrigatório."
                );

            if (perfilAcesso == null)
                throw new ArgumentNullException(
                    nameof(perfilAcesso),
                    "O perfil de acesso é obrigatório."
                );

            ValidarUsuario(usuario);
            ValidarPerfil(perfilAcesso);
            ValidarMesmoEscritorio(usuario, perfilAcesso);

            Usuario = usuario;
            UsuarioId = usuario.Id;

            PerfilAcesso = perfilAcesso;
            PerfilAcessoId = perfilAcesso.Id;

            DataCriacao = DateTimeOffset.UtcNow;
        }

        // Validações
        private static void ValidarUsuario(Usuario usuario)
        {
            if (usuario.Status != StatusUsuario.Ativo)
                throw new InvalidOperationException(
                    "Somente usuários ativos podem receber perfis."
                );
        }

        private static void ValidarPerfil(PerfilAcesso perfil)
        {
            if (!perfil.Ativo)
                throw new InvalidOperationException(
                    "Não é possível associar um perfil inativo."
                );
        }

        private static void ValidarMesmoEscritorio(
            Usuario usuario,
            PerfilAcesso perfil)
        {
            bool mesmoEscritorio =
                ReferenceEquals(
                    usuario.EscritorioContabil,
                    perfil.EscritorioContabil
                )
                ||
                (
                    usuario.EscritorioContabilId > 0
                    &&
                    usuario.EscritorioContabilId ==
                    perfil.EscritorioContabilId
                );

            if (!mesmoEscritorio)
                throw new InvalidOperationException(
                    "O usuário e o perfil devem pertencer ao mesmo escritório contábil."
                );
        }
    }
}
