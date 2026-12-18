
using System;
using ContabilFlow.API.Domain.Administracao;
using ContabilFlow.API.Models;
using Xunit;

namespace ContabilFlow.Tests.Domain.Clientes
{
    public class ClienteTests
    {
        private static EscritorioContabil CriarEscritorioAtivo()
        {
            var escritorio = new EscritorioContabil(
                "Escritorio Contabil Teste LTDA",
                "Escritorio Teste",
                "11222333000181",
                "teste@escritorio.com.br",
                "31999999999"
            );

            escritorio.Ativar();

            return escritorio;
        }

        private static Endereco CriarEndereco()
        {
            return new Endereco(
                "30123-456",
                "Rua das Flores",
                "100",
                "Sala 2",
                "Centro",
                "Belo Horizonte",
                "MG"
            );
        }

        [Fact]
        public void Construtor_DeveCadastrarClienteComCPFValido()
        {
            var cliente = new Cliente(
                CriarEscritorioAtivo(),
                "João da Silva",
                "529.982.247-25",
                new DateTime(1990, 5, 10),
                "joao@email.com",
                "31999999999",
                CriarEndereco()
            );

            Assert.Equal("52998224725", cliente.Documento);
            Assert.Equal(TipoPessoa.PessoaFisica, cliente.TipoPessoa);
            Assert.True(cliente.Ativo);
        }

        [Fact]
        public void Construtor_DeveCadastrarClienteComCNPJNumerico()
        {
            var cliente = new Cliente(
                CriarEscritorioAtivo(),
                "Empresa Teste",
                "11.222.333/0001-81",
                new DateTime(1990, 5, 10),
                "empresa@email.com",
                "31999999999",
                CriarEndereco()
            );

            Assert.Equal("11222333000181", cliente.Documento);
            Assert.Equal(TipoPessoa.PessoaJuridica, cliente.TipoPessoa);
        }

        [Fact]
        public void Construtor_DeveCadastrarClienteComCNPJAlfanumerico()
        {
            var cliente = new Cliente(
                CriarEscritorioAtivo(),
                "Empresa Alfanumerica",
                "12.ABC.345/01DE-35",
                new DateTime(1990, 5, 10),
                "empresa@email.com",
                "31999999999",
                CriarEndereco()
            );

            Assert.Equal("12ABC34501DE35", cliente.Documento);
            Assert.Equal(TipoPessoa.PessoaJuridica, cliente.TipoPessoa);
        }

        [Fact]
        public void Construtor_DeveRejeitarDocumentoInvalido()
        {
            Assert.Throws<ArgumentException>(() =>
                new Cliente(
                    CriarEscritorioAtivo(),
                    "Cliente Teste",
                    "529.982.247-24",
                    new DateTime(1990, 5, 10),
                    "cliente@email.com",
                    "31999999999",
                    CriarEndereco()
                ));
        }

        [Fact]
        public void Construtor_DeveRejeitarEscritorioNulo()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new Cliente(
                    null,
                    "Cliente Teste",
                    "529.982.247-25",
                    new DateTime(1990, 5, 10),
                    "cliente@email.com",
                    "31999999999",
                    CriarEndereco()
                ));
        }

        [Fact]
        public void Construtor_DeveRejeitarEscritorioInativo()
        {
            var escritorio = new EscritorioContabil(
                "Escritorio Contabil Teste LTDA",
                "Escritorio Teste",
                "11222333000181",
                "teste@escritorio.com.br",
                "31999999999"
            );

            Assert.Throws<InvalidOperationException>(() =>
                new Cliente(
                    escritorio,
                    "Cliente Teste",
                    "529.982.247-25",
                    new DateTime(1990, 5, 10),
                    "cliente@email.com",
                    "31999999999",
                    CriarEndereco()
                ));
        }

        [Fact]
        public void AlterarDocumento_DeveImpedirAlteracaoAposCadastro()
        {
            var cliente = new Cliente(
                CriarEscritorioAtivo(),
                "João da Silva",
                "529.982.247-25",
                new DateTime(1990, 5, 10),
                "joao@email.com",
                "31999999999",
                CriarEndereco()
            );

            Assert.Throws<InvalidOperationException>(() =>
                cliente.AlterarDocumento("111.444.777-35"));
        }
    }
}
