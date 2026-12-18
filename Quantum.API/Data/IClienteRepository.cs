
using Quantum.API.Models;
using System.Threading.Tasks;

namespace Quantum.API.Data
{
    public interface IClienteRepository
    {
        Task<bool> ExisteDocumentoAsync(
            int escritorioContabilId,
            string documento
        );

        Task AdicionarAsync(Cliente cliente);
    }
}
