
using ContabilFlow.API.Domain.Administracao;
using Xunit;

namespace ContabilFlow.Tests.Domain.Administracao;

public class EscritorioContabilTests
{
    private static EscritorioContabil CriarEscritorio()
    {
        return new EscritorioContabil(
            "Escritorio Contabil Teste LTDA",
            "Contabil Teste",
            "12345678000195",
            "contato@teste.com",
            "3133334444"
        );
    }

    [Fact]
    public void CriarEscritorio_ComDadosValidos_DeveIniciarPendente()
    {
        // Arrange
        var escritorio = CriarEscritorio();

        // Assert
        Assert.Equal(StatusEscritorio.Pendente, escritorio.Status);
    }

    [Fact]
    public void CriarEscritorio_ComRazaoSocialVazia_DeveLancarExcecao()
    {
        // Act
        var excecao = Assert.Throws<ArgumentException>(() =>
            new EscritorioContabil(
                "",
                "Contabil Teste",
                "12345678000195",
                "contato@teste.com",
                "3133334444"
            ));

        // Assert
        Assert.Equal(
            "A razão social é obrigatória.",
            excecao.Message
        );
    }

    [Fact]
    public void CriarEscritorio_ComCNPJInvalido_DeveLancarExcecao()
    {
        // Act
        Assert.Throws<ArgumentException>(() =>
            new EscritorioContabil(
                "Escritorio Teste",
                "Contabil Teste",
                "12345678000100",
                "contato@teste.com",
                "3133334444"
            ));
    }

    [Fact]
    public void Ativar_EscritorioPendente_DeveAlterarStatusParaAtivo()
    {
        // Arrange
        var escritorio = CriarEscritorio();

        // Act
        escritorio.Ativar();

        // Assert
        Assert.Equal(StatusEscritorio.Ativo, escritorio.Status);
    }

    [Fact]
    public void Suspender_EscritorioAtivo_DeveAlterarStatusParaSuspenso()
    {
        // Arrange
        var escritorio = CriarEscritorio();
        escritorio.Ativar();

        // Act
        escritorio.Suspender();

        // Assert
        Assert.Equal(StatusEscritorio.Suspenso, escritorio.Status);
    }

    [Fact]
    public void Reativar_EscritorioSuspenso_DeveAlterarStatusParaAtivo()
    {
        // Arrange
        var escritorio = CriarEscritorio();
        escritorio.Ativar();
        escritorio.Suspender();

        // Act
        escritorio.Reativar();

        // Assert
        Assert.Equal(StatusEscritorio.Ativo, escritorio.Status);
    }

    [Fact]
    public void Encerrar_Escritorio_DeveAlterarStatusParaEncerrado()
    {
        // Arrange
        var escritorio = CriarEscritorio();

        // Act
        escritorio.Encerrar();

        // Assert
        Assert.Equal(StatusEscritorio.Encerrado, escritorio.Status);
    }

    [Fact]
    public void Ativar_EscritorioJaAtivo_DeveLancarExcecao()
    {
        // Arrange
        var escritorio = CriarEscritorio();
        escritorio.Ativar();

        // Act e Assert
        Assert.Throws<InvalidOperationException>(() =>
            escritorio.Ativar());
    }

    [Fact]
    public void AtualizarDados_EscritorioEncerrado_DeveLancarExcecao()
    {
        // Arrange
        var escritorio = CriarEscritorio();
        escritorio.Encerrar();

        // Act e Assert
        Assert.Throws<InvalidOperationException>(() =>
            escritorio.AtualizarDados(
                "Nova Razao Social",
                "Novo Nome",
                "novo@teste.com",
                "3133334444"
            ));
    }

    [Fact]
    public void CriarEscritorio_ComDadosValidos_DeveRegistrarDataCriacao()
    {
        // Arrange
        var antes = DateTimeOffset.UtcNow;

        // Act
        var escritorio = CriarEscritorio();

        var depois = DateTimeOffset.UtcNow;

        // Assert
        Assert.InRange(escritorio.DataCriacao, antes, depois);
    }
}
