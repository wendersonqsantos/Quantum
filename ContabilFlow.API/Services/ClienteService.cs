
using ContabilFlow.API.Data;
using ContabilFlow.API.Domain.Administracao;
using ContabilFlow.API.Models;

namespace ContabilFlow.API.Services;

public class ClienteService
{
    private readonly IClienteRepository _repository;

    public ClienteService(IClienteRepository repository)
    {
        _repository = repository;
    }

    public async Task<Cliente> CadastrarAsync(
        EscritorioContabil escritorioContabil,
        string nome,
        string documento,
        DateTime dataNascimento,
        string email,
        string telefone,
        Endereco endereco)
    {
        if (string.IsNullOrWhiteSpace(documento))
            throw new ArgumentException("O documento é obrigatório.");

        Cliente cliente = new Cliente(
            escritorioContabil,
            nome,
            documento,
            dataNascimento,
            email,
            telefone,
            endereco);

        bool documentoExiste = await _repository.ExisteDocumentoAsync(
        escritorioContabil.Id,
        cliente.Documento
);

        if (documentoExiste)
        {
            throw new InvalidOperationException(
                "Este documento já está cadastrado neste escritório.");
        }
        await _repository.AdicionarAsync(cliente);

        return cliente;
    }
}
