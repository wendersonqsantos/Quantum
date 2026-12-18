
using System;
using ContabilFlow.API.Domain.Administracao;
using Xunit;

namespace ContabilFlow.Tests.Domain.Administracao;

public class UsuarioTests
{
    private static EscritorioContabil CriarEscritorioAtivo()
    {
        var escritorio = new EscritorioContabil(
            "Escritorio Contabil Teste LTDA",
            "Contabil Teste",
            "12345678000195",
            "contato@teste.com",
            "3133334444"
        );

        escritorio.Ativar();

        return escritorio;
    }

    private static Usuario CriarUsuario()
    {
        return new Usuario(
            CriarEscritorioAtivo(),
            "Wenderson Santos",
            "wenderson@teste.com",
            "31999999999"
        );
    }

    [Fact]
    public void CriarUsuario_ComDadosValidos_DeveIniciarPendente()
    {
        var usuario = CriarUsuario();

        Assert.Equal(StatusUsuario.Pendente, usuario.Status);
    }

    [Fact]
    public void CriarUsuario_SemEscritorio_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Usuario(
                null!,
                "Wenderson Santos",
                "wenderson@teste.com",
                "31999999999"
            ));
    }

    [Fact]
    public void CriarUsuario_ComEscritorioPendente_DeveLancarExcecao()
    {
        var escritorio = new EscritorioContabil(
            "Escritorio Teste LTDA",
            "Teste",
            "12345678000195",
            "contato@teste.com",
            "3133334444"
        );

        Assert.Throws<InvalidOperationException>(() =>
            new Usuario(
                escritorio,
                "Wenderson Santos",
                "wenderson@teste.com",
                "31999999999"
            ));
    }

    [Fact]
    public void CriarUsuario_ComNomeVazio_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() =>
            new Usuario(
                CriarEscritorioAtivo(),
                "",
                "wenderson@teste.com",
                "31999999999"
            ));
    }

    [Fact]
    public void CriarUsuario_ComEmailInvalido_DeveLancarExcecao()
    {
        Assert.Throws<ArgumentException>(() =>
            new Usuario(
                CriarEscritorioAtivo(),
                "Wenderson Santos",
                "email-invalido",
                "31999999999"
            ));
    }

    [Fact]
    public void AtivarUsuario_Pendente_DeveAlterarStatusParaAtivo()
    {
        var usuario = CriarUsuario();

        usuario.Ativar();

        Assert.Equal(StatusUsuario.Ativo, usuario.Status);
    }

    [Fact]
    public void BloquearUsuario_Ativo_DeveAlterarStatusParaBloqueado()
    {
        var usuario = CriarUsuario();
        usuario.Ativar();

        usuario.Bloquear();

        Assert.Equal(StatusUsuario.Bloqueado, usuario.Status);
    }

    [Fact]
    public void DesbloquearUsuario_Bloqueado_DeveAlterarStatusParaAtivo()
    {
        var usuario = CriarUsuario();
        usuario.Ativar();
        usuario.Bloquear();

        usuario.Desbloquear();

        Assert.Equal(StatusUsuario.Ativo, usuario.Status);
    }

    [Fact]
    public void RegistrarAcesso_UsuarioAtivo_DeveRegistrarData()
    {
        var usuario = CriarUsuario();
        usuario.Ativar();

        var antes = DateTimeOffset.UtcNow;

        usuario.RegistrarAcesso();

        var depois = DateTimeOffset.UtcNow;

        Assert.NotNull(usuario.UltimoAcesso);
        Assert.InRange(usuario.UltimoAcesso!.Value, antes, depois);
    }

    [Fact]
    public void RegistrarAcesso_UsuarioPendente_DeveLancarExcecao()
    {
        var usuario = CriarUsuario();

        Assert.Throws<InvalidOperationException>(() =>
            usuario.RegistrarAcesso());
    }

    [Fact]
    public void AtualizarDados_UsuarioInativo_DeveLancarExcecao()
    {
        var usuario = CriarUsuario();
        usuario.Inativar();

        Assert.Throws<InvalidOperationException>(() =>
            usuario.AtualizarDados(
                "Novo Nome",
                "novo@teste.com",
                "31988888888"
            ));
    }

    [Fact]
    public void AtivarUsuario_JaAtivo_DeveLancarExcecao()
    {
        var usuario = CriarUsuario();
        usuario.Ativar();

        Assert.Throws<InvalidOperationException>(() =>
            usuario.Ativar());
    }
}
