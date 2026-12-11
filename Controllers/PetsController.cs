using LHPets.API.Models;
using LHPets.API.Data;
using Microsoft.AspNetCore.Mvc;

namespace LHPets.API.Controllers;

[ApiController]
[Route("api/pets")]
public class PetsController : ControllerBase
{
    private readonly MemoriaDados _dados;

    public PetsController(MemoriaDados dados)
    {
        _dados = dados;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<List<Pet>> Listar()
    {
        lock (_dados.Sincronizacao)
        {
            return Ok(_dados.Pets.ToList());
        }
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Pet> Cadastrar(Pet pet)
    {
        if (string.IsNullOrWhiteSpace(pet.Nome) ||
            string.IsNullOrWhiteSpace(pet.Especie) ||
            string.IsNullOrWhiteSpace(pet.Raca))
        {
            return BadRequest(new
            {
                mensagem = "Nome, especie e raca sao obrigatorios."
            });
        }

        lock (_dados.Sincronizacao)
        {
            if (!_dados.Clientes.Any(c => c.Id == pet.ClienteId))
            {
                return NotFound(new
                {
                    mensagem = "Cliente nao encontrado."
                });
            }

            pet.Id = _dados.ProximoPetId++;
            _dados.Pets.Add(pet);

            return StatusCode(201, pet);
        }
    }

    [HttpGet("cliente/{clienteId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<List<Pet>> BuscarPorCliente(int clienteId)
    {
        lock (_dados.Sincronizacao)
        {
            if (!_dados.Clientes.Any(c => c.Id == clienteId))
            {
                return NotFound(new
                {
                    mensagem = "Cliente nao encontrado."
                });
            }

            return Ok(_dados.Pets
                .Where(p => p.ClienteId == clienteId)
                .ToList());
        }
    }
}
