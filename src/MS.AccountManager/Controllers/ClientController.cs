using Microsoft.AspNetCore.Mvc;
using MS.AccountManager.Crosscuting.Constatnts;
using MS.AccountManager.Crosscuting.Dtos;
using MS.AccountManager.Crosscuting.Results;
using MS.AccountManager.Domain.Entities;
using MS.AccountManager.Domain.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MS.AccountManager.API.Controllers
{
    [ApiController]
    [Route("api/clients")]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientController(IClientService clientService)
        {
            _clientService = clientService;
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Create([FromBody] Client client, CancellationToken ct)
        {
            var result = await _clientService.CreateClientAsync(client, ct);

            return result.IsSuccess
                ? StatusCode(StatusCodes.Status201Created)
                : ToActionResult(result);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Client), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] Client client, CancellationToken ct)
        {
            client.Id = id;
            var result = await _clientService.UpdateClientAsync(client, ct);

            return ToActionResult(result);
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<ClientDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            CancellationToken ct = default)
        {
            if (page < 1 || pageSize < 1 || pageSize > 100)
                return BadRequest("page deve ser >= 1 e pageSize deve estar entre 1 e 100.");

            var result = await _clientService.GetClientsAsync(page, pageSize, ct);

            return ToActionResult(result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ClientDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken ct)
        {
            var result = await _clientService.GetClientByIdAsync(id, ct);

            return ToActionResult(result);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
        {
            var result = await _clientService.DeleteClientByIdAsync(id, ct);

            return result.IsSuccess ? NoContent() : ToActionResult(result);
        }

        private IActionResult ToActionResult<T>(Response<T> result)
        {
            if (result.IsSuccess)
                return Ok(result.Value);

            return result.Error.Code switch
            {
                var code when code == ErrorCatalog.ClientNotFound.Code => NotFound(result.Error),
                var code when code == ErrorCatalog.InternalError.Code =>
                    StatusCode(StatusCodes.Status500InternalServerError, result.Error),
                _ => BadRequest(result.Error)
            };
        }
    }
}
