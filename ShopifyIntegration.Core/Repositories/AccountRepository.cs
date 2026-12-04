using Marten;
using Marten.Pagination;
using ShopifyIntegration.Core;

namespace ShopifyIntegration.Core;

public interface IAccountRepository
{
    Task<IEnumerable<AccountEntity>> GetListByTenantID(string tenantID);
    Task<AccountEntity> GetByID(string locationID, string tenantID);

    Task<AccountEntity> Save(AccountEntity entity);
    Task<int> Delete(int id);
}

public class AccountRepository : IAccountRepository
{
    protected IDocumentSession session;

    public AccountRepository(IDocumentSession session)
    {
        this.session = session;
    }

    public async Task<IEnumerable<AccountEntity>> GetListByTenantID(string tenantID)
    {
        var result = await session.Query<AccountEntity>().Where(e => e.TenantID == tenantID).ToListAsync();
        return result;
    }

    public async Task<AccountEntity> GetByID(string locationID, string tenantID)
    {
        var result = await session.Query<AccountEntity>()
            .FirstOrDefaultAsync(e => e.TenantID == tenantID && e.LocationID == locationID);
        return result;
    }

    public async Task<AccountEntity> Save(AccountEntity entity)
    {
        session.Store<AccountEntity>(entity);
        await CommitChanges();

        return entity;
    }

    public async Task<int> Delete(int id)
    {
        session.Delete<AccountEntity>(id);
        await CommitChanges();

        return id;
    }

    private async Task CommitChanges()
    {
        await session.SaveChangesAsync();
    }
}