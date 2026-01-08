using CoreWCF;
using ServicioClientesSOA.Models;

namespace ServicioClientesSOA.Services;

[ServiceContract]
public interface IClienteService
{
    [OperationContract]
    List<Cliente> ListarClientes();

    [OperationContract]
    void InsertarCliente(Cliente cliente);
}
