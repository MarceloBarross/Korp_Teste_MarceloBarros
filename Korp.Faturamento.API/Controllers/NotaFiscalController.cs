using Korp.Faturamento.API.DTOs;
using Korp.Faturamento.API.Service;
using Microsoft.AspNetCore.Mvc;

namespace Korp.Faturamento.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotaFiscalController : ControllerBase
{
    private readonly NotaFiscalService _service;

    public NotaFiscalController(NotaFiscalService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> ListarTodos()
    {
        List<NotaFiscalResponseDTO> notas = await _service.ListarTodos();
        return Ok(notas);
    }

    [HttpGet("{numero}")]
    public async Task<IActionResult> BuscarPorNumero(int numero)
    {
        NotaFiscalResponseDTO? nota = await _service.BuscarPorNumero(numero);
        return Ok(nota);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(NotaFiscalRequestDTO dto)
    {
        NotaFiscalResponseDTO criada = await _service.Criar(dto);
        return CreatedAtAction(nameof(BuscarPorNumero), new { numero = criada.Numero }, criada);
    }

    [HttpPatch("{numero}/imprimir")]
    public async Task<IActionResult> Imprimir(int numero)
    {    
        NotaFiscalResponseDTO nota = await _service.Imprimir(numero);
        return Ok(nota);
    }
}