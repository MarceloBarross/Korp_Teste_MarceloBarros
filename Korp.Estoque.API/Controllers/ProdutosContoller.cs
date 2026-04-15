using Korp.Estoque.API.DTOs;
using Korp.Estoque.API.Service;
using Microsoft.AspNetCore.Mvc;

namespace Korp.Estoque.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly ProdutosService _service;

    public ProdutosController(ProdutosService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ListarTodos()
    {
        var produtos = await _service.ListarTodos();
        return Ok(produtos);
    }

    [HttpGet("{codigo}")]
    public async Task<IActionResult> BuscarPorCodigo(int codigo)
    {
        var produto = await _service.BuscarPorCodigo(codigo);

        if (produto == null)
            return NotFound("Produto não encontrado.");

        return Ok(produto);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(ProdutoRequestDTO dto)
    {
        var criado = await _service.Criar(dto);
        return CreatedAtAction(nameof(BuscarPorCodigo), new { codigo = criado.Codigo }, criado);
    }

    [HttpPatch("{codigo}/saldo")]
    public async Task<IActionResult> AtualizarSaldo(int codigo, decimal quantidade)
    {
        var atualizado = await _service.AtualizarSaldo(codigo, quantidade);

        if (!atualizado)
            return NotFound("Produto não encontrado.");

        return NoContent();
    }
}