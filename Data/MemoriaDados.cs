using LHPets.API.Models;

namespace LHPets.API.Data;

public class MemoriaDados
{
    public List<Cliente> Clientes { get; } = new();
    public List<Pet> Pets { get; } = new();

    public object Sincronizacao { get; } = new();

    public int ProximoClienteId { get; set; } = 1;
    public int ProximoPetId { get; set; } = 1;
}
