
using System;
using ContabilFlow.API.Domain.Shared;
using Xunit;

namespace ContabilFlow.Tests.Domain.Shared
{
    public class ValidacaoDocumentoTests
    {
        [Fact]
        public void ValidarEObterCPF_DeveAceitarCPFValido()
        {
            string resultado =
                ValidacaoDocumento.ValidarEObterCPF("529.982.247-25");

            Assert.Equal("52998224725", resultado);
        }

        [Fact]
        public void ValidarEObterCPF_DeveRejeitarCPFInvalido()
        {
            Assert.Throws<ArgumentException>(() =>
                ValidacaoDocumento.ValidarEObterCPF("529.982.247-24"));
        }

        [Fact]
        public void ValidarEObterCNPJ_DeveAceitarCNPJNumericoValido()
        {
            string resultado =
                ValidacaoDocumento.ValidarEObterCNPJ("11.222.333/0001-81");

            Assert.Equal("11222333000181", resultado);
        }

        [Fact]
        public void ValidarEObterCNPJ_DeveAceitarCNPJAlfanumericoValido()
        {
            string resultado =
                ValidacaoDocumento.ValidarEObterCNPJ("12.ABC.345/01DE-35");

            Assert.Equal("12ABC34501DE35", resultado);
        }

        [Fact]
        public void ValidarEObterCNPJ_DeveRejeitarLetrasNosDigitosVerificadores()
        {
            Assert.Throws<ArgumentException>(() =>
                ValidacaoDocumento.ValidarEObterCNPJ("12ABC34501DEA5"));
        }

        [Fact]
        public void ValidarEObterCNPJ_DeveRejeitarCaracteresRepetidos()
        {
            Assert.Throws<ArgumentException>(() =>
                ValidacaoDocumento.ValidarEObterCNPJ("AAAAAAAAAAAAAA"));
        }
    }
}
