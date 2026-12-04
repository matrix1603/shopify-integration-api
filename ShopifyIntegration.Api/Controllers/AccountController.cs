using Microsoft.AspNetCore.Authorization;
﻿using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ShopifyIntegration.Core;
using ShopifyIntegration.Core.Managers;
using ShopifyIntegration.Core.Auth;
using ShopifyIntegration.Core.Services;

namespace ShopifyIntegration.Api.Controllers;

[Authorize]
[ApiController]
[Route("[controller]")]
public class AccountController : ControllerBase
{
    public ApplicationSettings _applicationSettings { get; }
    private readonly ILoggerService _loggerService;
    private readonly IAccountService _accountService;
    private readonly IAccountManager _accountManager;

    public AccountController(ILoggerService loggerService,
        IAccountService accountService,
        IAccountManager accountManager,
        IOptions<ApplicationSettings> applicationSettings)
    {
        _applicationSettings = applicationSettings.Value;
        _loggerService = loggerService;
        _accountService = accountService;
        _accountManager = accountManager;
    }

    [HttpGet("get/connect-link")]
    public async Task<ActionResult<object>> GetConnectLink(string subdomain)
    {
        try
        {
            var userTokenDetails = JwtTokenService.GetUserTokenDetails(User);
            var result = _accountManager.GetConnectLink(userTokenDetails, subdomain);

            return new ObjectResult(result);
        }
        catch (Exception ex)
        {
            return await _loggerService.LogErrors<object>(Request.GetDisplayUrl(), ex);
        }
    }

    [HttpGet("is-connected/{locationID}")]
    public async Task<ActionResult<WebResponse<bool>>> AccountIsConnected(string locationID)
    {
        try
        {
            var userTokenDetails = JwtTokenService.GetUserTokenDetails(User);

            var result = await _accountService.IsConnectedAsync(locationID, userTokenDetails);

            return result;
        }
        catch (Exception ex)
        {
            return await _loggerService.LogErrors<bool>(Request.GetDisplayUrl(), ex);
        }
    }

    [HttpPost("connect")]
    public async Task<ActionResult<WebResponse<bool>>> AccountConnect([FromBody] AccountConnectInputDto inputParams)
    {
        try
        {
            var userTokenDetails = JwtTokenService.GetUserTokenDetails(User);
            if (string.IsNullOrEmpty(inputParams.LocationID))
            {
                inputParams.LocationID = userTokenDetails.TenantID;
            }
            await _accountManager.ConnectAsync(new AccountConnectDto
            {
                UserTokenDetails = userTokenDetails,
                LocationID = inputParams.LocationID,
                AuthCode = inputParams.AuthCode,
                SubDomain= inputParams.SubDomain,
            });

            return new OkObjectResult(new WebResponse<bool>
            {
                Success = true,
                Data = true
            });
        }
        catch (Exception ex)
        {
            return await _loggerService.LogErrors<bool>(Request.GetDisplayUrl(), ex);
        }
    }

    [HttpDelete("disconnect/{locationID}")]
    public async Task<ActionResult<object>> AccountDisconnect(string locationID)
    {
        try
        {
            var userTokenDetails = JwtTokenService.GetUserTokenDetails(User);

            await _accountManager.DisconnetAsync(locationID, userTokenDetails);

            return Ok();
        }
        catch (Exception ex)
        {
            return await _loggerService.LogErrors<object>(Request.GetDisplayUrl(), ex);
        }
    }
}