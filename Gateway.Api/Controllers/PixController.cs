using Gateway.Application.DTOs.Requests;
using Gateway.Application.Interfaces;
using Gateway.Application.Models;
using Gateway.Application.Services;
using Gateway.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.Api.Controllers;

[ApiController]
[Route("api/pix")]
public sealed class PixController : ControllerBase
{
    private readonly TransactionService _service;
    private readonly IIdempotencyStore _idempotencyStore;

    public PixController(TransactionService service, IIdempotencyStore idempotencyStore)
    {
        _service = service;
        _idempotencyStore = idempotencyStore;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromBody] PixCreateRequest request,
        CancellationToken cancellationToken)
    {
        return await ExecuteIdempotentAsync(request, async () =>
        {
            var response = await _service.CreatePixAsync(request, cancellationToken);
            return Ok(response);
        }, cancellationToken);
    }

    [HttpPost("{id:guid}/confirm")]
    public async Task<IActionResult> ConfirmAsync(
        Guid id,
        [FromBody] PixConfirmRequest? request,
        CancellationToken cancellationToken)
    {
        request ??= new PixConfirmRequest();
        return await ExecuteIdempotentAsync(request, async () =>
        {
            var response = await _service.ConfirmPixAsync(id, request, cancellationToken);
            return Ok(response);
        }, cancellationToken);
    }

    private async Task<IActionResult> ExecuteIdempotentAsync<TRequest>(
        TRequest request,
        Func<Task<IActionResult>> handler,
        CancellationToken cancellationToken)
    {
        try
        {
            var key = Request.Headers["Idempotency-Key"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(key))
            {
                var requestHash = IdempotencyHelper.ComputeHash(request);
                var cached = await _idempotencyStore.GetAsync(key, cancellationToken);
                if (cached is not null)
                {
                    if (!string.Equals(cached.RequestHash, requestHash, StringComparison.Ordinal))
                    {
                        return Conflict(new { message = "Idempotency-Key reutilizada com payload diferente." });
                    }

                    return StatusCode(cached.StatusCode, cached.ResponseBody);
                }

                var result = await handler();
                if (result is ObjectResult objectResult)
                {
                    await _idempotencyStore.StoreAsync(new IdempotencyRecord
                    {
                        Key = key,
                        RequestHash = requestHash,
                        StatusCode = objectResult.StatusCode ?? StatusCodes.Status200OK,
                        ResponseBody = objectResult.Value ?? new { },
                        CreatedAt = DateTimeOffset.UtcNow
                    }, cancellationToken);
                }

                return result;
            }

            return await handler();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = ex.Message });
        }
    }
}
