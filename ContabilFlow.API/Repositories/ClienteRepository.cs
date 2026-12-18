
using ContabilFlow.API.Data;
using ContabilFlow.API.Models;

namespace ContabilFlow.API.Repositories;

public class ClienteRepository : IClienteRepository
{
    public Task<bool> ExisteDocumentoAsync(
        int escritorioContabilId,
        string documento)
    {
        throw new NotImplementedException(
            "Consulta de documentos ainda não implementada."
        );
    }

    public Task AdicionarAsync(Cliente cliente)
    {
        throw new NotImplementedException(
            "Persistência de clientes ainda não implementada."
        );
    }
}
