using Microsoft.Extensions.Configuration;
using ShopifyIntegration.Core;
using ShopifyIntegration.Core.Auth;

namespace ShopifyIntegration.Core.Services;

public class AccountService : IAccountService
{
    private readonly IAccountRepository _accountRepository;

    public AccountService(IConfiguration configuration, IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public async Task<WebResponse<bool>> IsConnectedAsync(string locationID, UserTokenDetails userTokenDetails)
    {
        var result = await _accountRepository.GetByID(locationID: locationID, tenantID: userTokenDetails.TenantID);

        return new WebResponse<bool>
        {
            Success = true,
            Data = result?.ID > 0
        };
    }

    public async Task<WebResponse<bool>> ConnectAsync(AccountConnectDto request)
    {
        var result = await _accountRepository.GetByID(request.LocationID, request.UserTokenDetails.TenantID);

        if (result == null)
        {
            result = await _accountRepository.Save(new AccountEntity
            {
                TenantID = request.UserTokenDetails.TenantID,
                LocationID = request.LocationID,
                AuthCode = request.AuthCode,
                RefreshToken = request.RefreshToken,
                TokenExpireDate = request.TokenExpireDate,
                WebHookUri = request.WebHookUri,
                SubDomain= request.SubDomain,
            });
        }

        return new WebResponse<bool>
        {
            Success = true,
            Data = result?.ID > 0
        };
    }


    public async Task<WebResponse<bool>> UpdateRefreshTokenAsync(string locationId, string tenantId, string refreshToken)
    {
        var result = await _accountRepository.GetByID(locationId, tenantId);

        if (result != null)
        {
            result.RefreshToken = refreshToken;
            await _accountRepository.Save(result);
        }

        return new WebResponse<bool>
        {
            Success = true,
            Data = result?.ID > 0
        };
    }
    public async Task<WebResponse<bool>> DisConnectAsync(string locationID, UserTokenDetails userTokenDetails)
    {
        var result = await _accountRepository.GetByID(locationID: locationID, tenantID: userTokenDetails.TenantID);

        if (result == null)
            throw new Exception($"account not found locationID '{locationID}', TenantID, '{userTokenDetails.TenantID}'");

        await _accountRepository.Delete(result.ID);

        return new WebResponse<bool>
        {
            Success = true,
            Data = result.ID > 0
        };
    }

    public async Task<AccountEntity?> Detail(string locationID, string tenantID)
    {
        try
        {
            var result = await _accountRepository.GetByID(locationID: locationID, tenantID: tenantID);

            return result;
        }
        catch (Exception e)
        {

            throw;
        }

    }
}
