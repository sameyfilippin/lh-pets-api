using LHPets.API.Models;
using LHPets.API.Data;
using Microsoft.AspNetCore.Mvc;

namespace LHPets.API.Controllers;

[ApiController]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    private readonly MemoriaDados _dados;

    public ClientesController(MemoriaDados dados)
    {
        _dados = dados;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<List<Cliente>> Listar()
    {
        lock (_dados.Sincronizacao)
        {
            return Ok(_dados.Clientes.ToList());
        }
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Cliente> Cadastrar(Cliente cliente)
    {
        if (string.IsNullOrWhiteSpace(cliente.Nome) ||
            string.IsNullOrWhiteSpace(cliente.Cpf) ||
            string.IsNullOrWhiteSpace(cliente.Email))
        {
            return BadRequest(new
            {
                mensagem = "Nome, CPF e email sao obrigatorios."
            });
        }

        lock (_dados.Sincronizacao)
        {
            cliente.Id = _dados.ProximoClienteId++;
            _dados.Clientes.Add(cliente);

            return StatusCode(201, cliente);
        }
    }
}
