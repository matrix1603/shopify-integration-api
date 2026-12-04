using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using ShopifyIntegration.Core.Providers.Models.Events;
using ShopifyIntegration.Core.Services;
using ShopifyIntegration.Core;
using ShopifyIntegration.Core.Managers;
using ShopifyIntegration.Core.Providers.Models;

namespace ShopifyIntegration.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class WebhookController : ControllerBase
{
    private readonly ILoggerService _loggerService;
    private readonly IAccountManager _accountManager;

    public WebhookController(ILoggerService loggerService,
        IAccountManager accountManager,
        IShopifyProvider shopifyProvider)
    {
        _loggerService = loggerService;
        _accountManager = accountManager;
    }

    [HttpPost("orders-fulfield")]
    public async Task<ActionResult<object>> OrderFulfield([FromQuery] string locationID, string tenantID, [FromBody] EventWebhookCallback request)
    {
        try
        {
            await _accountManager.SaveEventAsync(request, locationID, tenantID, "fulfilled");

            return Ok();
        }
        catch (Exception ex)
        {
            return await _loggerService.LogErrors<object>(Request.GetDisplayUrl(), ex);
        }
    }

    [HttpPost("orders-paid")]
    public async Task<ActionResult<object>> OrderPaid([FromQuery] string locationID, string tenantID, [FromBody] EventWebhookCallback request)
    {
        try
        {
            await _accountManager.SaveEventAsync(request, locationID, tenantID, "paid");

            return Ok();
        }
        catch (Exception ex)
        {
            return await _loggerService.LogErrors<object>(Request.GetDisplayUrl(), ex);
        }
    }
}