using ApiProcessamento.Config;
using ApiProcessamento.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Shared;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ApiProcessamento.Controllers
{
    /// <summary>
    /// Controller responsável por gerenciar a persistência e consulta dos sinais industriais (Temperatura, Pressão, Umidade e Vibração).
    /// </summary>
    [ApiController]
    [Route("api/v1/sensores")]
    public class SensorController : ControllerBase
    {
        private readonly IOptions<ApiConfig> _config;
        private readonly AppDbContext _context;

        public SensorController(IOptions<ApiConfig> config, AppDbContext context)
        {
            _config = config;
            _context = context;
        }

        /// <summary>
        /// Recebe os dados capturados pelo SensorSimulator e realiza a persistência no banco SQLite.
        /// </summary>
        /// <param name="sensor">Objeto contendo os valores dos sensores industriais.</param>
        /// <returns>Retorna uma mensagem de sucesso e o ID gerado pelo banco de dados.</returns>
        /// <response code="201">Sucesso: Os dados foram validados e persistidos com sucesso.</response>
        /// <response code="400">Erro: Dados inválidos ou temperatura excede o limite configurado (80°C).</response>
        /// <response code="500">Erro: Falha interna no servidor ao tentar acessar o banco de dados.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Receber([FromBody] SensorData sensor)
        {
            // Valida se o objeto enviado não é nulo
            if (sensor == null)
            {
                return BadRequest(new { mensagem = "O corpo da requisição não pode estar vazio." });
            }

            // Regra de Negócio: Validação de integridade térmica
            if (sensor.Temperatura > _config.Value.MaxTemperatura)
            {
                return BadRequest(new
                {
                    mensagem = "Alerta: Temperatura acima do limite de segurança!",
                    limitePermitido = _config.Value.MaxTemperatura,
                    valorRecebido = sensor.Temperatura,
                    timestamp = DateTime.Now
                });
            }

            try
            {
                // Adiciona ao contexto e salva no SQLite (Id é gerado automaticamente pelo banco)
                _context.Sensores.Add(sensor);
                await _context.SaveChangesAsync();

                // Retorna 201 Created conforme boas práticas de API REST
                return CreatedAtAction(nameof(Listar), new { id = sensor.Id }, sensor);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro crítico ao salvar no SQLite.", detalhe = ex.Message });
            }
        }

        /// <summary>
        /// Recupera a lista completa de todos os sinais industriais armazenados no banco de dados.
        /// </summary>
        /// <remarks>Este endpoint é consumido pela SensorInterface (WPF) para exibição em tempo real.</remarks>
        /// <returns>Uma lista de objetos SensorData.</returns>
        /// <response code="200">Sucesso: Retorna a lista de sensores (vazia ou populada).</response>
        /// <response code="500">Erro: Falha na conexão com o banco de dados SQLite.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<SensorData>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Listar()
        {
            try
            {
                var lista = await _context.Sensores.ToListAsync();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao buscar dados no SQLite.", detalhe = ex.Message });
            }
        }
    }
}